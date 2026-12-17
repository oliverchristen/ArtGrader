using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Data;

public sealed class ExamRepository(IDbContextFactory<AppDbContext> factory)
{
    public async Task<List<ExamSummary>> ListAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var exams = await db
            .Exams.AsNoTracking()
            .Select(e => new ExamSummary(
                e.Id,
                e.Title,
                e.SchoolClass,
                e.Date,
                e.Submissions.Count,
                e.Submissions.Count(s => s.Status == SubmissionStatus.Completed),
                e.Submissions.SelectMany(s => s.Images).Count(),
                new List<string>()
            ))
            .ToListAsync();

        var examIds = exams.Select(e => e.Id).ToList();
        var covers = await db
            .Images.AsNoTracking()
            .Join(
                db.Submissions,
                i => i.SubmissionId,
                s => s.Id,
                (i, s) =>
                    new
                    {
                        s.ExamId,
                        s.CreatedAt,
                        i.Order,
                        i.RelativePath,
                    }
            )
            .Where(x => examIds.Contains(x.ExamId) && x.Order == 0)
            .ToListAsync();
        foreach (var exam in exams)
        {
            exam.Covers.AddRange(
                covers
                    .Where(c => c.ExamId == exam.Id)
                    .OrderBy(c => c.CreatedAt)
                    .Take(3)
                    .Select(c => c.RelativePath)
            );
        }
        return
        [
            .. exams
                .OrderByDescending(e => e.Date)
                .ThenBy(e => e.Title, StringComparer.CurrentCulture),
        ];
    }

    public async Task<Exam?> GetAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db
            .Exams.AsNoTracking()
            .Include(e => e.Categories)
                .ThenInclude(c => c.Criteria)
            .Include(e => e.Submissions)
                .ThenInclude(s => s.Images)
            .Include(e => e.Submissions)
                .ThenInclude(s => s.Assessments)
            .Include(e => e.Pages)
            .AsSplitQuery()
            .FirstOrDefaultAsync(e => e.Id == id);
        if (exam is null)
        {
            return null;
        }

        exam.Categories = [.. exam.Categories.OrderBy(c => c.Order)];
        foreach (var category in exam.Categories)
        {
            category.Criteria = [.. category.Criteria.OrderBy(k => k.Order)];
        }
        exam.Pages = [.. exam.Pages.OrderBy(p => p.Kind).ThenBy(p => p.Order)];
        exam.Submissions =
        [
            .. exam.Submissions.OrderBy(
                s => s.StudentName,
                StringComparer.CurrentCultureIgnoreCase
            ),
        ];
        foreach (var submission in exam.Submissions)
        {
            submission.Images = [.. submission.Images.OrderBy(i => i.Order)];
        }

        return exam;
    }

    public async Task<Exam> CreateAsync(
        string title,
        string schoolClass,
        DateOnly date,
        bool withoutAi = false
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = new Exam
        {
            Title = title.Trim(),
            SchoolClass = schoolClass.Trim(),
            Date = date,
            WithoutAi = withoutAi,
        };
        db.Exams.Add(exam);
        await db.SaveChangesAsync();
        return exam;
    }

    /// <summary>Stores a complete assignment with its rubric, works and assessments, for example the demo.</summary>
    public async Task AddExamAsync(Exam exam)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.Exams.Add(exam);
        await db.SaveChangesAsync();
    }

    /// <summary>Saves title, class and date from the page header. An empty title keeps the current one.</summary>
    public async Task<string> SaveExamHeaderAsync(
        Guid examId,
        string title,
        string schoolClass,
        DateOnly date
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.FirstAsync(e => e.Id == examId);
        if (!string.IsNullOrWhiteSpace(title))
        {
            exam.Title = title.Trim();
        }
        exam.SchoolClass = schoolClass.Trim();
        exam.Date = date;
        await db.SaveChangesAsync();
        return exam.Title;
    }

    public async Task SetLocalOnlyAsync(Guid examId, bool localOnly)
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.FirstAsync(e => e.Id == examId);
        exam.LocalOnly = localOnly;
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Turns «Assess without AI» on or off. Works waiting for the AI go back to new: the queue would not assess them anyway.
    /// </summary>
    public async Task SetWithoutAiAsync(Guid examId, bool withoutAi)
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.Include(e => e.Submissions).FirstAsync(e => e.Id == examId);
        exam.WithoutAi = withoutAi;
        if (withoutAi)
        {
            foreach (
                var submission in exam.Submissions.Where(s => s.Status == SubmissionStatus.Queued)
            )
            {
                submission.Status = SubmissionStatus.New;
            }
        }
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Turns «Do not generate feedback with AI» on or off. The AI feedback that is already there stays stored: it is only
    /// hidden while the switch is on.
    /// </summary>
    public async Task SetWithoutAiFeedbackAsync(Guid examId, bool withoutAiFeedback)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db
            .Exams.Where(e => e.Id == examId)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.WithoutAiFeedback, withoutAiFeedback));
    }

    /// <summary>The student's own grade; null removes it.</summary>
    public async Task SetSelfAssessmentAsync(Guid submissionId, decimal? grade)
    {
        await using var db = await factory.CreateDbContextAsync();
        var submission = await db.Submissions.FirstAsync(s => s.Id == submissionId);
        submission.SelfAssessment = grade;
        await db.SaveChangesAsync();
    }

    /// <summary>Saves the grade calculation. Points that do not decrease from «übertroffen» to «nicht erfüllt» are not saved.</summary>
    public async Task<bool> UpdateGradingSettingsAsync(Guid examId, GradingSettings settings)
    {
        if (!settings.HasDescendingPoints)
        {
            return false;
        }
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.FirstAsync(e => e.Id == examId);
        exam.Settings = new GradingSettings
        {
            PointsExceeded = settings.PointsExceeded,
            PointsMet = settings.PointsMet,
            PointsPartlyMet = settings.PointsPartlyMet,
            PointsNotMet = settings.PointsNotMet,
            RoundingStep = settings.RoundingStep,
            MinGrade = settings.MinGrade,
            MaxGrade = settings.MaxGrade,
        };
        await db.SaveChangesAsync();
        return true;
    }

    public async Task SaveRubricAsync(Guid examId, IReadOnlyList<RubricCategory> categories)
    {
        await using var db = await factory.CreateDbContextAsync();
        var existing = await db
            .Categories.Include(c => c.Criteria)
            .Where(c => c.ExamId == examId)
            .ToListAsync();

        var keepCategoryIds = categories.Select(c => c.Id).ToHashSet();
        var keepCriterionIds = categories.SelectMany(c => c.Criteria).Select(k => k.Id).ToHashSet();
        db.Criteria.RemoveRange(
            existing.SelectMany(c => c.Criteria).Where(k => !keepCriterionIds.Contains(k.Id))
        );
        db.Categories.RemoveRange(existing.Where(c => !keepCategoryIds.Contains(c.Id)));

        var existingCategories = existing.ToDictionary(c => c.Id);
        var existingCriteria = existing.SelectMany(c => c.Criteria).ToDictionary(k => k.Id);
        for (var i = 0; i < categories.Count; i++)
        {
            var source = categories[i];
            if (!existingCategories.TryGetValue(source.Id, out var category))
            {
                category = new RubricCategory { Id = source.Id, ExamId = examId };
                db.Categories.Add(category);
            }
            category.Name = source.Name.Trim();
            category.Order = i;

            for (var j = 0; j < source.Criteria.Count; j++)
            {
                var sourceCriterion = source.Criteria[j];
                if (!existingCriteria.TryGetValue(sourceCriterion.Id, out var criterion))
                {
                    criterion = new RubricCriterion { Id = sourceCriterion.Id };
                    db.Criteria.Add(criterion);
                }
                criterion.CategoryId = category.Id;
                criterion.Text = sourceCriterion.Text.Trim();
                criterion.Weight = sourceCriterion.Weight;
                criterion.AssessedBy = sourceCriterion.AssessedBy;
                criterion.Competence = sourceCriterion.Competence;
                criterion.Order = j;
            }
        }

        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Replaces all criteria, for example with the ones the AI proposes, and resets the assessments of all works, which
    /// belong to the old criteria. The photos and names of the works stay.
    /// </summary>
    public async Task ReplaceRubricAsync(Guid examId, IReadOnlyList<RubricCategory> categories)
    {
        await SaveRubricAsync(examId, categories);
        await using var db = await factory.CreateDbContextAsync();
        var submissions = db.Submissions.Where(s => s.ExamId == examId);
        await db
            .Assessments.Where(a => submissions.Any(s => s.Id == a.SubmissionId))
            .ExecuteDeleteAsync();
        await submissions.ExecuteUpdateAsync(x =>
            x.SetProperty(s => s.Status, SubmissionStatus.New)
                .SetProperty(s => s.ErrorMessage, (string?)null)
                .SetProperty(s => s.AiDescription, "")
                .SetProperty(s => s.AiOverallComment, "")
                .SetProperty(s => s.AiStrengths, "")
                .SetProperty(s => s.AiNextSteps, "")
                .SetProperty(s => s.TeacherComment, "")
                .SetProperty(s => s.FinalGradeOverride, (decimal?)null)
                .SetProperty(s => s.ModelId, (string?)null)
                .SetProperty(s => s.ModelProvider, (AiProvider?)null)
                .SetProperty(s => s.GradedAt, (DateTimeOffset?)null)
        );
    }

    public async Task<List<string>> DeletePhotosAsync(IReadOnlyCollection<Guid> examIds)
    {
        await using var db = await factory.CreateDbContextAsync();
        var images = await db
            .Submissions.Where(s => examIds.Contains(s.ExamId))
            .SelectMany(s => s.Images)
            .ToListAsync();
        db.Images.RemoveRange(images);
        await db.SaveChangesAsync();
        return [.. images.Select(i => i.RelativePath)];
    }

    public async Task DeleteExamAsync(Guid id)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db.Exams.Where(e => e.Id == id).ExecuteDeleteAsync();
    }

    public async Task<Submission> AddSubmissionAsync(
        Guid examId,
        string? studentName,
        IReadOnlyList<SubmissionImage> images
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var submission = new Submission { ExamId = examId };
        await ApplyNameAsync(db, submission, studentName);
        foreach (var (image, index) in images.Select((img, i) => (img, i)))
        {
            image.SubmissionId = submission.Id;
            image.Order = index;
            submission.Images.Add(image);
        }
        db.Submissions.Add(submission);
        await db.SaveChangesAsync();
        return submission;
    }

    public async Task AddImagesAsync(Guid submissionId, IReadOnlyList<SubmissionImage> images)
    {
        await using var db = await factory.CreateDbContextAsync();
        var next = await db
            .Images.Where(i => i.SubmissionId == submissionId)
            .Select(i => (int?)i.Order)
            .MaxAsync()
            ?? -1;
        foreach (var image in images)
        {
            image.SubmissionId = submissionId;
            image.Order = ++next;
            db.Images.Add(image);
        }
        await db.SaveChangesAsync();
    }

    public async Task SetClassListAsync(Guid examId, string classList)
    {
        await using var db = await factory.CreateDbContextAsync();
        await db
            .Exams.Where(e => e.Id == examId)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ClassList, classList));
    }

    /// <summary>Adds a page at the end of a document, for example a photo of the next page of the task sheet.</summary>
    public async Task AddDocumentPageAsync(Guid examId, DocumentKind kind, string relativePath)
    {
        await using var db = await factory.CreateDbContextAsync();
        var next = await db
            .Pages.Where(p => p.ExamId == examId && p.Kind == kind)
            .Select(p => (int?)p.Order)
            .MaxAsync()
            ?? -1;
        db.Pages.Add(
            new DocumentPage
            {
                ExamId = examId,
                Kind = kind,
                Order = next + 1,
                RelativePath = relativePath,
            }
        );
        await db.SaveChangesAsync();
    }

    public async Task<bool> SubmissionExistsAsync(Guid examId, Guid submissionId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Submissions.AnyAsync(s => s.Id == submissionId && s.ExamId == examId);
    }

    public async Task<SubmissionImage?> GetImageAsync(Guid imageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Images.AsNoTracking().FirstOrDefaultAsync(i => i.Id == imageId);
    }

    public async Task SetImageEditsAsync(
        Guid imageId,
        IReadOnlyList<CoverArea> covers,
        CoverArea? crop
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var image = await db.Images.FirstAsync(i => i.Id == imageId);
        image.Covers = [.. covers.Select(Copy)];
        image.Crop = crop is null ? null : Copy(crop);
        await db.SaveChangesAsync();
    }

    /// <summary>After a turn: the new file and the bars and crop at their turned places.</summary>
    public async Task SetImageFileAsync(
        Guid imageId,
        string relativePath,
        IReadOnlyList<CoverArea> covers,
        CoverArea? crop
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var image = await db.Images.FirstAsync(i => i.Id == imageId);
        image.RelativePath = relativePath;
        image.Covers = [.. covers.Select(Copy)];
        image.Crop = crop is null ? null : Copy(crop);
        await db.SaveChangesAsync();
    }

    /// <summary>After a turn: the new file and the bars and crop at their turned places.</summary>
    public async Task SetPageFileAsync(
        Guid pageId,
        string relativePath,
        IReadOnlyList<CoverArea> covers,
        CoverArea? crop
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var page = await db.Pages.FirstAsync(p => p.Id == pageId);
        page.RelativePath = relativePath;
        page.Covers = [.. covers.Select(Copy)];
        page.Crop = crop is null ? null : Copy(crop);
        await db.SaveChangesAsync();
    }

    public async Task SetPageEditsAsync(
        Guid pageId,
        IReadOnlyList<CoverArea> covers,
        CoverArea? crop
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var page = await db.Pages.FirstAsync(p => p.Id == pageId);
        page.Covers = [.. covers.Select(Copy)];
        page.Crop = crop is null ? null : Copy(crop);
        await db.SaveChangesAsync();
    }

    public async Task<DocumentPage?> GetPageAsync(Guid pageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.Pages.AsNoTracking().FirstOrDefaultAsync(p => p.Id == pageId);
    }

    public async Task<List<string>> SetDocumentAsync(
        Guid examId,
        DocumentKind kind,
        StoredFile? file,
        string text,
        IReadOnlyList<string> pagePaths
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.FirstAsync(e => e.Id == examId);
        switch (kind)
        {
            case DocumentKind.Task:
                exam.ExerciseFile = file;
                exam.ExerciseText = text;
                break;
            case DocumentKind.Rubric:
                exam.RubricFile = file;
                exam.RubricText = text;
                break;
            case DocumentKind.Lesson:
            default:
                exam.LessonFile = file;
                exam.LessonText = text;
                break;
        }
        var old = await db.Pages.Where(p => p.ExamId == examId && p.Kind == kind).ToListAsync();
        db.Pages.RemoveRange(old);
        db.Pages.AddRange(
            pagePaths.Select(
                (path, index) =>
                    new DocumentPage
                    {
                        ExamId = examId,
                        Kind = kind,
                        Order = index,
                        RelativePath = path,
                    }
            )
        );
        await db.SaveChangesAsync();
        return [.. old.Select(p => p.RelativePath)];
    }

    public async Task SetDocumentTextAsync(Guid examId, DocumentKind kind, string text)
    {
        await using var db = await factory.CreateDbContextAsync();
        var exam = await db.Exams.FirstAsync(e => e.Id == examId);
        switch (kind)
        {
            case DocumentKind.Task:
                exam.ExerciseText = text;
                break;
            case DocumentKind.Rubric:
                exam.RubricText = text;
                break;
            case DocumentKind.Lesson:
            default:
                exam.LessonText = text;
                break;
        }
        await db.SaveChangesAsync();
    }

    private static CoverArea Copy(CoverArea area) =>
        new()
        {
            X = area.X,
            Y = area.Y,
            Width = area.Width,
            Height = area.Height,
        };

    public async Task<List<SubmissionImage>> RemoveImageAsync(Guid imageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var image = await db.Images.FirstOrDefaultAsync(i => i.Id == imageId);
        if (image is null)
        {
            return [];
        }
        db.Images.Remove(image);
        await db.SaveChangesAsync();
        return [image];
    }

    /// <summary>
    /// Moves one photo of a work into a new work with a random name: the opposite of merging.
    /// Returns null when the photo is the only one of its work, which would leave an empty work behind.
    /// </summary>
    public async Task<Submission?> SplitImageAsync(Guid imageId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var image = await db.Images.FirstOrDefaultAsync(i => i.Id == imageId);
        if (image is null)
        {
            return null;
        }
        var source = await db
            .Submissions.Include(s => s.Images)
            .FirstAsync(s => s.Id == image.SubmissionId);
        if (source.Images.Count < 2)
        {
            return null;
        }

        var split = new Submission { ExamId = source.ExamId };
        await ApplyNameAsync(db, split, null);
        db.Submissions.Add(split);
        image.SubmissionId = split.Id;
        image.Order = 0;
        foreach (
            var (rest, index) in source
                .Images.Where(i => i.Id != imageId)
                .OrderBy(i => i.Order)
                .Select((img, i) => (img, i))
        )
        {
            rest.Order = index;
        }
        await db.SaveChangesAsync();
        return split;
    }

    public async Task MergeSubmissionsAsync(Guid targetId, IReadOnlyList<Guid> sourceIds)
    {
        await using var db = await factory.CreateDbContextAsync();
        var target = await db.Submissions.Include(s => s.Images).FirstAsync(s => s.Id == targetId);
        var sources = await db
            .Submissions.Include(s => s.Images)
            .Where(s => sourceIds.Contains(s.Id) && s.Id != targetId)
            .ToListAsync();
        var next = target.Images.Count == 0 ? -1 : target.Images.Max(i => i.Order);
        foreach (var source in sources.OrderBy(s => s.CreatedAt))
        {
            foreach (var image in source.Images.OrderBy(i => i.Order))
            {
                image.SubmissionId = target.Id;
                image.Order = ++next;
            }
        }
        await db.SaveChangesAsync();
        db.Submissions.RemoveRange(sources);
        await db.SaveChangesAsync();
    }

    public async Task<(string Name, bool Placeholder)> RenameSubmissionAsync(
        Guid submissionId,
        string? name
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        var submission = await db.Submissions.FirstAsync(s => s.Id == submissionId);
        await ApplyNameAsync(db, submission, name);
        await db.SaveChangesAsync();
        return (submission.StudentName, submission.HasPlaceholderName);
    }

    public async Task<int> ReplaceGeneratedNamesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var candidates = await db
            .Submissions.Include(s => s.Images)
            .Where(s => !s.HasPlaceholderName)
            .ToListAsync();
        var replaced = 0;
        foreach (
            var submission in candidates.Where(s =>
                Pseudonyms.LooksGenerated(s.StudentName, s.Images.Select(i => i.OriginalName))
            )
        )
        {
            await ApplyNameAsync(db, submission, null);
            replaced++;
        }
        await db.SaveChangesAsync();
        return replaced;
    }

    /// <summary>
    /// After a change of the app language: gives the random names the words of the new language, so that one class does
    /// not mix «Fuchs Indigo» with «Indigo Fox». A name that is already taken in the assignment gets a new random name.
    /// </summary>
    public async Task TranslatePlaceholderNamesAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        var submissions = await db.Submissions.ToListAsync();
        foreach (var exam in submissions.GroupBy(s => s.ExamId))
        {
            var taken = exam.Where(s => !s.HasPlaceholderName)
                .Select(s => s.StudentName)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (
                var submission in exam.Where(s => s.HasPlaceholderName).OrderBy(s => s.CreatedAt)
            )
            {
                var translated = Pseudonyms.Translate(submission.StudentName, Language.Current);
                submission.StudentName =
                    translated is not null && !taken.Contains(translated)
                        ? translated
                        : Pseudonyms.Next(taken);
                taken.Add(submission.StudentName);
            }
        }
        await db.SaveChangesAsync();
    }

    private static async Task ApplyNameAsync(AppDbContext db, Submission submission, string? name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            submission.StudentName = name.Trim();
            submission.HasPlaceholderName = false;
            return;
        }
        var taken = await db
            .Submissions.Where(s => s.ExamId == submission.ExamId && s.Id != submission.Id)
            .Select(s => s.StudentName)
            .ToListAsync();
        taken.AddRange(
            db.Submissions.Local.Where(s => s.ExamId == submission.ExamId && s.Id != submission.Id)
                .Select(s => s.StudentName)
        );
        submission.StudentName = Pseudonyms.Next(taken);
        submission.HasPlaceholderName = true;
    }

    public async Task<List<SubmissionImage>> DeleteSubmissionAsync(Guid submissionId)
    {
        await using var db = await factory.CreateDbContextAsync();
        var submission = await db
            .Submissions.Include(s => s.Images)
            .FirstOrDefaultAsync(s => s.Id == submissionId);
        if (submission is null)
        {
            return [];
        }
        db.Submissions.Remove(submission);
        await db.SaveChangesAsync();
        return submission.Images;
    }

    public async Task SaveReviewAsync(Submission source, bool complete)
    {
        await using var db = await factory.CreateDbContextAsync();
        var submission = await db
            .Submissions.Include(s => s.Assessments)
            .FirstAsync(s => s.Id == source.Id);
        submission.TeacherComment = source.TeacherComment;
        submission.FinalGradeOverride = source.FinalGradeOverride;
        submission.SelfAssessment = source.SelfAssessment;
        if (
            source.StudentName.Trim() != submission.StudentName
            || string.IsNullOrWhiteSpace(source.StudentName)
        )
        {
            await ApplyNameAsync(db, submission, source.StudentName);
            source.StudentName = submission.StudentName;
            source.HasPlaceholderName = submission.HasPlaceholderName;
        }
        foreach (var sourceAssessment in source.Assessments)
        {
            var assessment = submission.Assessments.FirstOrDefault(a =>
                a.CriterionId == sourceAssessment.CriterionId
            );
            if (assessment is null)
            {
                assessment = new CriterionAssessment
                {
                    SubmissionId = submission.Id,
                    CriterionId = sourceAssessment.CriterionId,
                };
                db.Assessments.Add(assessment);
            }
            assessment.TeacherLevel = sourceAssessment.TeacherLevel;
            assessment.TeacherBetween = sourceAssessment.TeacherBetween;
        }
        if (complete)
        {
            submission.Status = SubmissionStatus.Completed;
        }
        else if (submission.Status == SubmissionStatus.Completed)
        {
            submission.Status = SubmissionStatus.Suggested;
        }
        await db.SaveChangesAsync();
    }

    public async Task SetStatusAsync(
        Guid submissionId,
        SubmissionStatus status,
        string? error = null
    )
    {
        await using var db = await factory.CreateDbContextAsync();
        await db
            .Submissions.Where(s => s.Id == submissionId)
            .ExecuteUpdateAsync(s =>
                s.SetProperty(x => x.Status, status).SetProperty(x => x.ErrorMessage, error)
            );
    }

    public async Task ResetInterruptedAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        await db
            .Submissions.Where(s =>
                s.Status == SubmissionStatus.Queued || s.Status == SubmissionStatus.Grading
            )
            .ExecuteUpdateAsync(s =>
                s.SetProperty(
                    x => x.Status,
                    x => x.GradedAt == null ? SubmissionStatus.New : SubmissionStatus.Suggested
                )
            );
    }
}

public sealed record ExamSummary(
    Guid Id,
    string Title,
    string SchoolClass,
    DateOnly Date,
    int SubmissionCount,
    int CompletedCount,
    int PhotoCount,
    List<string> Covers
);
