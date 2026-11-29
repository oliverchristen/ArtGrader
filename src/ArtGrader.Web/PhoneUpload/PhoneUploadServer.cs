using System.Net;
using System.Text.Json;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Images;
using ArtGrader.Web.Data;
using ArtGrader.Web.Services;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.EntityFrameworkCore;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.PhoneUpload;

public sealed class PhoneUploadOptions
{
    /// <summary>Where the phone server listens. All networks in the app, only this computer in tests.</summary>
    public IPAddress ListenAddress { get; init; } = IPAddress.Any;

    /// <summary>The port to try first. If it is taken, the system picks a free one.</summary>
    public int Port { get; init; } = 5081;
}

/// <summary>
/// A second, small web server that is only running while the teacher takes photos with the phone. It serves the phone
/// page and takes photos, nothing else: assignments, names and grades cannot be reached from the network.
/// </summary>
public sealed class PhoneUploadServer(
    ExamRepository repository,
    FileStore files,
    GradingEvents events,
    TimeProvider clock,
    PhoneUploadOptions options,
    ILogger<PhoneUploadServer> logger) : BackgroundService
{
    // The phone makes photos smaller before it sends them; this leaves room for a full-size photo it cannot shrink.
    private const long MaxEnvelopeBytes = 40 * 1024 * 1024 + PhoneUploadCrypto.NonceSize + PhoneUploadCrypto.TagSize;

    private readonly SemaphoreSlim switching = new(1, 1);
    private WebApplication? app;
    private PhoneSession? session;

    public event Action? Changed;

    public PhoneSession? Current
    {
        get
        {
            var current = Volatile.Read(ref session);
            return current is not null && !current.IsEnded(clock.GetUtcNow()) ? current : null;
        }
    }

    public int? Port { get; private set; }

    public bool IsActive => Current is not null;

    /// <summary>Starts a new session for an assignment. A session of another assignment ends.</summary>
    public async Task<PhoneSession> OpenAsync(Guid examId, CancellationToken cancellationToken)
    {
        await switching.WaitAsync(cancellationToken);
        try
        {
            session?.End();
            if (app is null)
            {
                app = await StartServerAsync(cancellationToken);
            }
            var opened = new PhoneSession(examId, clock.GetUtcNow());
            Volatile.Write(ref session, opened);
            logger.LogInformation("The phone upload is open on port {Port}.", Port);
            Changed?.Invoke();
            return opened;
        }
        finally
        {
            switching.Release();
        }
    }

    public async Task CloseAsync()
    {
        await switching.WaitAsync();
        try
        {
            session?.End();
            Volatile.Write(ref session, null);
            if (app is not null)
            {
                await app.StopAsync();
                await app.DisposeAsync();
                app = null;
                Port = null;
                logger.LogInformation("The phone upload is closed.");
            }
        }
        finally
        {
            switching.Release();
        }
        Changed?.Invoke();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15), clock);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                if (app is not null && Current is null)
                {
                    await CloseAsync();
                }
            }
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            await CloseAsync();
        }
    }

    private async Task<WebApplication> StartServerAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await StartServerAsync(options.Port, cancellationToken);
        }
        catch (IOException ex) when (options.Port != 0 && ex.InnerException is Microsoft.AspNetCore.Connections.AddressInUseException)
        {
            return await StartServerAsync(0, cancellationToken);
        }
    }

    private async Task<WebApplication> StartServerAsync(int port, CancellationToken cancellationToken)
    {
        // An empty builder: no configuration files, no host filtering and no other parts of the main app.
        var builder = WebApplication.CreateEmptyBuilder(new WebApplicationOptions { ApplicationName = typeof(PhoneUploadServer).Assembly.GetName().Name });
        builder.WebHost.UseKestrelCore().ConfigureKestrel(kestrel =>
        {
            kestrel.AddServerHeader = false;
            kestrel.Limits.MaxRequestBodySize = MaxEnvelopeBytes;
            kestrel.Listen(options.ListenAddress, port);
        });
        builder.Services.AddRoutingCore();
        var server = builder.Build();
        server.MapGet("/m/{id}", (HttpContext context, string id) => PageAsync(context, id));
        server.MapPost("/m/{id}/foto", (HttpContext context, string id) => ReceiveAsync(context, id));
        try
        {
            await server.StartAsync(cancellationToken);
        }
        catch
        {
            await server.DisposeAsync();
            throw;
        }
        var address = server.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        Port = new Uri(address.Replace("0.0.0.0", "127.0.0.1", StringComparison.Ordinal).Replace("[::]", "127.0.0.1", StringComparison.Ordinal)).Port;
        return server;
    }

    private static void SetSafeHeaders(HttpResponse response)
    {
        response.Headers.CacheControl = "no-store";
        response.Headers.XContentTypeOptions = "nosniff";
        response.Headers["Referrer-Policy"] = "no-referrer";
    }

    private Task PageAsync(HttpContext context, string id)
    {
        var current = Current;
        SetSafeHeaders(context.Response);
        context.Response.Headers.ContentSecurityPolicy =
            "default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src blob:; connect-src 'self'; form-action 'none'; base-uri 'none'; frame-ancestors 'none'";
        context.Response.ContentType = "text/html; charset=utf-8";
        if (current is null || current.Id != id)
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            return context.Response.WriteAsync(PhonePage.Ended());
        }
        return context.Response.WriteAsync(PhonePage.Html(current.Id));
    }

    private async Task ReceiveAsync(HttpContext context, string id)
    {
        SetSafeHeaders(context.Response);
        var current = Current;
        if (current is null || current.Id != id)
        {
            await AnswerAsync(context, StatusCodes.Status404NotFound, T("The connection to ArtGrader has ended. Scan the QR code on the computer again."));
            return;
        }
        if (context.Request.ContentLength is > MaxEnvelopeBytes)
        {
            await AnswerAsync(context, StatusCodes.Status413PayloadTooLarge, T("The photo is larger than 40 MB."));
            return;
        }

        byte[] envelope;
        try
        {
            using var buffer = new MemoryStream();
            await context.Request.Body.CopyToAsync(buffer, context.RequestAborted);
            envelope = buffer.ToArray();
        }
        catch (BadHttpRequestException)
        {
            await AnswerAsync(context, StatusCodes.Status413PayloadTooLarge, T("The photo is larger than 40 MB."));
            return;
        }

        var work = context.Request.Query["work"].ToString();
        await current.Uploads.WaitAsync(context.RequestAborted);
        try
        {
            var photo = current.Open(work, envelope, clock.GetUtcNow());
            switch (photo.Status)
            {
                case PhonePhotoStatus.Accepted:
                    break;
                case PhonePhotoStatus.Replayed:
                    // The phone sends again when it did not get the answer; the photo is already here.
                    await AnswerAsync(context, StatusCodes.Status200OK, null, current.PhotoCount);
                    return;
                case PhonePhotoStatus.Ended:
                    await AnswerAsync(context, StatusCodes.Status404NotFound, T("The connection to ArtGrader has ended. Scan the QR code on the computer again."));
                    return;
                case PhonePhotoStatus.Full:
                    await AnswerAsync(context, StatusCodes.Status413PayloadTooLarge, T("You have sent {0} photos. Scan the QR code on the computer again for more.", PhoneSession.MaxPhotos));
                    return;
                default:
                    await AnswerAsync(context, StatusCodes.Status403Forbidden, T("The photo could not be checked. Scan the QR code on the computer again."));
                    return;
            }

            string path;
            try
            {
                await using var jpeg = new MemoryStream(photo.Jpeg!);
                path = await files.SaveSubmissionImageAsync(current.ExamId, jpeg, CancellationToken.None);
            }
            catch (UnsupportedImageException ex)
            {
                await AnswerAsync(context, StatusCodes.Status415UnsupportedMediaType, ex.Message);
                return;
            }

            var image = new SubmissionImage { OriginalName = "", RelativePath = path };
            Guid submissionId;
            try
            {
                if (current.SubmissionOf(work) is { } existing && await repository.SubmissionExistsAsync(current.ExamId, existing))
                {
                    await repository.AddImagesAsync(existing, [image]);
                    submissionId = existing;
                }
                else
                {
                    submissionId = (await repository.AddSubmissionAsync(current.ExamId, null, [image])).Id;
                }
            }
            catch (DbUpdateException ex)
            {
                // The assignment was deleted on the computer.
                logger.LogWarning(ex, "A photo from the phone could not be saved.");
                files.Delete(path);
                current.End();
                await AnswerAsync(context, StatusCodes.Status404NotFound, T("The connection to ArtGrader has ended. Scan the QR code on the computer again."));
                return;
            }

            current.Added(work, submissionId, clock.GetUtcNow());
            events.Raise(current.ExamId, submissionId);
            Changed?.Invoke();
            await AnswerAsync(context, StatusCodes.Status200OK, null, current.PhotoCount);
        }
        finally
        {
            current.Uploads.Release();
        }
    }

    private static Task AnswerAsync(HttpContext context, int status, string? error, int? photos = null)
    {
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        return context.Response.WriteAsync(JsonSerializer.Serialize(new { error, photos }));
    }

    public override void Dispose()
    {
        switching.Dispose();
        base.Dispose();
    }
}
