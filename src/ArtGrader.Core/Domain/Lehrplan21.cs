namespace ArtGrader.Core.Domain;

/// <summary>A competence of Lehrplan 21 in Bildnerisches Gestalten, with a short description of its own.</summary>
public sealed record Lp21Competence(string Code, string Aspect, string Summary)
{
    public string Label => $"{Code} {Aspect}: {Summary}";
}

/// <summary>
/// The competences of Lehrplan 21 in Bildnerisches Gestalten (BG.1 to BG.3). The AI chooses one of these codes for
/// each criterion, so that it cannot make up a reference. Codes and aspects as on so.lehrplan.ch (Fachbereich
/// Gestalten, Bildnerisches Gestalten); the summaries are short descriptions of our own, not the official wording.
/// </summary>
public static class Lehrplan21
{
    public static IReadOnlyList<Lp21Competence> Competences { get; } =
    [
        new("BG.1.A.1", "Wahrnehmung und Reflexion", "Vorstellungsbilder entwickeln und darüber sprechen"),
        new("BG.1.A.2", "Wahrnehmung und Reflexion", "Bilder wahrnehmen, beobachten und reflektieren"),
        new("BG.1.A.3", "Wahrnehmung und Reflexion", "Ästhetische Urteile bilden und begründen"),
        new("BG.1.B.1", "Präsentation und Dokumentation", "Bildnerische Prozesse und Produkte dokumentieren und präsentieren"),
        new("BG.2.A.1", "Bildnerischer Prozess", "Eigene Bildideen entwickeln"),
        new("BG.2.A.2", "Bildnerischer Prozess", "Bildnerische Prozesse durchführen und die Bildsprache erweitern"),
        new("BG.2.B.1", "Bildnerische Grundelemente", "Wirkung bildnerischer Grundelemente untersuchen und für die Bildidee nutzen"),
        new("BG.2.C.1", "Bildnerische Verfahren und kunstorientierte Methoden", "Wirkung bildnerischer Verfahren untersuchen und für die Bildidee nutzen"),
        new("BG.2.C.2", "Bildnerische Verfahren und kunstorientierte Methoden", "Kunstorientierte Methoden anwenden"),
        new("BG.2.D.1", "Materialien und Werkzeuge", "Eigenschaften von Material und Werkzeug erproben und gezielt einsetzen"),
        new("BG.3.A.1", "Kultur und Geschichte", "Kunstwerke und Alltagsbilder verschiedener Kulturen und Zeiten lesen, einordnen und vergleichen"),
        new("BG.3.B.1", "Kunst- und Bildverständnis", "Wirkung und Funktion von Kunstwerken und Bildern erkennen"),
    ];

    public static Lp21Competence? Find(string? code) =>
        string.IsNullOrWhiteSpace(code)
            ? null
            : Competences.FirstOrDefault(c => c.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    /// <summary>The list for the AI, one competence per line.</summary>
    public static string ForPrompt => string.Join("\n", Competences.Select(c => $"  {c.Label}"));
}
