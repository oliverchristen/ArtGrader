using ArtGrader.Core.Domain;
using ArtGrader.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Tests;

public sealed class RubricStorageTests : IAsyncLifetime
{
    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"artgrader-test-{Guid.NewGuid():N}.db");
    private ExamRepository repository = null!;
    private Exam exam = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    public async ValueTask InitializeAsync()
    {
        var factory = new Factory(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={databasePath};Pooling=False").Options);
        await using var db = factory.CreateDbContext();
        await db.Database.MigrateAsync();
        exam = new Exam { Title = "Stadt von oben" };
        db.Exams.Add(exam);
        await db.SaveChangesAsync();
        repository = new ExamRepository(factory);
    }

    public ValueTask DisposeAsync()
    {
        File.Delete(databasePath);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task The_lehrplan_21_competence_of_a_criterion_is_kept_and_can_be_changed()
    {
        var criterion = new RubricCriterion { Text = "Die Fluchtlinien treffen sich im Fluchtpunkt.", Competence = "BG.2.B.1" };
        var category = new RubricCategory { ExamId = exam.Id, Name = "Perspektive", Criteria = [criterion] };

        await repository.SaveRubricAsync(exam.Id, [category]);
        var first = (await repository.GetAsync(exam.Id))!.Categories.Single().Criteria.Single().Competence;
        criterion.Competence = "BG.2.C.1";
        await repository.SaveRubricAsync(exam.Id, [category]);
        var second = (await repository.GetAsync(exam.Id))!.Categories.Single().Criteria.Single().Competence;

        Assert.Equal("BG.2.B.1", first);
        Assert.Equal("BG.2.C.1", second);
    }
}
