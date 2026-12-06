using System.Text.Json;
using ArtGrader.Core.Documents;
using ArtGrader.Core.Domain;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

public sealed class RubricImportService(IModelGateway claude)
{
    public async Task<List<RubricCategory>> ImportAsync(
        string rubricText,
        IReadOnlyList<byte[]> rubricPages,
        string? exerciseText,
        bool localOnly,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(rubricText) && rubricPages.Count == 0)
        {
            throw new ModelException(T("The assessment sheet is empty."));
        }
        var shared = new List<ContentPart>();
        for (var i = 0; i < rubricPages.Count; i++)
        {
            shared.Add(new TextPart($"Assessment sheet, page {i + 1} of {rubricPages.Count}:"));
            shared.Add(new ImagePart(rubricPages[i]));
        }
        if (!string.IsNullOrWhiteSpace(rubricText))
        {
            shared.Add(
                new TextPart("<assessment_sheet>\n" + rubricText.Trim() + "\n</assessment_sheet>")
            );
        }

        var response = await claude.CompleteJsonAsync(
            new ModelJsonRequest(
                Prompts.RubricImportSystem,
                shared,
                [new TextPart(Prompts.RubricImportInstruction(exerciseText))],
                Schemas.Rubric(),
                Quick: true,
                LocalOnly: localOnly
            ),
            cancellationToken
        );

        return Parse(response.Json);
    }

    /// <summary>
    /// Proposes criteria from the task when there is no assessment sheet. The teacher adjusts them afterwards.
    /// </summary>
    public async Task<List<RubricCategory>> GenerateAsync(
        string exerciseText,
        IReadOnlyList<byte[]> exercisePages,
        string? lessonText,
        bool localOnly,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(exerciseText) && exercisePages.Count == 0)
        {
            throw new ModelException(T("The task is empty."));
        }
        var shared = new List<ContentPart>();
        for (var i = 0; i < exercisePages.Count; i++)
        {
            shared.Add(new TextPart($"Task, page {i + 1} of {exercisePages.Count}:"));
            shared.Add(new ImagePart(exercisePages[i]));
        }
        if (!string.IsNullOrWhiteSpace(exerciseText))
        {
            shared.Add(new TextPart("<task>\n" + exerciseText.Trim() + "\n</task>"));
        }
        if (!string.IsNullOrWhiteSpace(lessonText))
        {
            var lesson = lessonText.Trim();
            shared.Add(
                new TextPart(
                    "<teaching_material>\n"
                        + (
                            lesson.Length > GradingContext.MaxLessonCharacters
                                ? lesson[..GradingContext.MaxLessonCharacters]
                                : lesson
                        )
                        + "\n</teaching_material>"
                )
            );
        }

        var response = await claude.CompleteJsonAsync(
            new ModelJsonRequest(
                Prompts.RubricGenerateSystem,
                shared,
                [
                    new TextPart(
                        "Propose assessment criteria for this task, in the requested JSON structure."
                    ),
                ],
                Schemas.Rubric(),
                LocalOnly: localOnly
            ),
            cancellationToken
        );

        return Parse(response.Json);
    }

    public static List<RubricCategory> Parse(string json)
    {
        RubricDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<RubricDto>(json, JsonOptions.Web);
        }
        catch (JsonException ex)
        {
            throw new ModelException(T("The AI's answer could not be read. Please try again."), ex);
        }

        var categories = new List<RubricCategory>();
        var categoryIndex = 0;
        foreach (var category in dto?.Categories ?? [])
        {
            var entity = new RubricCategory
            {
                Name = (category.Name ?? "").Trim(),
                Order = categoryIndex,
            };
            var criterionIndex = 0;
            foreach (var criterion in category.Criteria ?? [])
            {
                if (string.IsNullOrWhiteSpace(criterion.Text))
                {
                    continue;
                }
                entity.Criteria.Add(
                    new RubricCriterion
                    {
                        CategoryId = entity.Id,
                        Text = criterion.Text.Trim(),
                        Order = criterionIndex++,
                        AssessedBy =
                            criterion.AssessedBy == "teacher" ? AssessedBy.Teacher : AssessedBy.Ai,
                        Competence = Curricula.Current.Find(criterion.Competence)?.Code,
                    }
                );
            }
            if (entity.Criteria.Count > 0)
            {
                categories.Add(entity);
                categoryIndex++;
            }
        }

        if (categories.Count == 0)
        {
            throw new ModelException(T("No assessment criteria were found in the document."));
        }
        return categories;
    }

    private sealed record RubricDto(List<CategoryDto>? Categories);

    private sealed record CategoryDto(string? Name, List<CriterionDto>? Criteria);

    private sealed record CriterionDto(string? Text, string? AssessedBy, string? Competence);
}

internal static class JsonOptions
{
    public static readonly JsonSerializerOptions Web = new(JsonSerializerDefaults.Web);
}
