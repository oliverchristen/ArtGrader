using ArtGrader.Core.Localization;

namespace ArtGrader.Core.Domain;

public enum CurriculumKind
{
    /// <summary>The German-speaking cantons, and Graubünden in all three of its languages.</summary>
    Lehrplan21,

    /// <summary>Plan d'études romand: the French-speaking cantons and the French-speaking parts of Bern, Fribourg and Valais.</summary>
    Per,

    /// <summary>Piano di studio della scuola dell'obbligo ticinese: Ticino.</summary>
    PianoDiStudio,
}

/// <summary>
/// A competence of a curriculum, with a summary and a description in our own words and a link to the official text.
/// </summary>
public sealed record Competence(
    string Code,
    string Area,
    string Summary,
    string Description,
    Uri Url
)
{
    public string Label => $"{Code} {Area}: {Summary}";
}

/// <summary>
/// The art competences of one Swiss curriculum. A criterion stores the code of its competence; the AI chooses one of
/// these codes, so that it cannot make up a reference.
/// </summary>
/// <param name="Subject">The name of the art subject in the curriculum, for the AI.</param>
/// <param name="TextLanguage">The language of the titles, in English, for the AI.</param>
public sealed record Curriculum(
    CurriculumKind Kind,
    string Name,
    string Subject,
    string TextLanguage,
    IReadOnlyList<Competence> Competences
)
{
    public Competence? Find(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : Competences.FirstOrDefault(c =>
                c.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase)
            );

    /// <summary>The list for the AI, one competence per line.</summary>
    public string ForPrompt => string.Join("\n", Competences.Select(c => $"  {c.Label}"));
}

/// <summary>
/// The curricula ArtGrader knows, and the one the teacher works with. Like the language, the curriculum is a
/// process-wide setting: the web app sets <see cref="Chosen"/> at start and when the teacher changes it.
/// </summary>
public static class Curricula
{
    public static IReadOnlyList<Curriculum> All { get; } =
    [Lehrplan21.Curriculum, PlanEtudesRomand.Curriculum, PianoDiStudio.Curriculum];

    /// <summary>The curriculum the teacher chose; null follows the app language.</summary>
    public static CurriculumKind? Chosen { get; set; }

    public static Curriculum Current => Of(Chosen ?? DefaultFor(Language.Current));

    public static Curriculum Of(CurriculumKind kind) => All.First(c => c.Kind == kind);

    /// <summary>
    /// French-speaking schools work with the PER, Ticino with its Piano di studio. Graubünden uses Lehrplan 21 also in
    /// Romansh and Italian, so an Italian-speaking teacher there chooses Lehrplan 21 in the settings.
    /// </summary>
    public static CurriculumKind DefaultFor(AppLanguage language) =>
        language switch
        {
            AppLanguage.Fr => CurriculumKind.Per,
            AppLanguage.It => CurriculumKind.PianoDiStudio,
            _ => CurriculumKind.Lehrplan21,
        };

    /// <summary>The competence with this code in any curriculum: a criterion keeps its competence when the teacher changes the curriculum.</summary>
    public static Competence? Find(string? code) =>
        All.Select(c => c.Find(code)).FirstOrDefault(c => c is not null);
}
