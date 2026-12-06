using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using ArtGrader.Core.Ai;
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
    private readonly string root = Path.Combine(
        Path.GetTempPath(),
        $"artgrader-phone-{Guid.NewGuid():N}"
    );
    private readonly GradingEvents events = new();
    private readonly HttpClient http = new();
    private ExamRepository repository = null!;
    private PhoneUploadServer server = null!;
    private Exam exam = null!;

    private sealed class Factory(DbContextOptions<AppDbContext> options)
        : IDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext() => new(options);
    }

    private sealed class ClaudeSelected : IAiSettingsSource
    {
        public AiSettings Current() =>
            new(
                AiProvider.Anthropic,
                "sk-test",
                AiSettings.DefaultModel,
                "high",
                AiSettings.DefaultOllamaUrl,
                null
            );
    }

    /// <summary>A local model that reads two names from any photo of a class list.</summary>
    private sealed class LocalModel : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            var body =
                request.RequestUri!.AbsolutePath == "/api/tags"
                    ? """{"models":[{"name":"qwen3.8:27b","size":17700000000}]}"""
                    : """{"model":"qwen3.8:27b","message":{"role":"assistant","content":"{\"names\":[\"Mia Huber\",\"Lea Brunner\"]}"},"done_reason":"stop"}""";
            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        body,
                        System.Text.Encoding.UTF8,
                        "application/json"
                    ),
                }
            );
        }
    }

    public async ValueTask InitializeAsync()
    {
        var paths = new AppPaths(root);
        var factory = new Factory(
            new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite($"Data Source={paths.Database};Pooling=False")
                .Options
        );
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
            new ClassListReader(
                new OllamaGateway(new HttpClient(new LocalModel()), new ClaudeSelected()),
                new ClaudeSelected()
            ),
            TimeProvider.System,
            new PhoneUploadOptions { ListenAddress = IPAddress.Loopback, Port = 0 },
            NullLogger<PhoneUploadServer>.Instance
        );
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

    private async Task<HttpResponseMessage> SendPhotoAsync(
        PhoneSession session,
        byte[] key,
        string work
    )
    {
        var envelope = PhoneUploadCrypto.Seal(
            key,
            RandomNumberGenerator.GetBytes(PhoneUploadCrypto.NonceSize),
            Jpeg(),
            PhoneUploadCrypto.AssociatedData(session.Id, work)
        );
        using var content = new ByteArrayContent(envelope);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return await http.PostAsync($"{BaseUrl}/m/{session.Id}/photo?work={work}", content);
    }

    private static byte[] KeyOf(PhoneSession session)
    {
        var link = session.Link("http://x");
        var key = link[(link.IndexOf("#k=", StringComparison.Ordinal) + 3)..]
            .Replace('-', '+')
            .Replace('_', '/');
        return Convert.FromBase64String(
            key.PadRight(key.Length + ((4 - (key.Length % 4)) % 4), '=')
        );
    }

    [Fact]
    public async Task Photos_from_the_phone_become_works_of_the_assignment()
    {
        var changed = new List<Guid>();
        events.SubmissionChanged += (examId, _) => changed.Add(examId);
        var session = await server.OpenAsync(exam.Id, TestContext.Current.CancellationToken);
        var key = KeyOf(session);

        var page = await http.GetAsync(
            $"{BaseUrl}/m/{session.Id}",
            TestContext.Current.CancellationToken
        );
        var front = await SendPhotoAsync(session, key, "work0001");
        var back = await SendPhotoAsync(session, key, "work0001");
        var other = await SendPhotoAsync(session, key, "work0002");

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        Assert.Contains(
            "<html",
            await page.Content.ReadAsStringAsync(TestContext.Current.CancellationToken)
        );
        Assert.Equal(
            [HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK],
            new[] { front.StatusCode, back.StatusCode, other.StatusCode }
        );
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
        await Assert.ThrowsAsync<HttpRequestException>(() =>
            http.GetAsync($"{baseUrl}/m/{session.Id}", TestContext.Current.CancellationToken)
        );
        Assert.Empty((await repository.GetAsync(exam.Id))!.Submissions);
    }

    [Fact]
    public async Task Photos_of_a_document_replace_it_and_become_its_pages()
    {
        var ct = TestContext.Current.CancellationToken;
        await repository.SetDocumentAsync(
            exam.Id,
            DocumentKind.Task,
            new StoredFile { OriginalName = "alt.docx", RelativePath = "x/alt.docx" },
            "Alter Text",
            []
        );
        var changed = new List<Guid>();
        events.SubmissionChanged += (examId, _) => changed.Add(examId);
        var session = await server.OpenAsync(exam.Id, PhoneTarget.Task, ct);
        var key = KeyOf(session);

        var page = await http.GetStringAsync($"{BaseUrl}/m/{session.Id}", ct);
        var first = await SendPhotoAsync(session, key, "page0001");
        var second = await SendPhotoAsync(session, key, "page0001");

        Assert.Contains("\"works\":false", page);
        Assert.Equal(
            [HttpStatusCode.OK, HttpStatusCode.OK],
            new[] { first.StatusCode, second.StatusCode }
        );
        var saved = (await repository.GetAsync(exam.Id))!;
        Assert.Null(saved.ExerciseFile);
        Assert.Equal("", saved.ExerciseText);
        Assert.Equal([0, 1], saved.PagesOf(DocumentKind.Task).Select(p => p.Order));
        Assert.Empty(saved.Submissions);
        Assert.Equal(2, changed.Count(id => id == exam.Id));
    }

    [Fact]
    public async Task A_photo_of_the_class_list_adds_the_names_the_local_model_reads()
    {
        var ct = TestContext.Current.CancellationToken;
        await repository.SetClassListAsync(exam.Id, "Lea Brunner");
        var session = await server.OpenAsync(exam.Id, PhoneTarget.ClassList, ct);

        var answer = await SendPhotoAsync(session, KeyOf(session), "list0001");

        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
        var saved = (await repository.GetAsync(exam.Id))!;
        Assert.Equal(["Lea Brunner", "Mia Huber"], ClassList.Parse(saved.ClassList));
        Assert.Empty(saved.Submissions);
    }
}
