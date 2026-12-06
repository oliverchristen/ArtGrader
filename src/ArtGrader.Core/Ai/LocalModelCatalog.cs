using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

public sealed record LocalModel(
    string Name,
    string Title,
    string Description,
    double DownloadGb,
    int MinMemoryGb,
    string MinutesWithThinking,
    string MinutesFast,
    string? FastVariant = null);

public static class LocalModelCatalog
{
    // A property, not a stored list, so the titles and descriptions follow the current language.
    // The order is the order of preference. Comparison of December 2026 with 14 works against Claude Opus; times
    // without thinking measured, with thinking estimated from the ratio of qwen3.8 (about 2.8 times longer).
    public static IReadOnlyList<LocalModel> Recommended =>
    [
        new(
            "gemma4:31b",
            T("Recommended"),
            T("Closest to Claude in our comparison: places the works most similarly. The slowest of the three."),
            20.4,
            32,
            "7–8",
            "3"),
        new(
            "gemma4:26b",
            T("Quick"),
            T("About four times faster than the recommended model, and places the works less similarly to Claude."),
            18.7,
            32,
            "1–2",
            T("under 1")),
        new(
            "qwen3.8:27b",
            T("Alternative"),
            T("The previous recommendation. Faster than the recommended model, but places the works least similarly to Claude."),
            17.7,
            32,
            "5–6",
            "2"),
    ];

    public static LocalModel? Find(string? name) => Recommended.FirstOrDefault(m => m.Name == name);

    // Models that left the catalog keep their fast variant, so that a teacher who chose one keeps its speed.
    private static readonly Dictionary<string, string> FormerFastVariants = new()
    {
        ["qwen3-vl:32b"] = "qwen3-vl:32b-instruct",
        ["qwen3-vl:30b"] = "qwen3-vl:30b-a3b-instruct",
    };

    public static string? FastVariantOf(string model) =>
        Find(model)?.FastVariant ?? FormerFastVariants.GetValueOrDefault(model);

    /// <summary>A model of the catalog or a fast variant; the settings list the other installed models apart.</summary>
    public static bool IsKnown(string name) =>
        Recommended.Any(m => m.Name == name || m.FastVariant == name) || FormerFastVariants.ContainsValue(name);

    /// <summary>The model for local-only tasks: the chosen one if installed, else a recommended one, else any.</summary>
    public static string? PickInstalled(IEnumerable<string> installed, string? chosen)
    {
        var names = installed.ToList();
        return names.FirstOrDefault(m => m == chosen)
            ?? Recommended.Select(r => r.Name).FirstOrDefault(names.Contains)
            ?? names.FirstOrDefault();
    }
}
