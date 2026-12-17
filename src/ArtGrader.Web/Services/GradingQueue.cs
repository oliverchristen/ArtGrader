using System.Threading.Channels;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Images;
using ArtGrader.Web.Data;
using Microsoft.EntityFrameworkCore;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Services;

public sealed class GradingEvents
{
    public event Action<Guid, Guid>? SubmissionChanged;

    public void Raise(Guid examId, Guid submissionId) =>
        SubmissionChanged?.Invoke(examId, submissionId);
}

public sealed class GradingQueue(
    IDbContextFactory<AppDbContext> dbFactory,
    ExamRepository repository,
    FileStore files,
    SubmissionGradingService grading,
    GradingEvents events,
    IAiSettingsSource settings,
    ILogger<GradingQueue> logger
) : BackgroundService
{
    private const int Parallelism = 3;

    /// <summary>A work to assess: against all criteria, or against one criterion when <see cref="CriterionId"/> is set.</summary>
    private sealed record Job(Guid ExamId, Guid SubmissionId, Guid? CriterionId);

    private readonly Channel<Job> channel = Channel.CreateUnbounded<Job>();
    private readonly SemaphoreSlim localModelGate = new(1, 1);
    private int active;

    public bool IsBusy => channel.Reader.Count > 0 || Volatile.Read(ref active) > 0;

    public async Task EnqueueAsync(Guid examId, IEnumerable<Guid> submissionIds)
    {
        foreach (var id in submissionIds)
        {
            await repository.SetStatusAsync(id, SubmissionStatus.Queued);
            events.Raise(examId, id);
            await channel.Writer.WriteAsync(new Job(examId, id, null));
        }
    }

    /// <summary>
    /// Has the AI assess the works against one criterion only. Its level replaces the level that the teacher set for this
    /// criterion; the other criteria and the feedback stay as they are.
    /// </summary>
    public async Task EnqueueCriterionAsync(
        Guid examId,
        Guid criterionId,
        IEnumerable<Guid> submissionIds
    )
    {
        foreach (var id in submissionIds)
        {
            await repository.SetStatusAsync(id, SubmissionStatus.Queued);
            events.Raise(examId, id);
            await channel.Writer.WriteAsync(new Job(examId, id, criterionId));
        }
    }

    /// <summary>
    /// Resets the works that an earlier run left queued or in grading before the host starts, so that the reset cannot
    /// undo a work that was queued after the start.
    /// </summary>
    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await repository.ResetInterruptedAsync();
        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var workers = Enumerable.Range(0, Parallelism).Select(_ => WorkAsync(stoppingToken));
        await Task.WhenAll(workers);
    }

    private async Task WorkAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in channel.Reader.ReadAllAsync(stoppingToken))
        {
            Interlocked.Increment(ref active);
            try
            {
                await GradeAsync(job, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
                when (ex is ModelException or UnsupportedImageException or IOException)
            {
                logger.LogWarning(
                    ex,
                    "Grading of submission {SubmissionId} failed",
                    job.SubmissionId
                );
                await repository.SetStatusAsync(
                    job.SubmissionId,
                    SubmissionStatus.Failed,
                    ex.Message
                );
            }
            catch (Exception ex)
            {
                logger.LogError(
                    ex,
                    "Unexpected error while grading submission {SubmissionId}",
                    job.SubmissionId
                );
                await repository.SetStatusAsync(
                    job.SubmissionId,
                    SubmissionStatus.Failed,
                    T("Unexpected error: {0}", ex.Message)
                );
            }
            finally
            {
                Interlocked.Decrement(ref active);
            }
            events.Raise(job.ExamId, job.SubmissionId);
        }
    }

    private async Task GradeAsync(Job job, CancellationToken cancellationToken)
    {
        var exam = await repository.GetAsync(job.ExamId);
        var submission = exam?.Submissions.FirstOrDefault(s => s.Id == job.SubmissionId);
        if (exam is null || submission is null || submission.Status != SubmissionStatus.Queued)
        {
            return;
        }
        if (exam.WithoutAi)
        {
            // Assessed without AI: the teacher assesses every work. The switch may have been turned on while the work waited.
            await repository.SetStatusAsync(job.SubmissionId, SubmissionStatus.New);
            return;
        }

        var local = RoutingModelGateway.RunsLocally(settings.Current(), exam.LocalOnly);
        if (local)
        {
            await localModelGate.WaitAsync(cancellationToken);
        }
        try
        {
            await repository.SetStatusAsync(job.SubmissionId, SubmissionStatus.Grading);
            events.Raise(job.ExamId, job.SubmissionId);
            var images = await PhotosAsync(submission, cancellationToken);
            var context = GradingContext.From(
                exam,
                await PagesAsync(exam, DocumentKind.Task, cancellationToken),
                await PagesAsync(exam, DocumentKind.Lesson, cancellationToken)
            );
            if (job.CriterionId is { } criterionId)
            {
                var suggestion = await grading.GradeCriterionAsync(
                    context,
                    criterionId,
                    images,
                    cancellationToken
                );
                await StoreCriterionAsync(job.SubmissionId, suggestion);
            }
            else
            {
                var suggestion = await grading.GradeAsync(context, images, cancellationToken);
                await StoreAsync(job.SubmissionId, suggestion);
            }
        }
        finally
        {
            if (local)
            {
                localModelGate.Release();
            }
        }
    }

    private async Task<List<byte[]>> PhotosAsync(
        Submission submission,
        CancellationToken cancellationToken
    )
    {
        var images = new List<byte[]>();
        foreach (var image in submission.Images)
        {
            images.Add(
                ImageCover.Apply(
                    await files.ReadAsync(image.RelativePath, cancellationToken),
                    image.Covers,
                    image.Crop
                )
            );
        }
        return images;
    }

    private async Task<List<byte[]>> PagesAsync(
        Exam exam,
        DocumentKind kind,
        CancellationToken cancellationToken
    )
    {
        var pages = new List<byte[]>();
        foreach (var page in exam.PagesOf(kind))
        {
            pages.Add(
                ImageCover.Apply(
                    await files.ReadAsync(page.RelativePath, cancellationToken),
                    page.Covers,
                    page.Crop
                )
            );
        }
        return pages;
    }

    private async Task StoreAsync(Guid submissionId, GradingSuggestion suggestion)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var submission = await db
            .Submissions.Include(s => s.Assessments)
            .FirstOrDefaultAsync(s => s.Id == submissionId);
        if (submission?.Status != SubmissionStatus.Grading)
        {
            // Deleted, or reset because the criteria were replaced while the AI was assessing: the result is for the old criteria.
            return;
        }
        foreach (var item in suggestion.Criteria)
        {
            var assessment = AssessmentOf(db, submission, item.CriterionId);
            assessment.AiLevel = item.Level;
            assessment.AiBetween = item.Between;
            assessment.AiJustification = item.Justification;
            assessment.AiConfidence = item.Confidence;
        }
        submission.AiDescription = suggestion.Description;
        submission.AiOverallComment = suggestion.OverallComment;
        submission.AiStrengths = string.Join("\n", suggestion.Strengths);
        submission.AiNextSteps = string.Join("\n", suggestion.NextSteps);
        submission.ModelId = suggestion.Model;
        submission.ModelProvider = suggestion.Provider;
        submission.GradedAt = DateTimeOffset.Now;
        submission.Status = SubmissionStatus.Suggested;
        submission.ErrorMessage = null;
        await db.SaveChangesAsync();

        logger.Graded(
            submissionId,
            suggestion.Model,
            suggestion.Usage.InputTokens,
            suggestion.Usage.OutputTokens,
            suggestion.Usage.CacheReadTokens,
            suggestion.Usage.CacheWriteTokens
        );
    }

    /// <summary>
    /// Stores the AI's level for one criterion. It replaces the teacher's level, which the teacher confirmed before. The
    /// teacher has not seen the new level yet, so a completed work is open again.
    /// </summary>
    private async Task StoreCriterionAsync(Guid submissionId, CriterionGradingSuggestion suggestion)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var submission = await db
            .Submissions.Include(s => s.Assessments)
            .FirstOrDefaultAsync(s => s.Id == submissionId);
        if (submission?.Status != SubmissionStatus.Grading)
        {
            return;
        }
        var item = suggestion.Criterion;
        var assessment = AssessmentOf(db, submission, item.CriterionId);
        assessment.AiLevel = item.Level;
        assessment.AiBetween = item.Between;
        assessment.AiJustification = item.Justification;
        assessment.AiConfidence = item.Confidence;
        assessment.TeacherLevel = null;
        assessment.TeacherBetween = false;
        submission.ModelId ??= suggestion.Model;
        submission.ModelProvider ??= suggestion.Provider;
        submission.Status = submission.GradedAt is null
            ? SubmissionStatus.New
            : SubmissionStatus.Suggested;
        submission.ErrorMessage = null;
        await db.SaveChangesAsync();

        logger.Graded(
            submissionId,
            suggestion.Model,
            suggestion.Usage.InputTokens,
            suggestion.Usage.OutputTokens,
            suggestion.Usage.CacheReadTokens,
            suggestion.Usage.CacheWriteTokens
        );
    }

    private static CriterionAssessment AssessmentOf(
        AppDbContext db,
        Submission submission,
        Guid criterionId
    )
    {
        var assessment = submission.Assessments.FirstOrDefault(a => a.CriterionId == criterionId);
        if (assessment is null)
        {
            assessment = new CriterionAssessment
            {
                SubmissionId = submission.Id,
                CriterionId = criterionId,
            };
            db.Assessments.Add(assessment);
        }
        return assessment;
    }
}
