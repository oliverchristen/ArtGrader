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
        Du liest eine Klassenliste von einem Foto ab, damit eine Lehrperson die Namen nicht abtippen muss.
        Gib die Namen der Schülerinnen und Schüler in der Reihenfolge der Liste zurück, jeden Namen genau so, wie er
        geschrieben ist: Vorname und Nachname, wie sie auf der Liste stehen.
        Keine Überschriften, Klassenbezeichnungen, Daten, Nummern, Namen von Lehrpersonen oder andere Angaben.
        Wenn du keine Namen lesen kannst, gib eine leere Liste zurück.
        """;

    public async Task<string?> AvailableModelAsync(CancellationToken cancellationToken)
    {
        try
        {
            var installed = await ollama.ListModelsAsync(settings.Current().OllamaUrl, cancellationToken);
            return LocalModelCatalog.PickInstalled(installed.Where(m => !m.Cloud).Select(m => m.Name), settings.Current().OllamaModel);
        }
        catch (ModelException)
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<string>> ReadAsync(Stream photo, CancellationToken cancellationToken)
    {
        var model = await AvailableModelAsync(cancellationToken)
            ?? throw new ModelNotConfiguredException(T("No local model is installed, or Ollama is not running."));
        var jpeg = await ImagePreprocessor.ToJpegAsync(photo, ImagePreprocessor.StorageMaxSide, cancellationToken);
        var response = await ollama.CompleteJsonAsync(
            new ModelJsonRequest(
                System,
                [],
                [new ImagePart(jpeg), new TextPart("Lies die Namen von dieser Klassenliste ab.")],
                Schema(),
                MaxTokens: 2000,
                Quick: true,
                LocalOnly: true,
                Model: model),
            cancellationToken);
        try
        {
            var names = JsonNode.Parse(response.Json)?["namen"]?.AsArray() ?? [];
            return ClassList.Parse(string.Join("\n", names.Select(n => (string?)n ?? "")));
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw new ModelException(T("The local model did not return a readable answer. Please try again."), ex);
        }
    }

    private static JsonObject Schema() => new()
    {
        ["type"] = "object",
        ["properties"] = new JsonObject
        {
            ["namen"] = new JsonObject { ["type"] = "array", ["items"] = new JsonObject { ["type"] = "string" } },
        },
        ["required"] = new JsonArray("namen"),
        ["additionalProperties"] = false,
    };
}
