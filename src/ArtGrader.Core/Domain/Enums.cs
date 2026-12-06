using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Domain;

public enum Level
{
    NotMet = 0,
    PartlyMet = 1,
    Met = 2,
    Exceeded = 3,
}

public enum AssessedBy
{
    Ai = 0,
    Teacher = 1,
}

public enum Confidence
{
    Low = 0,
    Medium = 1,
    High = 2,
}

public enum SubmissionStatus
{
    New = 0,
    Queued = 1,
    Grading = 2,
    Suggested = 3,
    Completed = 4,
    Failed = 5,
}

public static class LevelText
{
    public static IReadOnlyList<Level> AllDescending { get; } =
    [Level.Exceeded, Level.Met, Level.PartlyMet, Level.NotMet];

    public static string Label(Level level) =>
        level switch
        {
            Level.Exceeded => T("Exceeded"),
            Level.Met => T("Met"),
            Level.PartlyMet => T("Partly met"),
            Level.NotMet => T("Not met"),
            _ => level.ToString(),
        };

    /// <summary>The level, or the two levels it lies between.</summary>
    public static string Label(Level level, bool between) =>
        between && level != Level.Exceeded
            ? T("between {0} and {1}", Label(level), Label(level + 1))
            : Label(level);

    /// <summary>
    /// The sign of a level, as in the grade list: ++, +, −, −−. With the colour it tells the levels apart without colour
    /// vision. Between two levels it is both signs, the higher one first, as in «++/+»: own signs such as «+½» or «±»
    /// confused the teachers.
    /// </summary>
    public static string Sign(Level level, bool between = false) =>
        between && level != Level.Exceeded
            ? $"{Sign(level + 1)}/{Sign(level)}"
            : level switch
            {
                Level.Exceeded => "++",
                Level.Met => "+",
                Level.PartlyMet => "−",
                _ => "−−",
            };

    /// <summary>The short level, or the two short levels it lies between, such as «good–very good».</summary>
    public static string Short(Level level, bool between) =>
        between && level != Level.Exceeded ? $"{Short(level)}–{Short(level + 1)}" : Short(level);

    public static string Short(Level level) =>
        level switch
        {
            Level.Exceeded => T("very good"),
            Level.Met => T("good"),
            Level.PartlyMet => T("sufficient"),
            Level.NotMet => T("insufficient"),
            _ => level.ToString(),
        };

    public static string Label(Confidence confidence) =>
        confidence switch
        {
            Confidence.Low => T("unsure"),
            Confidence.Medium => T("fairly sure"),
            Confidence.High => T("sure"),
            _ => confidence.ToString(),
        };

    public static string Label(SubmissionStatus status) =>
        status switch
        {
            SubmissionStatus.New => T("New"),
            SubmissionStatus.Queued => T("Queued"),
            SubmissionStatus.Grading => T("Being assessed"),
            SubmissionStatus.Suggested => T("Suggested"),
            SubmissionStatus.Completed => T("Completed"),
            SubmissionStatus.Failed => T("Error"),
            _ => status.ToString(),
        };
}

public enum DocumentKind
{
    Task = 0,
    Rubric = 1,
    Lesson = 2,
}
