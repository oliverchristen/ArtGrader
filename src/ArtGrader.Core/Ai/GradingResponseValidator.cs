using System.Text.Json;
using ArtGrader.Core.Domain;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

public static class GradingResponseValidator
{
    public static GradingSuggestion Parse(string json, IReadOnlyDictionary<string, Guid> keys)
    {
        GradingDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<GradingDto>(json, JsonOptions.Web);
        }
        catch (JsonException ex)
        {
            throw new ModelException(
                T("The AI's answer could not be read. Please assess again."),
                ex
            );
        }
        if (dto?.Criteria is null)
        {
            throw new ModelException(
                T("The AI's answer contains no criteria. Please assess again.")
            );
        }

        var suggestions = new List<CriterionSuggestion>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in dto.Criteria)
        {
            var key = (item.CriterionId ?? "").Trim().ToUpperInvariant();
            if (!keys.TryGetValue(key, out var criterionId))
            {
                throw new ModelException(
                    T(
                        "The AI assessed an unknown criterion ‘{0}’. Please assess again.",
                        item.CriterionId
                    )
                );
            }
            if (!seen.Add(key))
            {
                throw new ModelException(
                    T("The AI assessed criterion {0} twice. Please assess again.", key)
                );
            }
            suggestions.Add(ToSuggestion(item, criterionId));
        }

        var missing = keys.Keys.Where(k => !seen.Contains(k)).ToList();
        if (missing.Count > 0)
        {
            throw new ModelException(
                T(
                    "The AI did not assess all criteria (missing: {0}). Please assess again.",
                    string.Join(", ", missing)
                )
            );
        }

        return new GradingSuggestion(
            (dto.Description ?? "").Trim(),
            suggestions,
            (dto.OverallComment ?? "").Trim(),
            Clean(dto.Strengths),
            Clean(dto.NextSteps),
            "",
            new ModelUsage(0, 0, 0, 0)
        );
    }

    /// <summary>The answer for one criterion, asked for with its key, for example «K3».</summary>
    public static CriterionSuggestion ParseCriterion(string json, string key, Guid criterionId)
    {
        CriterionDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<CriterionDto>(json, JsonOptions.Web);
        }
        catch (JsonException ex)
        {
            throw new ModelException(
                T("The AI's answer could not be read. Please assess again."),
                ex
            );
        }
        if (
            dto is null
            || !string.Equals(
                (dto.CriterionId ?? "").Trim(),
                key,
                StringComparison.OrdinalIgnoreCase
            )
        )
        {
            throw new ModelException(
                T(
                    "The AI assessed an unknown criterion ‘{0}’. Please assess again.",
                    dto?.CriterionId
                )
            );
        }
        return ToSuggestion(dto, criterionId);
    }

    private static CriterionSuggestion ToSuggestion(CriterionDto item, Guid criterionId)
    {
        var level = ParseLevel(item.Level);
        return new CriterionSuggestion(
            criterionId,
            level,
            (item.Justification ?? "").Trim(),
            ParseConfidence(item.Confidence),
            item.Between == true && level != Level.Exceeded
        );
    }

    private static Level ParseLevel(string? level) =>
        level?.Trim().ToLowerInvariant() switch
        {
            "exceeded" => Level.Exceeded,
            "met" => Level.Met,
            "partly" => Level.PartlyMet,
            "not" => Level.NotMet,
            _ => throw new ModelException(
                T("The AI returned an invalid level ‘{0}’. Please assess again.", level)
            ),
        };

    private static Confidence ParseConfidence(string? confidence) =>
        confidence?.Trim().ToLowerInvariant() switch
        {
            "high" => Confidence.High,
            "low" => Confidence.Low,
            _ => Confidence.Medium,
        };

    private static List<string> Clean(List<string>? items) =>
        [.. (items ?? []).Select(s => s.Trim()).Where(s => s.Length > 0)];

    private sealed record GradingDto(
        string? Description,
        List<CriterionDto>? Criteria,
        string? OverallComment,
        List<string>? Strengths,
        List<string>? NextSteps
    );

    private sealed record CriterionDto(
        string? CriterionId,
        string? Level,
        string? Justification,
        string? Confidence,
        bool? Between
    );
}
