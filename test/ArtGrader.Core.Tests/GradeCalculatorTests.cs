using ArtGrader.Core.Domain;
using ArtGrader.Core.Grading;

namespace ArtGrader.Core.Tests;

public class GradeCalculatorTests
{
    // The formula tests use the classic 3/2/1/0 points with halves, independent of the app defaults.
    private static readonly GradingSettings Defaults = ZeroToThree(0.5m);

    private static GradingSettings ZeroToThree(decimal roundingStep) =>
        new()
        {
            PointsExceeded = 3,
            PointsMet = 2,
            PointsPartlyMet = 1,
            PointsNotMet = 0,
            RoundingStep = roundingStep,
        };

    private static GradeInput[] Levels(params Level?[] levels) =>
        levels.Select(l => new GradeInput(Guid.NewGuid(), 1m, l)).ToArray();

    [Fact]
    public void All_criteria_exceeded_gives_six()
    {
        var result = GradeCalculator.Calculate(
            Levels(Level.Exceeded, Level.Exceeded, Level.Exceeded),
            Defaults
        );
        Assert.Equal(6m, result.Grade);
    }

    [Fact]
    public void New_exams_use_six_to_three_points_and_quarter_grades()
    {
        var defaults = new GradingSettings();
        Assert.Equal(
            (6, 5, 4, 3),
            (
                defaults.PointsExceeded,
                defaults.PointsMet,
                defaults.PointsPartlyMet,
                defaults.PointsNotMet
            )
        );
        Assert.Equal(0.25m, defaults.RoundingStep);

        Assert.Equal(
            3.5m,
            GradeCalculator.Calculate(Levels(Level.NotMet, Level.NotMet), defaults).Grade
        );
        Assert.Equal(
            4.75m,
            GradeCalculator
                .Calculate(Levels(Level.Met, Level.PartlyMet, Level.Met, Level.PartlyMet), defaults)
                .Grade
        );
    }

    [Theory]
    [InlineData(6, 5, 4, 3, true)]
    [InlineData(3, 2, 1, 0, true)]
    [InlineData(1, 5, 4, 3, false)]
    [InlineData(6, 5, 5, 3, false)]
    [InlineData(6, 5, 4, 4, false)]
    [InlineData(3, 2, 1, -1, false)]
    public void Points_must_decrease_from_exceeded_to_not_met(
        int exceeded,
        int met,
        int partly,
        int notMet,
        bool valid
    )
    {
        var settings = new GradingSettings
        {
            PointsExceeded = exceeded,
            PointsMet = met,
            PointsPartlyMet = partly,
            PointsNotMet = notMet,
        };
        Assert.Equal(valid, settings.HasDescendingPoints);
    }

    [Fact]
    public void All_criteria_not_met_gives_one()
    {
        var result = GradeCalculator.Calculate(Levels(Level.NotMet, Level.NotMet), Defaults);
        Assert.Equal(1m, result.Grade);
    }

    [Fact]
    public void Twenty_two_of_thirty_points_gives_four_and_a_half()
    {
        var levels = Enumerable
            .Repeat<Level?>(Level.Met, 8)
            .Concat([Level.Exceeded, Level.Exceeded])
            .ToArray();
        var result = GradeCalculator.Calculate(Levels(levels), Defaults);

        Assert.Equal(22m, result.Points);
        Assert.Equal(30m, result.MaxPoints);
        Assert.Equal(4.5m, result.Grade);
    }

    [Fact]
    public void All_criteria_met_gives_four_and_a_half_when_rounded_to_halves()
    {
        var result = GradeCalculator.Calculate(Levels(Level.Met, Level.Met, Level.Met), Defaults);
        Assert.Equal(4.5m, result.Grade);
    }

    [Fact]
    public void Weights_change_the_share_of_a_criterion()
    {
        var inputs = new[]
        {
            new GradeInput(Guid.NewGuid(), 3m, Level.Exceeded),
            new GradeInput(Guid.NewGuid(), 1m, Level.NotMet),
        };

        var result = GradeCalculator.Calculate(inputs, Defaults);

        Assert.Equal(9m, result.Points);
        Assert.Equal(12m, result.MaxPoints);
        Assert.Equal(5m, result.Grade);
    }

    [Theory]
    [InlineData("0.5", "4.5")]
    [InlineData("0.25", "4.25")]
    [InlineData("0.1", "4.3")]
    public void Rounding_step_is_applied(string step, string expectedGrade)
    {
        var settings = ZeroToThree(
            decimal.Parse(step, System.Globalization.CultureInfo.InvariantCulture)
        );
        var expected = decimal.Parse(
            expectedGrade,
            System.Globalization.CultureInfo.InvariantCulture
        );
        var result = GradeCalculator.Calculate(
            Levels(Level.Met, Level.Met, Level.Met, Level.Met, Level.Met, Level.Met),
            settings
        );
        Assert.Equal(12m, result.Points);
        Assert.Equal(expected, result.Grade);
    }

    [Fact]
    public void Missing_level_gives_no_grade_yet()
    {
        var result = GradeCalculator.Calculate(Levels(Level.Met, null, Level.Exceeded), Defaults);

        Assert.Null(result.Grade);
        Assert.Equal(1, result.MissingCount);
        Assert.False(result.IsComplete);
    }

    [Fact]
    public void Provisional_grade_uses_only_assessed_criteria()
    {
        var result = GradeCalculator.Calculate(Levels(Level.Exceeded, null, Level.Met), Defaults);

        Assert.Null(result.Grade);
        Assert.Equal(5m, result.Provisional);
    }

    [Fact]
    public void Nothing_assessed_gives_no_provisional_grade()
    {
        Assert.Null(GradeCalculator.Calculate(Levels(null, null), Defaults).Provisional);
    }

    [Fact]
    public void Teacher_level_overrides_ai_level()
    {
        var exam = new Exam();
        var category = new RubricCategory();
        var criterion = new RubricCriterion();
        category.Criteria.Add(criterion);
        exam.Categories.Add(category);
        var submission = new Submission();
        var assessment = submission.AssessmentFor(criterion.Id);
        assessment.AiLevel = Level.NotMet;
        assessment.TeacherLevel = Level.Exceeded;

        Assert.Equal(6m, GradeCalculator.Calculate(exam, submission).Grade);
    }

    [Fact]
    public void A_level_between_two_levels_gets_the_points_in_the_middle()
    {
        var settings = new GradingSettings();
        Assert.Equal(5.5m, settings.PointsFor(Level.Met, between: true));
        Assert.Equal(3.5m, settings.PointsFor(Level.NotMet, between: true));
        Assert.Equal(6m, settings.PointsFor(Level.Exceeded, between: true));

        // 3/2/1/0 points: between «met» and «exceeded» is 2.5 of 3 points, so 1 + 2.5 / 3 * 5 = 5.17 → 5.
        var result = GradeCalculator.Calculate(
            [new GradeInput(Guid.NewGuid(), 1m, Level.Met, Between: true)],
            Defaults
        );
        Assert.Equal(2.5m, result.Points);
        Assert.Equal(5m, result.Grade);
    }

    [Fact]
    public void The_teacher_sets_a_level_between_two_levels()
    {
        var exam = new Exam();
        var category = new RubricCategory();
        var criterion = new RubricCriterion();
        category.Criteria.Add(criterion);
        exam.Categories.Add(category);
        exam.Settings = ZeroToThree(0.5m);
        var submission = new Submission();
        var assessment = submission.AssessmentFor(criterion.Id);
        assessment.AiLevel = Level.PartlyMet;

        assessment.SetTeacherLevel(Level.PartlyMet, between: true);
        Assert.Equal(Level.PartlyMet, assessment.TeacherLevel);
        Assert.True(assessment.EffectiveBetween);
        Assert.Equal(1.5m, GradeCalculator.Calculate(exam, submission).Points);

        // Back to the AI's whole level: the teacher's level is taken back.
        assessment.SetTeacherLevel(Level.PartlyMet);
        Assert.Null(assessment.TeacherLevel);
        Assert.False(assessment.TeacherBetween);

        // Nothing lies above «exceeded».
        assessment.SetTeacherLevel(Level.Exceeded, between: true);
        Assert.Equal(Level.Exceeded, assessment.TeacherLevel);
        Assert.False(assessment.TeacherBetween);
    }

    [Fact]
    public void The_ai_suggests_a_level_between_two_levels_until_the_teacher_chooses_another()
    {
        var exam = new Exam();
        var category = new RubricCategory();
        var criterion = new RubricCriterion();
        category.Criteria.Add(criterion);
        exam.Categories.Add(category);
        exam.Settings = ZeroToThree(0.5m);
        var submission = new Submission();
        var assessment = submission.AssessmentFor(criterion.Id);
        assessment.AiLevel = Level.PartlyMet;
        assessment.AiBetween = true;

        Assert.True(assessment.EffectiveBetween);
        Assert.Equal(1.5m, GradeCalculator.Calculate(exam, submission).Points);

        // The AI's whole level is not its suggestion: the teacher's level stays.
        assessment.SetTeacherLevel(Level.PartlyMet);
        Assert.Equal(Level.PartlyMet, assessment.TeacherLevel);
        Assert.False(assessment.EffectiveBetween);
        Assert.Equal(1m, GradeCalculator.Calculate(exam, submission).Points);

        // Back to the AI's level between two levels: the teacher's level is taken back.
        assessment.SetTeacherLevel(Level.PartlyMet, between: true);
        Assert.Null(assessment.TeacherLevel);
        Assert.True(assessment.EffectiveBetween);
    }

    [Fact]
    public void Nothing_lies_above_exceeded_also_for_the_ai()
    {
        var assessment = new CriterionAssessment { AiLevel = Level.Exceeded, AiBetween = true };

        Assert.False(assessment.EffectiveBetween);
        Assert.True(assessment.AiSuggests(Level.Exceeded, between: false));
    }

    [Fact]
    public void A_completed_work_stays_completed_only_while_it_has_a_grade()
    {
        var exam = new Exam();
        var category = new RubricCategory();
        var criterion = new RubricCriterion();
        category.Criteria.Add(criterion);
        exam.Categories.Add(category);
        exam.Settings = Defaults;
        var submission = new Submission { Status = SubmissionStatus.Completed };
        var assessment = submission.AssessmentFor(criterion.Id);
        assessment.SetTeacherLevel(Level.Met);
        Assert.True(GradeCalculator.StaysComplete(exam, submission));

        // Without an AI level, the reset leaves the criterion open.
        assessment.SetTeacherLevel(null);
        Assert.Null(assessment.EffectiveLevel);
        Assert.False(GradeCalculator.StaysComplete(exam, submission));

        // A grade the teacher set by hand still makes the work complete.
        submission.FinalGradeOverride = 5m;
        Assert.True(GradeCalculator.StaysComplete(exam, submission));

        submission.Status = SubmissionStatus.Suggested;
        Assert.False(GradeCalculator.StaysComplete(exam, submission));
    }
}
