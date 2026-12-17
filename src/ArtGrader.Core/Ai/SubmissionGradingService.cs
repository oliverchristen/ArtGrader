using System.Text;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Images;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

public sealed record GradingCriterion(Guid Id, string Category, string Text);

public sealed record GradingContext(
    string ExerciseText,
    IReadOnlyList<byte[]> ExercisePages,
    IReadOnlyList<GradingCriterion> Criteria,
    bool LocalOnly = false,
    string LessonText = "",
    IReadOnlyList<byte[]>? LessonPages = null,
    bool WithFeedback = true
)
{
    public const int MaxLessonCharacters = 20000;

    public static GradingContext From(
        Exam exam,
        IReadOnlyList<byte[]>? exercisePages,
        IReadOnlyList<byte[]>? lessonPages = null
    ) =>
        new(
            exam.ExerciseText,
            exercisePages ?? [],
            [
                .. exam
                    .Categories.OrderBy(c => c.Order)
                    .SelectMany(c =>
                        c.Criteria.OrderBy(k => k.Order)
                            .Where(k => k.AssessedBy == AssessedBy.Ai)
                            .Select(k => new GradingCriterion(k.Id, c.Name, k.Text))
                    ),
            ],
            exam.LocalOnly,
            exam.LessonText,
            lessonPages,
            exam.AiWritesFeedback
        );
}

public sealed record CriterionSuggestion(
    Guid CriterionId,
    Level Level,
    string Justification,
    Confidence Confidence,
    bool Between = false
);

public sealed record GradingSuggestion(
    string Description,
    IReadOnlyList<CriterionSuggestion> Criteria,
    string OverallComment,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> NextSteps,
    string Model,
    ModelUsage Usage,
    AiProvider Provider = AiProvider.Anthropic
);

public sealed record CriterionGradingSuggestion(
    CriterionSuggestion Criterion,
    string Model,
    ModelUsage Usage,
    AiProvider Provider
);

public sealed class SubmissionGradingService(IModelGateway claude)
{
    public async Task<GradingSuggestion> GradeAsync(
        GradingContext context,
        IReadOnlyList<byte[]> images,
        CancellationToken cancellationToken
    )
    {
        if (context.Criteria.Count == 0)
        {
            throw new ModelException(T("This assignment has no criteria that the AI assesses."));
        }
        if (images.Count == 0)
        {
            throw new ModelException(T("There is no photo for this work."));
        }

        var keys = CriterionKeys(context.Criteria);
        var content = await PhotosAsync(images, cancellationToken);
        content.Add(new TextPart(Prompts.GradingInstruction(images.Count, context.WithFeedback)));

        var response = await claude.CompleteJsonAsync(
            new ModelJsonRequest(
                Prompts.GradingSystem,
                SharedContext(context, keys),
                content,
                Schemas.Grading(context.WithFeedback),
                LocalOnly: context.LocalOnly
            ),
            cancellationToken
        );

        var parsed = GradingResponseValidator.Parse(response.Json, keys);
        return parsed with
        {
            Model = response.Model,
            Usage = response.Usage,
            Provider = response.Provider,
        };
    }

    /// <summary>
    /// Assesses the work against one criterion only. The task and all criteria go along as for a whole work, so that the
    /// AI understands the criterion in its context and the shared part of the request stays the same.
    /// </summary>
    public async Task<CriterionGradingSuggestion> GradeCriterionAsync(
        GradingContext context,
        Guid criterionId,
        IReadOnlyList<byte[]> images,
        CancellationToken cancellationToken
    )
    {
        if (images.Count == 0)
        {
            throw new ModelException(T("There is no photo for this work."));
        }
        var keys = CriterionKeys(context.Criteria);
        var key = keys.Where(k => k.Value == criterionId).Select(k => k.Key).FirstOrDefault()
            ?? throw new ModelException(T("The AI does not assess this criterion."));

        var content = await PhotosAsync(images, cancellationToken);
        content.Add(new TextPart(Prompts.CriterionGradingInstruction(images.Count, key)));

        var response = await claude.CompleteJsonAsync(
            new ModelJsonRequest(
                Prompts.GradingSystem,
                SharedContext(context, keys),
                content,
                Schemas.CriterionGrading(),
                LocalOnly: context.LocalOnly
            ),
            cancellationToken
        );

        return new CriterionGradingSuggestion(
            GradingResponseValidator.ParseCriterion(response.Json, key, criterionId),
            response.Model,
            response.Usage,
            response.Provider
        );
    }

    private static async Task<List<ContentPart>> PhotosAsync(
        IReadOnlyList<byte[]> images,
        CancellationToken cancellationToken
    )
    {
        var content = new List<ContentPart>();
        for (var i = 0; i < images.Count; i++)
        {
            var jpeg = await ImagePreprocessor.ToJpegAsync(
                new MemoryStream(images[i]),
                ImagePreprocessor.ModelMaxSide,
                cancellationToken
            );
            content.Add(new TextPart($"Image {i + 1} of {images.Count}:"));
            content.Add(new ImagePart(jpeg));
        }
        return content;
    }

    private const string LessonNote =
        "The teaching material shows what the lessons covered. Use it only as background, "
        + "to understand the criteria correctly. Assess only against the criteria.";

    public static IReadOnlyDictionary<string, Guid> CriterionKeys(
        IReadOnlyList<GradingCriterion> criteria
    ) => criteria.Select((c, i) => (Key: $"K{i + 1}", c.Id)).ToDictionary(x => x.Key, x => x.Id);

    public static IReadOnlyList<ContentPart> SharedContext(
        GradingContext context,
        IReadOnlyDictionary<string, Guid> keys
    )
    {
        var parts = new List<ContentPart>();
        for (var i = 0; i < context.ExercisePages.Count; i++)
        {
            parts.Add(new TextPart($"Task sheet, page {i + 1} of {context.ExercisePages.Count}:"));
            parts.Add(new ImagePart(context.ExercisePages[i]));
        }
        if (!string.IsNullOrWhiteSpace(context.ExerciseText))
        {
            parts.Add(new TextPart("<task>\n" + context.ExerciseText.Trim() + "\n</task>"));
        }
        var lessonPages = context.LessonPages ?? [];
        for (var i = 0; i < lessonPages.Count; i++)
        {
            parts.Add(new TextPart($"Teaching material, page {i + 1} of {lessonPages.Count}:"));
            parts.Add(new ImagePart(lessonPages[i]));
        }
        if (lessonPages.Count > 0 && string.IsNullOrWhiteSpace(context.LessonText))
        {
            parts.Add(new TextPart(LessonNote));
        }
        if (!string.IsNullOrWhiteSpace(context.LessonText))
        {
            var lesson = context.LessonText.Trim();
            if (lesson.Length > GradingContext.MaxLessonCharacters)
            {
                lesson = lesson[..GradingContext.MaxLessonCharacters];
            }
            parts.Add(
                new TextPart(
                    "<teaching_material>\n" + lesson + "\n</teaching_material>\n" + LessonNote
                )
            );
        }

        var byId = context.Criteria.ToDictionary(c => c.Id);
        var rubric = new StringBuilder("<criteria>\n");
        foreach (
            var group in keys.Select(k => (k.Key, Criterion: byId[k.Value]))
                .GroupBy(x => x.Criterion.Category)
        )
        {
            rubric.Append("Category: ").Append(group.Key).Append('\n');
            foreach (var (key, criterion) in group)
            {
                rubric.Append("- ").Append(key).Append(": ").Append(criterion.Text).Append('\n');
            }
        }
        rubric.Append("</criteria>\n");
        rubric
            .Append("Return exactly one entry for each criterion (")
            .Append(string.Join(", ", keys.Keys))
            .Append("). ");
        rubric.Append("Use the key (for example K1) as criterionId.");
        parts.Add(new TextPart(rubric.ToString()));
        return parts;
    }
}
