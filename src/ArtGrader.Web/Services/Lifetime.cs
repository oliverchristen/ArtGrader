using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace ArtGrader.Web.Services;

public sealed class ActiveTabs(TimeProvider clock)
{
    private int count;

    public int Count => Volatile.Read(ref count);

    public DateTimeOffset LastChange { get; private set; } = clock.GetUtcNow();

    public void Opened()
    {
        Interlocked.Increment(ref count);
        LastChange = clock.GetUtcNow();
    }

    public void Closed()
    {
        if (Interlocked.Decrement(ref count) < 0)
        {
            Interlocked.Exchange(ref count, 0);
        }
        LastChange = clock.GetUtcNow();
    }
}

public sealed class TabCircuitHandler(ActiveTabs tabs) : CircuitHandler
{
    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tabs.Opened();
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        tabs.Closed();
        return Task.CompletedTask;
    }
}

public sealed class IdleShutdown(
    ActiveTabs tabs,
    GradingQueue queue,
    ModelDownloads downloads,
    Updates.Updater updater,
    PhoneUpload.PhoneUploadServer phone,
    IHostApplicationLifetime lifetime,
    IConfiguration configuration,
    TimeProvider clock,
    ILogger<IdleShutdown> logger
) : BackgroundService
{
    public static bool ShouldStop(
        int openTabs,
        bool busy,
        DateTimeOffset lastChange,
        DateTimeOffset now,
        TimeSpan idle
    ) => idle > TimeSpan.Zero && openTabs == 0 && !busy && now - lastChange >= idle;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var idle = TimeSpan.FromMinutes(configuration.GetValue("ArtGrader:IdleMinutes", 30));
        if (idle <= TimeSpan.Zero)
        {
            return;
        }
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30), clock);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            if (
                ShouldStop(
                    tabs.Count,
                    queue.IsBusy || downloads.IsBusy || updater.IsBusy || phone.IsActive,
                    tabs.LastChange,
                    clock.GetUtcNow(),
                    idle
                )
            )
            {
                logger.LogInformation(
                    "No ArtGrader window has been open for {Minutes} minutes. ArtGrader is shutting down.",
                    idle.TotalMinutes
                );
                lifetime.StopApplication();
                return;
            }
        }
    }
}

/// <summary>The result of a second start: whether the running program proved to be ArtGrader, and its ticket.</summary>
public sealed record Handover(bool Genuine, string? Ticket);

public static class SingleInstance
{
    public const string PingPath = "/api/ping";
    public const string PingAnswer = "ArtGrader";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(2) };

    public static async Task<bool> IsRunningAsync(string url)
    {
        try
        {
            return await Http.GetStringAsync(url.TrimEnd('/') + PingPath) == PingAnswer;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Asks the program on the port to prove that it is ArtGrader of this user, then proves the key and asks for a
    /// ticket to open the browser with. The key itself never leaves this process: another program that holds the port
    /// learns nothing and gets no request for a ticket.
    /// </summary>
    public static async Task<Handover> HandOverAsync(
        string url,
        string key,
        HttpClient? http = null
    )
    {
        var client = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        try
        {
            var clientNonce = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
            using var hello = new HttpRequestMessage(
                HttpMethod.Post,
                url.TrimEnd('/') + AccessGate.HelloPath
            );
            hello.Headers.Add(AccessGate.NonceHeader, clientNonce);
            using var answer = await client.SendAsync(hello);
            var parts = answer.IsSuccessStatusCode
                ? (await answer.Content.ReadAsStringAsync()).Trim().Split(' ')
                : [];
            if (
                parts.Length != 2
                || !AccessGate.IsNonce(parts[0])
                || !AccessGate.SameProof(
                    parts[1],
                    AccessGate.Proof(key, AccessGate.ServerSide, clientNonce)
                )
            )
            {
                return new Handover(Genuine: false, Ticket: null);
            }

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                url.TrimEnd('/') + AccessGate.TicketPath
            );
            request.Headers.Add(AccessGate.NonceHeader, parts[0]);
            request.Headers.Add(
                AccessGate.ProofHeader,
                AccessGate.Proof(key, AccessGate.ClientSide, parts[0])
            );
            using var response = await client.SendAsync(request);
            var ticket = response.IsSuccessStatusCode
                ? (await response.Content.ReadAsStringAsync()).Trim()
                : null;
            return new Handover(
                Genuine: true,
                Ticket: string.IsNullOrEmpty(ticket) ? null : ticket
            );
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new Handover(Genuine: false, Ticket: null);
        }
        finally
        {
            if (http is null)
            {
                client.Dispose();
            }
        }
    }
}
