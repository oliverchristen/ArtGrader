using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;
using ArtGrader.Core.Storage;
using ArtGrader.Web.Data;
using ArtGrader.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Tests;

public sealed class ExamDuplicationTests : IAsyncLifetime
{
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-copy-{Guid.NewGuid():N}"
    );
    private ExamRepository repository = null!;
    private FileStore files = null!;
    private Exam source = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    public async ValueTask InitializeAsync()
    {
        Directory.CreateDirectory(root);
        var factory = new Factory(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={Path.Combine(root, "test.db")};Pooling=False")
                .Options
        );
        await using var db = factory.CreateDbContext();
        await db.Database.MigrateAsync();
        repository = new ExamRepository(factory);
        files = new FileStore(new AppPaths(root));
        var id = await DemoAssignment.CreateAsync(
            AppLanguage.De,
            repository,
            files,
            new DateOnly(2027, 3, 1),
            TestContext.Current.CancellationToken
        );
        await repository.SetWithoutAiFeedbackAsync(id, true);
        await repository.SetClassListAsync(id, "Lena\nNoah");
        source = (await repository.GetAsync(id))!;
    }

    public ValueTask DisposeAsync()
    {
        Directory.Delete(root, recursive: true);
        return ValueTask.CompletedTask;
    }

    private async Task<Exam> DuplicateAsync(bool withWorks) =>
        (
            await repository.GetAsync(
                (
                    await new ExamDuplicator(repository, files).DuplicateAsync(source.Id, withWorks)
                )!.Value
            )
        )!;

    [Fact]
    public async Task A_copy_without_works_keeps_the_criteria_and_settings_but_has_no_works()
    {
        var copy = await DuplicateAsync(withWorks: false);

        Assert.NotEqual(source.Id, copy.Id);
        Assert.StartsWith(source.Title, copy.Title);
        Assert.NotEqual(source.Title, copy.Title);
        Assert.Equal(source.SchoolClass, copy.SchoolClass);
        Assert.Equal(source.ExerciseText, copy.ExerciseText);
        Assert.Equal(source.ClassList, copy.ClassList);
        Assert.True(copy.WithoutAiFeedback);
        Assert.Equal(
            source.OrderedCriteria().Select(c => (c.Text, c.Weight, c.AssessedBy, c.Competence)),
            copy.OrderedCriteria().Select(c => (c.Text, c.Weight, c.AssessedBy, c.Competence))
        );
        Assert.DoesNotContain(copy.OrderedCriteria(), c =>
            source.OrderedCriteria().Any(s => s.Id == c.Id)
        );
        Assert.Empty(copy.Submissions);
    }

    [Fact]
    public async Task A_copy_with_works_copies_photos_and_names_and_assesses_them_anew()
    {
        var copy = await DuplicateAsync(withWorks: true);

        Assert.Equal(
            source.Submissions.Select(s => s.StudentName).Order(),
            copy.Submissions.Select(s => s.StudentName).Order()
        );
        Assert.All(copy.Submissions, s =>
        {
            Assert.Equal(SubmissionStatus.New, s.Status);
            Assert.Empty(s.Assessments);
            Assert.Equal("", s.AiOverallComment);
            Assert.Null(s.ModelId);
            Assert.Null(s.FinalGradeOverride);
        });
        var photos = copy.Submissions.SelectMany(s => s.Images).ToList();
        Assert.Equal(source.Submissions.Sum(s => s.Images.Count), photos.Count);
        Assert.All(photos, image =>
        {
            Assert.StartsWith(copy.Id.ToString("N"), image.RelativePath);
            Assert.NotNull(files.TryResolveExisting(image.RelativePath));
        });
    }

    [Fact]
    public async Task Deleting_the_source_keeps_the_photos_of_the_copy()
    {
        var copy = await DuplicateAsync(withWorks: true);

        await repository.DeleteExamAsync(source.Id);
        files.DeleteExamFolder(source.Id);

        Assert.All(copy.Submissions.SelectMany(s => s.Images), image =>
            Assert.NotNull(files.TryResolveExisting(image.RelativePath))
        );
    }
}
