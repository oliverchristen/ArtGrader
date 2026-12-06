using System.Text.Json.Nodes;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;

namespace ArtGrader.Core.Tests;

public class ClassListTests
{
    [Fact]
    public void A_pasted_list_becomes_clean_names()
    {
        const string pasted = """
            Klassenliste 2b
            Name

            1. Lea Brunner
            2) Noah  Keller
            - Mia Huber
            3	Elin	Frei
            lea brunner
            • Jonas Graf
            """;

        Assert.Equal(
            ["Lea Brunner", "Noah Keller", "Mia Huber", "Elin Frei", "Jonas Graf"],
            ClassList.Parse(pasted)
        );
    }

    [Fact]
    public void An_empty_list_has_no_names_and_a_long_one_is_cut()
    {
        Assert.Empty(ClassList.Parse(null));
        Assert.Empty(ClassList.Parse("  \n \n"));
        var many = string.Join(
            "\n",
            Enumerable
                .Range(1, 200)
                .Select(i => $"Kind Nummer{(char)('a' + i % 26)}{(char)('a' + i / 26)}")
        );
        Assert.Equal(ClassList.MaxNames, ClassList.Parse(many).Count);
    }

    [Fact]
    public void Names_read_from_a_photo_are_added_once_at_the_end()
    {
        var merged = ClassList.Merge("Lea Brunner\nNoah Keller", ["noah keller", "Mia Huber"]);

        Assert.Equal("Lea Brunner\nNoah Keller\nMia Huber", merged);
        Assert.Equal("Mia Huber", ClassList.Merge("", ["Mia Huber"]));
    }

    [Fact]
    public void Suggestions_leave_out_names_other_works_have_and_put_the_best_match_first()
    {
        string[] names = ["Lea Brunner", "Noah Keller", "Mia Huber", "Leandro Meier"];

        Assert.Equal(
            ["Lea Brunner", "Mia Huber", "Leandro Meier"],
            ClassList.Suggestions(names, ["noah keller", "Fuchs Indigo"], null)
        );
        Assert.Equal(["Leandro Meier"], ClassList.Suggestions(names, [], "lean"));
        Assert.Equal(["Lea Brunner"], ClassList.Suggestions(names, [], "unn"));
        Assert.Equal(["Lea Brunner", "Leandro Meier"], ClassList.Suggestions(names, [], "Le"));
        Assert.Equal(["Mia Huber"], ClassList.Suggestions(names, [], "hub"));
        Assert.Empty(ClassList.Suggestions([], [], "Lea"));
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

    [Fact]
    public async Task A_photo_of_the_class_list_is_read_by_the_local_model_even_when_claude_is_chosen()
    {
        var fake = new FakeOllama(
            """{"names":["1. Lea Brunner","Noah Keller","Klasse 2b","Noah Keller"]}"""
        );
        var settings = new ClaudeSelected();
        var reader = new ClassListReader(
            new OllamaGateway(new HttpClient(fake), settings),
            settings
        );

        var names = await reader.ReadAsync(
            new MemoryStream(ImagePreprocessorTests.Image(600, 800)),
            TestContext.Current.CancellationToken
        );

        Assert.Equal(["Lea Brunner", "Noah Keller"], names);
        Assert.Equal(FakeOllama.InstalledModel, (string)fake.Request!["model"]!);
        Assert.Single(fake.Request["messages"]![1]!["images"]!.AsArray());
    }

    [Fact]
    public async Task Without_a_local_model_the_photo_cannot_be_read()
    {
        var settings = new ClaudeSelected();
        var reader = new ClassListReader(
            new OllamaGateway(new HttpClient(new FakeOllama("{}") { Reachable = false }), settings),
            settings
        );

        Assert.Null(await reader.AvailableModelAsync(TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ModelNotConfiguredException>(() =>
            reader.ReadAsync(
                new MemoryStream(ImagePreprocessorTests.Image(60, 80)),
                TestContext.Current.CancellationToken
            )
        );
    }
}
