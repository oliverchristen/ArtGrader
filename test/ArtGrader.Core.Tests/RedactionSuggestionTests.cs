using System.Net;
using System.Text;
using System.Text.Json.Nodes;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Documents;

namespace ArtGrader.Core.Tests;

public class RedactionSuggestionTests
{
    private const string Exercise = "Aufgabe Zentralperspektive   BG // S. Beispiel // Lindengut Musterwil // 2024\n"
        + "Fragen an s.beispiel@schule-musterwil.ch oder 062 311 22 33, Infos auf www.lindengut.ch.\n"
        + "Zeichne eine Stadt von oben. Holtenbach ist kein Treffer.";

    [Fact]
    public void Terms_from_the_list_are_found_as_whole_words_ignoring_case()
    {
        var hits = RedactionSuggestions.Find(Exercise, ["Musterwil", "lindengut", "S. Beispiel", " ", "x"]);

        Assert.Equal(["S. Beispiel", "Lindengut", "Musterwil"], hits.Where(h => h.Reason == "Liste").Select(h => h.Text));
    }

    [Fact]
    public void Email_phone_and_web_addresses_are_found_without_a_list()
    {
        var hits = RedactionSuggestions.Find(Exercise, []);

        Assert.Contains(hits, h => h is { Reason: "E-Mail", Text: "s.beispiel@schule-musterwil.ch" });
        Assert.Contains(hits, h => h is { Reason: "Telefon", Text: "062 311 22 33" });
        Assert.Contains(hits, h => h is { Reason: "Webadresse", Text: "www.lindengut.ch" });
        Assert.DoesNotContain(hits, h => h.Text == "2024");
    }

    [Fact]
    public void Overlapping_hits_are_merged_and_applied_once()
    {
        var hits = RedactionSuggestions.Find("Schulhaus Lindengut Musterwil", ["Lindengut Musterwil", "Musterwil"]);

        var hit = Assert.Single(hits);
        Assert.Equal("Schulhaus [geschwärzt]", RedactionSuggestions.Apply("Schulhaus Lindengut Musterwil", hits));
        Assert.Equal(10, hit.Start);
    }

    [Fact]
    public void Redacted_markers_are_not_suggested_again()
    {
        var text = RedactionSuggestions.Apply(Exercise, RedactionSuggestions.Find(Exercise, ["Musterwil", "Lindengut", "S. Beispiel"]));

        Assert.Empty(RedactionSuggestions.Find(text, ["Musterwil", "Lindengut", "S. Beispiel"]));
        Assert.DoesNotContain("Musterwil", text.Replace("Holtenbach", ""));
    }

    private sealed class FakeOllama(string content) : HttpMessageHandler
    {
        public JsonObject? Request { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!.AsObject();
            var body = new JsonObject
            {
                ["model"] = "qwen3.8:27b",
                ["message"] = new JsonObject { ["role"] = "assistant", ["content"] = content },
                ["done_reason"] = "stop",
            };
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json") };
        }
    }

    private sealed class ClaudeSelected : IAiSettingsSource
    {
        public AiSettings Current() =>
            new(AiProvider.Anthropic, "sk-test", AiSettings.DefaultModel, "high", AiSettings.DefaultOllamaUrl, "qwen3.8:27b");
    }

    [Fact]
    public async Task Local_model_runs_on_ollama_even_when_claude_is_selected_and_only_real_passages_are_kept()
    {
        var fake = new FakeOllama("""{"stellen":[{"text":"S. Beispiel","grund":"Lehrperson"},{"text":"Schule Erfunden","grund":"Schulhaus"},{"text":"Lindengut Musterwil","grund":"Schulhaus"}]}""");

        var found = await new LocalRedactionFinder(new OllamaGateway(new HttpClient(fake), new ClaudeSelected())).FindAsync(Exercise, default);

        Assert.Equal([("S. Beispiel", "Lehrperson"), ("Lindengut Musterwil", "Schulhaus")], found);
        Assert.False((bool)fake.Request!["think"]!);
        Assert.Contains("Lindengut Musterwil", (string)fake.Request["messages"]![1]!["content"]!);
        var hits = RedactionSuggestions.Find(Exercise, [], found);
        Assert.Contains(hits, h => h is { Text: "S. Beispiel", Reason: "Lehrperson" });
    }
}
