using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using SkiaSharp;

namespace ArtGrader.Core.Tests;

public class RubricGenerationTests
{
    private sealed class ProposingGateway : IModelGateway
    {
        public ModelJsonRequest? LastRequest { get; private set; }

        public Task<ModelJsonResponse> CompleteJsonAsync(
            ModelJsonRequest request,
            CancellationToken cancellationToken
        )
        {
            LastRequest = request;
            const string json = """
                {"categories":[
                  {"name":"Zentralperspektive","criteria":[{"text":"Die Fluchtlinien treffen sich im Fluchtpunkt.","assessedBy":"ai"}]},
                  {"name":"Arbeitsprozess","criteria":[{"text":"Hat ausdauernd und konzentriert gearbeitet.","assessedBy":"teacher"}]}
                ]}
                """;
            return Task.FromResult(new ModelJsonResponse(json, "m", new ModelUsage(0, 0, 0, 0)));
        }
    }

    [Fact]
    public async Task Criteria_are_proposed_from_the_task_and_the_teaching_material()
    {
        var gateway = new ProposingGateway();
        var page = ImagePreprocessorTests.Image(100, 140, SKEncodedImageFormat.Jpeg);

        var categories = await new RubricImportService(gateway).GenerateAsync(
            "Zeichne eine Stadt von oben in der Zentralperspektive.",
            [page],
            "Folie 3: Fluchtpunkt und Horizont",
            localOnly: true,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(["Zentralperspektive", "Arbeitsprozess"], categories.Select(c => c.Name));
        Assert.Equal(AssessedBy.Teacher, categories[1].Criteria.Single().AssessedBy);
        var request = gateway.LastRequest!;
        Assert.Equal(Prompts.RubricGenerateSystem, request.SystemPrompt);
        Assert.True(request.LocalOnly);
        var texts = request.SharedContext.OfType<TextPart>().Select(t => t.Text).ToList();
        Assert.Contains(texts, t =>
            t.Contains("<task>", StringComparison.Ordinal)
            && t.Contains("Stadt von oben", StringComparison.Ordinal)
        );
        Assert.Contains(texts, t =>
            t.Contains("<teaching_material>", StringComparison.Ordinal)
            && t.Contains("Fluchtpunkt", StringComparison.Ordinal)
        );
        Assert.Same(page, request.SharedContext.OfType<ImagePart>().Single().Jpeg);
    }

    [Fact]
    public async Task Without_a_task_nothing_is_sent()
    {
        var gateway = new ProposingGateway();

        await Assert.ThrowsAsync<ModelException>(() =>
            new RubricImportService(gateway).GenerateAsync(
                " ",
                [],
                "Folien",
                localOnly: false,
                TestContext.Current.CancellationToken
            )
        );

        Assert.Null(gateway.LastRequest);
    }

    [Fact]
    public void The_ai_is_told_to_mark_what_a_photo_cannot_show_for_the_teacher()
    {
        Assert.Contains("teacher", Prompts.RubricGenerateSystem, StringComparison.Ordinal);
        Assert.Contains("photo", Prompts.RubricGenerateSystem, StringComparison.Ordinal);
    }
}
