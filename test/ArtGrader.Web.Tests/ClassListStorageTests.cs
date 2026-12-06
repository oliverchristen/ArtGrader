using ArtGrader.Core.Domain;
using ArtGrader.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Tests;

public sealed class ClassListStorageTests : IAsyncLifetime
{
    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-test-{Guid.NewGuid():N}.db"
    );
    private ExamRepository repository = null!;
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
        exam = new Exam { Title = "Stadt von oben", SchoolClass = "2b" };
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
    public async Task The_class_list_is_kept_with_the_assignment_as_the_teacher_typed_it()
    {
        await repository.SetClassListAsync(exam.Id, "Lea Brunner\nNoah Keller\n");

        var saved = await repository.GetAsync(exam.Id);

        Assert.Equal("Lea Brunner\nNoah Keller\n", saved!.ClassList);
        Assert.Equal(["Lea Brunner", "Noah Keller"], ClassList.Parse(saved.ClassList));
    }

    [Fact]
    public async Task Without_a_class_list_an_assignment_has_an_empty_one() =>
        Assert.Equal("", (await repository.GetAsync(exam.Id))!.ClassList);
}
