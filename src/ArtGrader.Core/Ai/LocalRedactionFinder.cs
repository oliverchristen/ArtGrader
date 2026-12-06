using System.Text.Json;
using System.Text.Json.Nodes;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

public sealed class LocalRedactionFinder(OllamaGateway ollama, IAiSettingsSource settings)
{
    public const int MaxCharacters = 20000;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(1);
    private (DateTimeOffset At, string? Model)? cached;

    public async Task<string?> AvailableModelAsync(CancellationToken cancellationToken)
    {
        if (cached is { } hit && DateTimeOffset.UtcNow - hit.At < CacheDuration)
        {
            return hit.Model;
        }
        var current = settings.Current();
        string? model;
        try
        {
            var installed = await ollama.ListModelsAsync(current.OllamaUrl, cancellationToken);
            model = LocalModelCatalog.PickInstalled(
                installed.Where(m => !m.Cloud).Select(m => m.Name),
                current.OllamaModel
            );
        }
        catch (ModelException)
        {
            model = null;
        }
        cached = (DateTimeOffset.UtcNow, model);
        return model;
    }

    /// <summary>The instructions; the AI names its reasons in the app language, because the teacher reads them.</summary>
    private static string System =>
        SystemTemplate.Replace("{language}", Prompts.OutputLanguage, StringComparison.Ordinal);

    private const string SystemTemplate = """
        You help a teacher to make a document for school anonymous before it goes to an AI.
        Find all passages that point to the school or to persons: the name of the school or of the school building,
        the place or municipality of the school, names and initials of teachers, names of pupils, names of classes
        (for example «2b»), addresses, e-mail addresses, telephone numbers and web addresses.

        These are not passages to find: the content of the task, technical terms, assessment criteria, years, names
        and abbreviations of school subjects (for example «BG» for Bildnerisches Gestalten, «TTG», «NMG») and general
        words such as «Schülerin», «Lehrperson», «Klasse», «élève», «classe» or «Name».

        Return each passage exactly as it is in the text, with the same spelling and without additional words.
        Give a short reason for each passage, in {language}, for example "school building", "place", "teacher".
        If there are no such passages, return an empty list.
        """;

    public async Task<IReadOnlyList<(string Text, string Reason)>> FindAsync(
        string text,
        CancellationToken cancellationToken
    )
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }
        var model = await AvailableModelAsync(cancellationToken)
            ?? throw new ModelNotConfiguredException(
                T("No local model is installed, or Ollama is not running.")
            );
        var document = text.Length > MaxCharacters ? text[..MaxCharacters] : text;
        var response = await ollama.CompleteJsonAsync(
            new ModelJsonRequest(
                System,
                [],
                [new TextPart("<document>\n" + document + "\n</document>")],
                Schema(),
                MaxTokens: 2000,
                Quick: true,
                LocalOnly: true,
                Model: model
            ),
            cancellationToken
        );

        try
        {
            var passages = JsonNode.Parse(response.Json)?["passages"]?.AsArray() ?? [];
            return
            [
                .. passages
                    .Select(p => ((string?)p?["text"] ?? "", (string?)p?["reason"] ?? ""))
                    .Where(p =>
                        p.Item1.Trim().Length >= 2
                        && text.Contains(p.Item1.Trim(), StringComparison.OrdinalIgnoreCase)
                    )
                    .Select(p => (p.Item1.Trim(), p.Item2.Trim())),
            ];
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw new ModelException(
                T("The local model did not return a readable answer. Please try again."),
                ex
            );
        }
    }

    private static JsonObject Schema() =>
        new()
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["passages"] = new JsonObject
                {
                    ["type"] = "array",
                    ["items"] = new JsonObject
                    {
                        ["type"] = "object",
                        ["properties"] = new JsonObject
                        {
                            ["text"] = new JsonObject { ["type"] = "string" },
                            ["reason"] = new JsonObject { ["type"] = "string" },
                        },
                        ["required"] = new JsonArray("text", "reason"),
                        ["additionalProperties"] = false,
                    },
                },
            },
            ["required"] = new JsonArray("passages"),
            ["additionalProperties"] = false,
        };
}
