namespace ArtGrader.Core.Domain;

/// <summary>
/// The learning objectives of the Plan d'études romand (PER, © CIIP) in Arts visuels, cycle 3 (9e to 11e année): one
/// objective per axis. Codes and axes as on portail.ciip.ch; the summaries and descriptions are our own words, and
/// each objective links to its official page. The page numbers are ids of the portal, not derived from the codes.
/// </summary>
public static class PlanEtudesRomand
{
    private static readonly IReadOnlyList<Competence> Items =
    [
        new(
            "A 31 AV",
            "Expression et représentation",
            "Exprimer et représenter une idée dans un langage plastique",
            "Il s'agit de traduire une idée, un imaginaire, une émotion ou une observation en image, librement ou à partir d'une consigne. Dans l'œuvre, cela se voit dans une composition personnelle où matières, couleurs, lignes et surfaces servent l'idée.",
            Page(101)
        ),
        new(
            "A 32 AV",
            "Perception",
            "Observer et analyser ce que l'on perçoit",
            "Il s'agit d'exercer le regard: volumes, motifs, rythmes, couleurs et espace, dans l'environnement comme dans les images. Dans l'œuvre, cela se voit dans des détails, des proportions et des effets de lumière observés plutôt que schématiques.",
            Page(104)
        ),
        new(
            "A 33 AV",
            "Acquisition de techniques",
            "Maîtriser des techniques plastiques",
            "Il s'agit de choisir et d'utiliser correctement outils, supports et matières, avec un geste souple et précis. Dans l'œuvre, cela se voit dans un trait sûr, une couleur bien posée et une technique maîtrisée qui sert l'intention.",
            Page(107)
        ),
        new(
            "A 34 AV",
            "Culture",
            "Comparer et analyser des œuvres d'art",
            "Il s'agit de connaître des œuvres et des courants artistiques de différentes époques et origines, et d'en analyser sujet, forme et message. Dans l'œuvre, cela se voit quand le travail reprend de façon reconnaissable un modèle, un style ou une époque.",
            Page(110)
        ),
    ];

    // After the list: static members are initialised in the order of the text.
    public static Curriculum Curriculum { get; } =
        new(CurriculumKind.Per, "Plan d'études romand (PER)", "Arts visuels", "French", Items);

    private static Uri Page(int id) => new($"https://portail.ciip.ch/per/learning-objectives/{id}");
}
