using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Storage;
using ArtGrader.Web.Data;
using ArtGrader.Web.PhoneUpload;
using ArtGrader.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SkiaSharp;

namespace ArtGrader.Web.Tests;

public sealed class PhoneUploadServerTests : IAsyncLifetime
{
    private readonly string root = Path.Combine(Path.GetTempPath(), $"artgrader-phone-{Guid.NewGuid():N}");
    private readonly GradingEvents events = new();
    private readonly HttpClient http = new();
    private ExamRepository repository = null!;
    private PhoneUploadServer server = null!;
    private Exam exam = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    public async ValueTask InitializeAsync()
    {
        var paths = new AppPaths(root);
        var factory = new Factory(new DbContextOptionsBuilder<AppDbContext>().UseSqlite($"Data Source={paths.Database};Pooling=False").Options);
        await using (var db = factory.CreateDbContext())
        {
            await db.Database.MigrateAsync();
            exam = new Exam { Title = "Stadt von oben" };
            db.Exams.Add(exam);
            await db.SaveChangesAsync();
        }
        repository = new ExamRepository(factory);
        server = new PhoneUploadServer(
            repository,
            new FileStore(paths),
            events,
            TimeProvider.System,
            new PhoneUploadOptions { ListenAddress = IPAddress.Loopback, Port = 0 },
            NullLogger<PhoneUploadServer>.Instance);
    }

    public async ValueTask DisposeAsync()
    {
        await server.CloseAsync();
        server.Dispose();
        http.Dispose();
        Directory.Delete(root, recursive: true);
    }

    private string BaseUrl => $"http://127.0.0.1:{server.Port}";

    private static byte[] Jpeg()
    {
        using var bitmap = new SKBitmap(60, 40);
        bitmap.Erase(SKColors.CornflowerBlue);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 90);
        return data.ToArray();
    }

    private async Task<HttpResponseMessage> SendPhotoAsync(PhoneSession session, byte[] key, string work)
    {
        var envelope = PhoneUploadCrypto.Seal(
            key,
            RandomNumberGenerator.GetBytes(PhoneUploadCrypto.NonceSize),
            Jpeg(),
            PhoneUploadCrypto.AssociatedData(session.Id, work));
        using var content = new ByteArrayContent(envelope);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return await http.PostAsync($"{BaseUrl}/m/{session.Id}/foto?work={work}", content);
    }

    private static byte[] KeyOf(PhoneSession session)
    {
        var link = session.Link("http://x");
        var key = link[(link.IndexOf("#k=", StringComparison.Ordinal) + 3)..].Replace('-', '+').Replace('_', '/');
        return Convert.FromBase64String(key.PadRight(key.Length + ((4 - (key.Length % 4)) % 4), '='));
    }

    [Fact]
    public async Task Photos_from_the_phone_become_works_of_the_assignment()
    {
        var changed = new List<Guid>();
        events.SubmissionChanged += (examId, _) => changed.Add(examId);
        var session = await server.OpenAsync(exam.Id, TestContext.Current.CancellationToken);
        var key = KeyOf(session);

        var page = await http.GetAsync($"{BaseUrl}/m/{session.Id}", TestContext.Current.CancellationToken);
        var front = await SendPhotoAsync(session, key, "work0001");
        var back = await SendPhotoAsync(session, key, "work0001");
        var other = await SendPhotoAsync(session, key, "work0002");

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains("<html", await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK], new[] { front.StatusCode, back.StatusCode, other.StatusCode });
        var saved = await repository.GetAsync(exam.Id);
        Assert.Equal([2, 1], saved!.Submissions.Select(s => s.Images.Count).OrderDescending());
        Assert.All(saved.Submissions, s => Assert.True(s.HasPlaceholderName));
        Assert.Equal(3, session.PhotoCount);
        Assert.Equal(3, changed.Count(id => id == exam.Id));
    }

    [Fact]
    public async Task After_the_teacher_ends_it_the_phone_can_add_nothing()
    {
        var session = await server.OpenAsync(exam.Id, TestContext.Current.CancellationToken);
        var baseUrl = BaseUrl;

        await server.CloseAsync();

        Assert.False(server.IsActive);
        Assert.True(session.IsEnded(DateTimeOffset.UtcNow));
        await Assert.ThrowsAsync<HttpRequestException>(() => http.GetAsync($"{baseUrl}/m/{session.Id}", TestContext.Current.CancellationToken));
        Assert.Empty((await repository.GetAsync(exam.Id))!.Submissions);
    }
}
