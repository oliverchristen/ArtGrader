using ArtGrader.Core.Ai;

namespace ArtGrader.Core.Domain;

public sealed class Exam
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string SchoolClass { get; set; } = "";
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string ExerciseText { get; set; } = "";
    public StoredFile? ExerciseFile { get; set; }
    public StoredFile? RubricFile { get; set; }
    public GradingSettings Settings { get; set; } = new();
    public bool LocalOnly { get; set; }

    /// <summary>
    /// Assess without AI: the AI never assesses the works of this assignment; the teacher sets every level. The AI may still
    /// read data: criteria from a sheet, names from a class list, or propose criteria.
    /// </summary>
    public bool WithoutAi { get; set; }

    /// <summary>
    /// The AI assesses the works but writes no feedback for the student; the teacher writes it. Without AI there is no AI
    /// feedback either, see <see cref="AiWritesFeedback"/>.
    /// </summary>
    public bool WithoutAiFeedback { get; set; }

    /// <summary>The AI writes feedback for the student: only when it assesses the works and the teacher allows it.</summary>
    public bool AiWritesFeedback => !WithoutAi && !WithoutAiFeedback;

    public string RubricText { get; set; } = "";
    public StoredFile? LessonFile { get; set; }
    public string LessonText { get; set; } = "";

    /// <summary>Optional: the pupils, one per line, as the teacher typed or pasted them. See <see cref="Domain.ClassList"/>.</summary>
    public string ClassList { get; set; } = "";
    public List<DocumentPage> Pages { get; set; } = [];
    public List<RubricCategory> Categories { get; set; } = [];
    public List<Submission> Submissions { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public IEnumerable<DocumentPage> PagesOf(DocumentKind kind) =>
        Pages.Where(p => p.Kind == kind).OrderBy(p => p.Order);

    public IEnumerable<RubricCriterion> OrderedCriteria() =>
        Categories.OrderBy(c => c.Order).SelectMany(c => c.Criteria.OrderBy(k => k.Order));
}

public sealed class StoredFile
{
    public string OriginalName { get; set; } = "";
    public string RelativePath { get; set; } = "";
    public string ContentType { get; set; } = "";
}

public sealed class RubricCategory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ExamId { get; set; }
    public string Name { get; set; } = "";
    public int Order { get; set; }
    public List<RubricCriterion> Criteria { get; set; } = [];
}

public sealed class RubricCriterion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CategoryId { get; set; }
    public string Text { get; set; } = "";
    public decimal Weight { get; set; } = 1m;
    public AssessedBy AssessedBy { get; set; } = AssessedBy.Ai;
    public int Order { get; set; }

    /// <summary>The curriculum competence the criterion belongs to, as its code, for example «BG.2.B.1». See <see cref="Curricula"/>.</summary>
    public string? Competence { get; set; }
}

public sealed class Submission
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ExamId { get; set; }
    public string StudentName { get; set; } = "";
    public bool HasPlaceholderName { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.New;
    public string? ErrorMessage { get; set; }
    public List<SubmissionImage> Images { get; set; } = [];
    public List<CriterionAssessment> Assessments { get; set; } = [];
    public string AiDescription { get; set; } = "";
    public string AiOverallComment { get; set; } = "";
    public string AiStrengths { get; set; } = "";
    public string AiNextSteps { get; set; } = "";
    public string TeacherComment { get; set; } = "";
    public decimal? FinalGradeOverride { get; set; }

    /// <summary>The grade the student gives themselves («Selbsteinschätzung»). Only shown, never part of a grade.</summary>
    public decimal? SelfAssessment { get; set; }
    public string? ModelId { get; set; }

    /// <summary>Whether <see cref="ModelId"/> ran at Anthropic (Claude) or on this computer (Ollama).</summary>
    public AiProvider? ModelProvider { get; set; }
    public DateTimeOffset? GradedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    public CriterionAssessment AssessmentFor(Guid criterionId)
    {
        var assessment = Assessments.FirstOrDefault(a => a.CriterionId == criterionId);
        if (assessment is not null)
        {
            return assessment;
        }
        assessment = new CriterionAssessment { SubmissionId = Id, CriterionId = criterionId };
        Assessments.Add(assessment);
        return assessment;
    }
}

public sealed class SubmissionImage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SubmissionId { get; set; }
    public string OriginalName { get; set; } = "";
    public string RelativePath { get; set; } = "";
    public int Order { get; set; }
    public List<CoverArea> Covers { get; set; } = [];
    public CoverArea? Crop { get; set; }
}

public sealed class DocumentPage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ExamId { get; set; }
    public DocumentKind Kind { get; set; }
    public int Order { get; set; }
    public string RelativePath { get; set; } = "";
    public List<CoverArea> Covers { get; set; } = [];
    public CoverArea? Crop { get; set; }
}

public sealed class CoverArea
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}

public sealed class CriterionAssessment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SubmissionId { get; set; }
    public Guid CriterionId { get; set; }
    public Level? AiLevel { get; set; }

    /// <summary>
    /// The AI could not place the work on one level: it lies between <see cref="AiLevel"/> and the next higher level.
    /// </summary>
    public bool AiBetween { get; set; }

    public string AiJustification { get; set; } = "";
    public Confidence? AiConfidence { get; set; }
    public Level? TeacherLevel { get; set; }

    /// <summary>
    /// The teacher could not decide between two levels: the work lies between <see cref="TeacherLevel"/> and the next
    /// higher level and gets the points in the middle of both.
    /// </summary>
    public bool TeacherBetween { get; set; }

    public Level? EffectiveLevel => TeacherLevel ?? AiLevel;

    /// <summary>The effective level lies between <see cref="EffectiveLevel"/> and the next higher level.</summary>
    public bool EffectiveBetween =>
        TeacherLevel is not null
            ? TeacherBetween && TeacherLevel != Level.Exceeded
            : AiLevel is not null && AiBetween && AiLevel != Level.Exceeded;

    /// <summary>The AI's suggestion lies between <see cref="AiLevel"/> and the next higher level.</summary>
    public bool AiSuggestsBetween => AiLevel is not null && AiBetween && AiLevel != Level.Exceeded;

    /// <summary>The AI suggested exactly this level: the whole level, or the one between it and the next higher level.</summary>
    public bool AiSuggests(Level level, bool between) =>
        AiLevel == level && AiSuggestsBetween == between;

    /// <summary>The teacher sets a level: a whole level, or one between it and the next higher level.</summary>
    public void SetTeacherLevel(Level? level, bool between = false)
    {
        between = between && level is not null && level != Level.Exceeded;
        // Choosing the AI's own level takes the teacher's level back.
        TeacherLevel = level is not null && AiSuggests(level.Value, between) ? null : level;
        TeacherBetween = TeacherLevel is not null && between;
    }
}
