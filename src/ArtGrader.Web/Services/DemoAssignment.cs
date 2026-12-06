using System.Text.Json;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;
using ArtGrader.Web.Data;

namespace ArtGrader.Web.Services;

/// <summary>
/// An assignment with five generated drawings and finished AI suggestions, so that a teacher can try ArtGrader before
/// they have an API key. The texts come from a real run of Claude in each app language (Demo/demo.*.json).
/// </summary>
public static class DemoAssignment
{
    public static Exam Load(AppLanguage language, DateOnly date)
    {
        using var stream = Resource($"demo.{language.ToString().ToLowerInvariant()}.json");
        var exam = JsonSerializer.Deserialize<Exam>(stream)
            ?? throw new InvalidOperationException($"The demo assignment for {language} is empty.");
        exam.Id = Guid.NewGuid();
        exam.Title += " (Demo)";
        exam.Date = date;
        exam.CreatedAt = DateTimeOffset.Now;

        var criterionIds = new Dictionary<Guid, Guid>();
        foreach (var category in exam.Categories)
        {
            category.Id = Guid.NewGuid();
            category.ExamId = exam.Id;
            foreach (var criterion in category.Criteria)
            {
                criterionIds[criterion.Id] = Guid.NewGuid();
                criterion.Id = criterionIds[criterion.Id];
                criterion.CategoryId = category.Id;
            }
        }
        var created = DateTimeOffset.Now;
        foreach (var submission in exam.Submissions)
        {
            submission.Id = Guid.NewGuid();
            submission.ExamId = exam.Id;
            // One second apart, so that the works keep their order on the cover of the assignment.
            submission.CreatedAt = created = created.AddSeconds(1);
            submission.GradedAt = created;
            foreach (var image in submission.Images)
            {
                image.Id = Guid.NewGuid();
                image.SubmissionId = submission.Id;
            }
            foreach (var assessment in submission.Assessments)
            {
                assessment.Id = Guid.NewGuid();
                assessment.SubmissionId = submission.Id;
                assessment.CriterionId = criterionIds[assessment.CriterionId];
            }
        }
        return exam;
    }

    public static async Task<Guid> CreateAsync(
        AppLanguage language,
        ExamRepository repository,
        FileStore files,
        DateOnly date,
        CancellationToken cancellationToken
    )
    {
        var exam = Load(language, date);
        foreach (var image in exam.Submissions.SelectMany(s => s.Images))
        {
            await using var photo = Resource(image.RelativePath);
            image.OriginalName = "";
            image.RelativePath = await files.SaveSubmissionImageAsync(
                exam.Id,
                photo,
                cancellationToken
            );
        }
        await repository.AddExamAsync(exam);
        return exam.Id;
    }

    private static Stream Resource(string name) =>
        typeof(DemoAssignment).Assembly.GetManifestResourceStream(name)
        ?? throw new InvalidOperationException($"The demo file {name} is missing.");
}
