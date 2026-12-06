using System.Text.Json;
using System.Text.Json.Nodes;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Images;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Ai;

/// <summary>
/// Reads the names from a photo of a class list. Names are personal data, so only the local model reads them, also
/// when Claude is chosen for the assessment. The photo is not stored.
/// </summary>
public sealed class ClassListReader(OllamaGateway ollama, IAiSettingsSource settings)
{
    private const string System = """
        You read a class list from a photo, so that a teacher does not have to type the names.
        Return the names of the pupils in the order of the list, each name exactly as it is written: first name and
        last name, as they are on the list.
        No headings, class names, dates, numbers, names of teachers or other information.
        If you cannot read any names, return an empty list.
        """;

    public async Task<string?> AvailableModelAsync(CancellationToken cancellationToken)
    {
        try
        {
            var installed = await ollama.ListModelsAsync(
                settings.Current().OllamaUrl,
                cancellationToken
            );
            return LocalModelCatalog.PickInstalled(
                installed.Where(m => !m.Cloud).Select(m => m.Name),
                settings.Current().OllamaModel
            );
        }
        catch (ModelException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<string>> ReadAsync(
        Stream photo,
        CancellationToken cancellationToken
    )
    {
        var model = await AvailableModelAsync(cancellationToken)
            ?? throw new ModelNotConfiguredException(
                T("No local model is installed, or Ollama is not running.")
            );
        var jpeg = await ImagePreprocessor.ToJpegAsync(
            photo,
            ImagePreprocessor.StorageMaxSide,
            cancellationToken
        );
        var response = await ollama.CompleteJsonAsync(
            new ModelJsonRequest(
                System,
                [],
                [new ImagePart(jpeg), new TextPart("Read the names from this class list.")],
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
            var names = JsonNode.Parse(response.Json)?["names"]?.AsArray() ?? [];
            return ClassList.Parse(string.Join("\n", names.Select(n => (string?)n ?? "")));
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
                ["names"] = new JsonObject
                {
                    ["type"] = "array",
                    ["items"] = new JsonObject { ["type"] = "string" },
                },
            },
            ["required"] = new JsonArray("names"),
            ["additionalProperties"] = false,
        };
}
