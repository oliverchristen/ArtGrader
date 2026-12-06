using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace ArtGrader.Core.Tests;

/// <summary>Answers like Ollama: a list of installed models, and a chat answer with the given content.</summary>
internal sealed class FakeOllama(string content) : HttpMessageHandler
{
    /// <summary>The local model that the fake reports as installed, besides a cloud model and a model of no catalog.</summary>
    public const string InstalledModel = "gemma4:26b";

    public JsonObject? Request { get; private set; }

    public bool Reachable { get; init; } = true;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (!Reachable)
        {
            throw new HttpRequestException("connection refused");
        }
        if (request.RequestUri!.AbsolutePath == "/api/tags")
        {
            const string tags =
                $$"""{"models":[{"name":"gemma4:31b-cloud","size":0},{"name":"llama3:8b","size":4000000000},{"name":"{{InstalledModel}}","size":18700000000}]}""";
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(tags, Encoding.UTF8, "application/json"),
            };
        }
        Request = JsonNode
            .Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!
            .AsObject();
        var body = new JsonObject
        {
            ["model"] = InstalledModel,
            ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = content },
            ["done_reason"] = "stop",
        };
        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
    }
}
