using ArtGrader.Core.Domain;
using ArtGrader.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Tests;

public sealed class RubricStorageTests : IAsyncLifetime
{
    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-test-{Guid.NewGuid():N}.db"
    );
    private ExamRepository repository = null!;
    private IDbContextFactory<AppDbContext> factoryForTests = null!;
    private Exam exam = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    public async ValueTask InitializeAsync()
    {
        var factory = new Factory(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={databasePath};Pooling=False")
                .Options
        );
        await using var db = factory.CreateDbContext();
        await db.Database.MigrateAsync();
        exam = new Exam { Title = "Stadt von oben" };
        db.Exams.Add(exam);
        await db.SaveChangesAsync();
        repository = new ExamRepository(factory);
        factoryForTests = factory;
    }

    public ValueTask DisposeAsync()
    {
        File.Delete(databasePath);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task No_ai_mode_is_kept_and_sends_waiting_works_back_to_new()
    {
        var created = await repository.CreateAsync(
            "Ohne KI",
            "2b",
            new DateOnly(2026, 12, 5),
            withoutAi: true
        );
        var waiting = await repository.AddSubmissionAsync(exam.Id, "Lena", []);
        await repository.SetStatusAsync(waiting.Id, SubmissionStatus.Queued);

        await repository.SetWithoutAiAsync(exam.Id, true);

        Assert.True((await repository.GetAsync(created.Id))!.WithoutAi);
        var stored = (await repository.GetAsync(exam.Id))!;
        Assert.True(stored.WithoutAi);
        Assert.Equal(SubmissionStatus.New, stored.Submissions.Single().Status);
    }

    [Fact]
    public async Task The_self_assessment_is_stored_and_does_not_change_the_grade()
    {
        var work = await repository.AddSubmissionAsync(exam.Id, "Lena", []);

        await repository.SetSelfAssessmentAsync(work.Id, 4.75m);
        var stored = (await repository.GetAsync(exam.Id))!.Submissions.Single();
        stored.TeacherComment = "Gut";
        await repository.SaveReviewAsync(stored, complete: false);

        var reloaded = (await repository.GetAsync(exam.Id))!;
        Assert.Equal(4.75m, reloaded.Submissions.Single().SelfAssessment);
        Assert.Null(
            ArtGrader.Core.Grading.GradeCalculator.FinalGrade(
                reloaded,
                reloaded.Submissions.Single()
            )
        );

        await repository.SetSelfAssessmentAsync(work.Id, null);
        Assert.Null((await repository.GetAsync(exam.Id))!.Submissions.Single().SelfAssessment);
    }

    [Fact]
    public async Task The_lehrplan_21_competence_of_a_criterion_is_kept_and_can_be_changed()
    {
        var criterion = new RubricCriterion
        {
            Text = "Die Fluchtlinien treffen sich im Fluchtpunkt.",
            Competence = "BG.2.B.1",
        };
        var category = new RubricCategory
        {
            ExamId = exam.Id,
            Name = "Perspektive",
            Criteria = [criterion],
        };

        await repository.SaveRubricAsync(exam.Id, [category]);
        var first = (await repository.GetAsync(exam.Id))!
            .Categories.Single()
            .Criteria.Single()
            .Competence;
        criterion.Competence = "BG.2.C.1";
        await repository.SaveRubricAsync(exam.Id, [category]);
        var second = (await repository.GetAsync(exam.Id))!
            .Categories.Single()
            .Criteria.Single()
            .Competence;

        Assert.Equal("BG.2.B.1", first);
        Assert.Equal("BG.2.C.1", second);
    }

    [Fact]
    public async Task Replacing_the_criteria_resets_the_assessments_but_keeps_the_works()
    {
        var old = new RubricCriterion { Text = "Die Fluchtlinien treffen sich im Fluchtpunkt." };
        await repository.SaveRubricAsync(
            exam.Id,
            [
                new RubricCategory
                {
                    ExamId = exam.Id,
                    Name = "Perspektive",
                    Criteria = [old],
                },
            ]
        );
        var work = await repository.AddSubmissionAsync(
            exam.Id,
            "Werk 1",
            [new SubmissionImage { RelativePath = "werk-1.jpg" }]
        );
        await using (
            var db = await factoryForTests.CreateDbContextAsync(
                TestContext.Current.CancellationToken
            )
        )
        {
            var stored = await db.Submissions.SingleAsync(
                s => s.Id == work.Id,
                TestContext.Current.CancellationToken
            );
            stored.Status = SubmissionStatus.Completed;
            stored.GradedAt = DateTimeOffset.Now;
            stored.AiOverallComment = "Gute Tiefenwirkung.";
            stored.TeacherComment = "Schön!";
            stored.FinalGradeOverride = 5.5m;
            stored.ModelId = "qwen3-vl:30b";
            db.Assessments.Add(
                new CriterionAssessment
                {
                    SubmissionId = work.Id,
                    CriterionId = old.Id,
                    AiLevel = Level.Met,
                    TeacherLevel = Level.Exceeded,
                }
            );
            await db.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var replacement = new RubricCategory
        {
            ExamId = exam.Id,
            Name = "Farbe",
            Criteria = [new RubricCriterion { Text = "Die Farben sind abgestimmt." }],
        };
        await repository.ReplaceRubricAsync(exam.Id, [replacement]);

        var reset = (await repository.GetAsync(exam.Id))!.Submissions.Single();
        Assert.Equal(SubmissionStatus.New, reset.Status);
        Assert.Null(reset.GradedAt);
        Assert.Empty(reset.Assessments);
        Assert.Equal("", reset.AiOverallComment);
        Assert.Equal("", reset.TeacherComment);
        Assert.Null(reset.FinalGradeOverride);
        Assert.Null(reset.ModelId);
        Assert.Equal("Werk 1", reset.StudentName);
        Assert.Single(reset.Images);
    }
}
