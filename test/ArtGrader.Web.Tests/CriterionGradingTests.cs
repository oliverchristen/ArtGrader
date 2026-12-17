using System.Text.Json;
using System.Text.RegularExpressions;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;
using ArtGrader.Core.Storage;
using ArtGrader.Web.Data;
using ArtGrader.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ArtGrader.Web.Tests;

/// <summary>Step 4: the AI assesses one criterion again for the works, through the grading queue.</summary>
public sealed partial class CriterionGradingTests : IAsyncLifetime
{
    private const string NewJustification = "Die Fluchtlinien treffen sich jetzt im Fluchtpunkt.";

    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-criterion-{Guid.NewGuid():N}"
    );
    private ExamRepository repository = null!;
    private GradingQueue queue = null!;
    private Exam exam = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    private sealed class Claude : IAiSettingsSource
    {
        public AiSettings Current() =>
            new(
                AiProvider.Anthropic,
                "test-key",
                AiSettings.DefaultModel,
                AiSettings.DefaultEffort,
                AiSettings.DefaultOllamaUrl,
                null
            );
    }

    /// <summary>Answers each request for one criterion with «partly met, between partly and met».</summary>
    private sealed partial class OneCriterionGateway : IModelGateway
    {
        public Task<ModelJsonResponse> CompleteJsonAsync(
            ModelJsonRequest request,
            CancellationToken cancellationToken
        )
        {
            var key = Key().Match(((TextPart)request.Content[^1]).Text).Groups[1].Value;
            var json = JsonSerializer.Serialize(
                new
                {
                    criterionId = key,
                    level = "partly",
                    between = true,
                    justification = NewJustification,
                    confidence = "medium",
                }
            );
            return Task.FromResult(
                new ModelJsonResponse(json, AiSettings.DefaultModel, new ModelUsage(1, 1, 0, 0))
            );
        }

        [GeneratedRegex(@"criterion (K\d+)")]
        private static partial Regex Key();
    }

    public async ValueTask InitializeAsync()
    {
        Directory.CreateDirectory(root);
        var factory = new Factory(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={Path.Combine(root, "test.db")};Pooling=False")
                .Options
        );
        await using var db = factory.CreateDbContext();
        await db.Database.MigrateAsync();
        repository = new ExamRepository(factory);
        var files = new FileStore(new AppPaths(root));
        var id = await DemoAssignment.CreateAsync(
            AppLanguage.De,
            repository,
            files,
            new DateOnly(2027, 3, 1),
            TestContext.Current.CancellationToken
        );
        exam = (await repository.GetAsync(id))!;
        queue = new GradingQueue(
            factory,
            repository,
            files,
            new SubmissionGradingService(new OneCriterionGateway()),
            new GradingEvents(),
            new Claude(),
            NullLogger<GradingQueue>.Instance
        );
        await queue.StartAsync(TestContext.Current.CancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await queue.StopAsync(CancellationToken.None);
        queue.Dispose();
        Directory.Delete(root, recursive: true);
    }

    [Fact]
    public async Task The_ai_level_replaces_the_teachers_level_and_the_completed_work_is_open_again()
    {
        var criterion = exam.OrderedCriteria().First(c => c.AssessedBy == AssessedBy.Ai);
        var work = exam.Submissions.First(s =>
            s.Status == SubmissionStatus.Completed && s.Images.Count > 0
        );
        var own =
            work.AssessmentFor(criterion.Id).AiLevel == Level.NotMet
                ? Level.Exceeded
                : Level.NotMet;
        work.AssessmentFor(criterion.Id).SetTeacherLevel(own);
        await repository.SaveReviewAsync(work, complete: true);
        var others = Levels(work, criterion.Id);
        var feedback = work.AiOverallComment;

        await queue.EnqueueCriterionAsync(exam.Id, criterion.Id, [work.Id]);
        var graded = await WaitUntilGradedAsync(work.Id);

        var assessment = graded.AssessmentFor(criterion.Id);
        Assert.Null(assessment.TeacherLevel);
        Assert.Equal(Level.PartlyMet, assessment.AiLevel);
        Assert.True(assessment.AiBetween);
        Assert.Equal(NewJustification, assessment.AiJustification);
        Assert.Equal(SubmissionStatus.Suggested, graded.Status);
        Assert.Equal(others, Levels(graded, criterion.Id));
        Assert.Equal(feedback, graded.AiOverallComment);
    }

    private static List<(Guid, Level?, Level?)> Levels(Submission work, Guid except) =>
        [
            .. work
                .Assessments.Where(a => a.CriterionId != except)
                .OrderBy(a => a.CriterionId)
                .Select(a => (a.CriterionId, a.AiLevel, a.TeacherLevel)),
        ];

    private async Task<Submission> WaitUntilGradedAsync(Guid workId)
    {
        for (var attempt = 0; attempt < 100; attempt++)
        {
            var work = (await repository.GetAsync(exam.Id))!.Submissions.Single(s =>
                s.Id == workId
            );
            if (work.Status is not (SubmissionStatus.Queued or SubmissionStatus.Grading))
            {
                Assert.Null(work.ErrorMessage);
                return work;
            }
            await Task.Delay(100, TestContext.Current.CancellationToken);
        }
        throw new TimeoutException("The AI did not assess the work.");
    }
}
