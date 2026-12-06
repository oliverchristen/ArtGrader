using System.Net;
using System.Text;
using ArtGrader.Web.Services;
using Microsoft.AspNetCore.Http;

namespace ArtGrader.Web.Tests;

/// <summary>
/// A second start hands over to the running ArtGrader without ever sending the access key: both sides prove that they
/// know it. Another program on the port must neither learn the key nor get the browser opened on it.
/// </summary>
public class SecondStartTests
{
    private const string Key = "0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF0123456789ABCDEF";
    private const string Url = "http://localhost:5080";

    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 11, 29, 10, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => Now;
    }

    private static async Task<HttpContext> SendAsync(
        AccessGate gate,
        string path,
        Action<HttpRequest>? setup = null
    )
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        context.Request.Method = "POST";
        context.Request.Path = path;
        setup?.Invoke(context.Request);
        await gate.InvokeAsync(context, _ => Task.CompletedTask);
        return context;
    }

    private static string Body(HttpContext context)
    {
        context.Response.Body.Position = 0;
        return new StreamReader(context.Response.Body).ReadToEnd();
    }

    private static async Task<(string Nonce, string Proof)> HelloAsync(
        AccessGate gate,
        string clientNonce
    )
    {
        var context = await SendAsync(gate, AccessGate.HelloPath, r =>
            r.Headers[AccessGate.NonceHeader] = clientNonce
        );
        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        var parts = Body(context).Split(' ');
        return (parts[0], parts[1]);
    }

    private static Task<HttpContext> TicketAsync(
        AccessGate gate,
        string serverNonce,
        string proof
    ) => SendAsync(gate, AccessGate.TicketPath, r =>
        {
            r.Headers[AccessGate.NonceHeader] = serverNonce;
            r.Headers[AccessGate.ProofHeader] = proof;
        });

    private static readonly string ClientNonce = new('a', 64);

    [Fact]
    public async Task The_running_artgrader_proves_that_it_knows_the_key()
    {
        var (_, proof) = await HelloAsync(new AccessGate(Key, new Clock()), ClientNonce);

        Assert.Equal(AccessGate.Proof(Key, AccessGate.ServerSide, ClientNonce), proof);
        Assert.NotEqual(
            AccessGate.Proof(Key[..^1] + "0", AccessGate.ServerSide, ClientNonce),
            proof
        );
        Assert.DoesNotContain(Key, proof, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_second_start_that_proves_the_key_gets_a_ticket()
    {
        var gate = new AccessGate(Key, new Clock());
        var (serverNonce, _) = await HelloAsync(gate, ClientNonce);

        var context = await TicketAsync(
            gate,
            serverNonce,
            AccessGate.Proof(Key, AccessGate.ClientSide, serverNonce)
        );

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
        Assert.True(gate.Redeem(Body(context)));
    }

    [Fact]
    public async Task A_wrong_proof_the_key_itself_or_a_used_nonce_gets_no_ticket()
    {
        var clock = new Clock();
        var gate = new AccessGate(Key, clock);
        var (serverNonce, _) = await HelloAsync(gate, ClientNonce);
        var proof = AccessGate.Proof(Key, AccessGate.ClientSide, serverNonce);

        var wrong = await TicketAsync(
            gate,
            serverNonce,
            AccessGate.Proof(Key, AccessGate.ServerSide, serverNonce)
        );
        var withKeyOnly = await SendAsync(gate, AccessGate.TicketPath, r =>
            r.Headers[AccessGate.HeaderName] = Key
        );
        var (secondNonce, _) = await HelloAsync(gate, ClientNonce);
        await TicketAsync(
            gate,
            secondNonce,
            AccessGate.Proof(Key, AccessGate.ClientSide, secondNonce)
        );
        var reused = await TicketAsync(
            gate,
            secondNonce,
            AccessGate.Proof(Key, AccessGate.ClientSide, secondNonce)
        );
        var (lateNonce, _) = await HelloAsync(gate, ClientNonce);
        clock.Now += TimeSpan.FromSeconds(61);
        var late = await TicketAsync(
            gate,
            lateNonce,
            AccessGate.Proof(Key, AccessGate.ClientSide, lateNonce)
        );

        Assert.All([wrong, withKeyOnly, reused, late], c =>
            Assert.Equal(StatusCodes.Status403Forbidden, c.Response.StatusCode)
        );
        // The first nonce was spent by the wrong proof, so even the right proof no longer works.
        var afterWrong = await TicketAsync(gate, serverNonce, proof);
        Assert.Equal(StatusCodes.Status403Forbidden, afterWrong.Response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("not-hex-not-hex-not-hex-not-hex-not-hex-not-hex-not-hex-not-hex!")]
    public async Task A_hello_without_a_proper_nonce_gets_nothing(string nonce)
    {
        var context = await SendAsync(new AccessGate(Key, new Clock()), AccessGate.HelloPath, r =>
            r.Headers[AccessGate.NonceHeader] = nonce
        );

        Assert.Equal(StatusCodes.Status403Forbidden, context.Response.StatusCode);
    }

    /// <summary>Answers like an HTTP server and records every request it gets.</summary>
    private sealed class Server(Func<HttpRequestMessage, Task<HttpResponseMessage>> answer)
        : HttpMessageHandler
    {
        public List<string> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken
        )
        {
            Requests.Add(
                $"{request.Method} {request.RequestUri!.AbsolutePath} {string.Join(";", request.Headers.Select(h => $"{h.Key}={string.Join(",", h.Value)}"))}"
            );
            return await answer(request);
        }
    }

    private static HttpResponseMessage Text(string text) =>
        new(HttpStatusCode.OK) { Content = new StringContent(text, Encoding.UTF8) };

    [Fact]
    public async Task Another_program_on_the_port_learns_nothing_and_gets_no_browser()
    {
        var impostor = new Server(request =>
            Task.FromResult(
                request.RequestUri!.AbsolutePath switch
                {
                    SingleInstance.PingPath => Text(SingleInstance.PingAnswer),
                    AccessGate.HelloPath => Text($"{new string('b', 64)} {new string('c', 64)}"),
                    _ => Text("STOLEN-TICKET"),
                }
            )
        );

        var handover = await SingleInstance.HandOverAsync(Url, Key, new HttpClient(impostor));

        Assert.False(handover.Genuine);
        Assert.Null(handover.Ticket);
        Assert.DoesNotContain(impostor.Requests, r => r.Contains(Key, StringComparison.Ordinal));
        Assert.DoesNotContain(impostor.Requests, r =>
            r.Contains(AccessGate.TicketPath, StringComparison.Ordinal)
        );
    }

    [Fact]
    public async Task The_running_artgrader_hands_over_a_ticket_without_seeing_the_key()
    {
        var gate = new AccessGate(Key, new Clock());
        var genuine = new Server(async request =>
        {
            var context = await SendAsync(gate, request.RequestUri!.AbsolutePath, r =>
            {
                foreach (var header in request.Headers)
                {
                    r.Headers[header.Key] = string.Join(",", header.Value);
                }
            });
            return new HttpResponseMessage((HttpStatusCode)context.Response.StatusCode)
            {
                Content = new StringContent(Body(context)),
            };
        });

        var handover = await SingleInstance.HandOverAsync(Url, Key, new HttpClient(genuine));

        Assert.True(handover.Genuine);
        Assert.True(gate.Redeem(handover.Ticket));
        Assert.DoesNotContain(genuine.Requests, r => r.Contains(Key, StringComparison.Ordinal));
    }
}
