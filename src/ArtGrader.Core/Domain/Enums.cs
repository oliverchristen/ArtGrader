using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Domain;

public enum Level
{
    Nicht = 0,
    Teilweise = 1,
    Erfuellt = 2,
    Uebertroffen = 3,
}

public enum AssessedBy
{
    Ai = 0,
    Teacher = 1,
}

public enum Confidence
{
    Tief = 0,
    Mittel = 1,
    Hoch = 2,
}

public enum SubmissionStatus
{
    Neu = 0,
    InWarteschlange = 1,
    WirdBewertet = 2,
    Vorschlag = 3,
    Abgeschlossen = 4,
    Fehler = 5,
}

public static class LevelText
{
    public static IReadOnlyList<Level> AllDescending { get; } =
        [Level.Uebertroffen, Level.Erfuellt, Level.Teilweise, Level.Nicht];

    public static string Label(Level level) =>
        level switch
        {
            Level.Uebertroffen => T("Exceeded"),
            Level.Erfuellt => T("Met"),
            Level.Teilweise => T("Partly met"),
            Level.Nicht => T("Not met"),
            _ => level.ToString(),
        };

    /// <summary>The level, or the two levels it lies between.</summary>
    public static string Label(Level level, bool between) =>
        between && level != Level.Uebertroffen ? T("between {0} and {1}", Label(level), Label(level + 1)) : Label(level);

    /// <summary>
    /// The sign of a level, as in the grade list: ++, +, −, −−. With the colour it tells the levels apart without colour
    /// vision. Between two levels it is both signs, the higher one first, as in «++/+»: own signs such as «+½» or «±»
    /// confused the teachers.
    /// </summary>
    public static string Sign(Level level, bool between = false) =>
        between && level != Level.Uebertroffen
            ? $"{Sign(level + 1)}/{Sign(level)}"
            : level switch
            {
                Level.Uebertroffen => "++",
                Level.Erfuellt => "+",
                Level.Teilweise => "−",
                _ => "−−",
            };

    /// <summary>The short level, or the two short levels it lies between, such as «good–very good».</summary>
    public static string Short(Level level, bool between) =>
        between && level != Level.Uebertroffen ? $"{Short(level)}–{Short(level + 1)}" : Short(level);

    public static string Short(Level level) =>
        level switch
        {
            Level.Uebertroffen => T("very good"),
            Level.Erfuellt => T("good"),
            Level.Teilweise => T("sufficient"),
            Level.Nicht => T("insufficient"),
            _ => level.ToString(),
        };

    public static string Label(Confidence confidence) =>
        confidence switch
        {
            Confidence.Tief => T("unsure"),
            Confidence.Mittel => T("fairly sure"),
            Confidence.Hoch => T("sure"),
            _ => confidence.ToString(),
        };

    public static string Label(SubmissionStatus status) =>
        status switch
        {
            SubmissionStatus.Neu => T("New"),
            SubmissionStatus.InWarteschlange => T("Queued"),
            SubmissionStatus.WirdBewertet => T("Being assessed"),
            SubmissionStatus.Vorschlag => T("Suggested"),
            SubmissionStatus.Abgeschlossen => T("Completed"),
            SubmissionStatus.Fehler => T("Error"),
            _ => status.ToString(),
        };
}

public enum DocumentKind
{
    Aufgabe = 0,
    Beurteilung = 1,
    Unterricht = 2,
}
