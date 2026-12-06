using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;
using ArtGrader.Core.Storage;
using ArtGrader.Web.Data;
using ArtGrader.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ArtGrader.Web.Tests;

public sealed class DemoAssignmentTests : IAsyncLifetime
{
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-demo-{Guid.NewGuid():N}"
    );
    private ExamRepository repository = null!;
    private FileStore files = null!;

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
    }

    public ValueTask DisposeAsync()
    {
        Directory.Delete(root, recursive: true);
        return ValueTask.CompletedTask;
    }

    [Theory]
    [InlineData(AppLanguage.De, "Stadt von oben (Demo)")]
    [InlineData(AppLanguage.En, "City from above (Demo)")]
    [InlineData(AppLanguage.Fr, "La ville vue d'en haut (Demo)")]
    [InlineData(AppLanguage.It, "La città vista dall'alto (Demo)")]
    [InlineData(AppLanguage.Rm, "La citad vesida dad aut (Demo)")]
    public void The_demo_assignment_is_in_the_app_language(AppLanguage language, string title)
    {
        var exam = DemoAssignment.Load(language, new DateOnly(2027, 3, 1));

        Assert.Equal(title, exam.Title);
        Assert.Equal(new DateOnly(2027, 3, 1), exam.Date);
        Assert.Equal(5, exam.Submissions.Count);
        Assert.All(exam.Submissions, s => Assert.True(s.HasPlaceholderName));
        Assert.Contains(exam.Submissions, s => s.Status == SubmissionStatus.Suggested);
        Assert.Contains(exam.Submissions, s => s.Status == SubmissionStatus.Completed);
    }

    [Fact]
    public void Each_demo_gets_new_ids_and_the_assessments_point_to_its_own_criteria()
    {
        var first = DemoAssignment.Load(AppLanguage.En, new DateOnly(2027, 3, 1));
        var second = DemoAssignment.Load(AppLanguage.En, new DateOnly(2027, 3, 1));

        Assert.NotEqual(first.Id, second.Id);
        var criteria = first.OrderedCriteria().Select(c => c.Id).ToHashSet();
        Assert.DoesNotContain(second.OrderedCriteria(), c => criteria.Contains(c.Id));
        Assert.All(first.Submissions.SelectMany(s => s.Assessments), a =>
            Assert.Contains(a.CriterionId, criteria)
        );
        Assert.All(first.Submissions, s =>
            Assert.All(s.Assessments, a => Assert.Equal(s.Id, a.SubmissionId))
        );
    }

    [Fact]
    public async Task An_opened_demo_assignment_is_stored_with_its_photos()
    {
        var id = await DemoAssignment.CreateAsync(
            AppLanguage.De,
            repository,
            files,
            new DateOnly(2027, 3, 1),
            TestContext.Current.CancellationToken
        );

        var exam = await repository.GetAsync(id);
        Assert.NotNull(exam);
        Assert.Equal("Stadt von oben (Demo)", exam.Title);
        Assert.Equal(5, exam.Submissions.Count);
        Assert.All(exam.Submissions.SelectMany(s => s.Images), i =>
            Assert.NotNull(files.TryResolveExisting(i.RelativePath))
        );
        Assert.All(exam.Submissions.Where(s => s.Status == SubmissionStatus.Suggested), s =>
            Assert.NotEmpty(s.Assessments)
        );
    }
}
