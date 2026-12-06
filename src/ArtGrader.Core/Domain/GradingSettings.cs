namespace ArtGrader.Core.Domain;

public sealed class GradingSettings
{
    public int PointsExceeded { get; set; } = 6;
    public int PointsMet { get; set; } = 5;
    public int PointsPartlyMet { get; set; } = 4;
    public int PointsNotMet { get; set; } = 3;
    public decimal RoundingStep { get; set; } = 0.25m;
    public decimal MinGrade { get; set; } = 1m;
    public decimal MaxGrade { get; set; } = 6m;

    public int PointsFor(Level level) =>
        level switch
        {
            Level.Exceeded => PointsExceeded,
            Level.Met => PointsMet,
            Level.PartlyMet => PointsPartlyMet,
            _ => PointsNotMet,
        };

    /// <summary>The points of a level, or between it and the next higher level: the middle of both.</summary>
    public decimal PointsFor(Level level, bool between) =>
        between && level != Level.Exceeded
            ? (PointsFor(level) + PointsFor(level + 1)) / 2m
            : PointsFor(level);

    /// <summary>
    /// Each level is worth more than the next lower one and no level is negative. Otherwise «erfüllt» could be worth as
    /// much as «übertroffen», and a better level could lead to a worse grade.
    /// </summary>
    public bool HasDescendingPoints =>
        PointsExceeded > PointsMet
        && PointsMet > PointsPartlyMet
        && PointsPartlyMet > PointsNotMet
        && PointsNotMet >= 0;

    public int MaxLevelPoints =>
        new[] { PointsExceeded, PointsMet, PointsPartlyMet, PointsNotMet }.Max();
}
