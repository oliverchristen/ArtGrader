using ArtGrader.Core.Ai;

namespace ArtGrader.Core.Tests;

public sealed class LocalModelCatalogTests
{
    [Fact]
    public void The_catalog_offers_the_two_gemma_4_models()
    {
        Assert.Equal(
            ["gemma4:31b", "gemma4:26b"],
            LocalModelCatalog.Recommended.Select(m => m.Name)
        );
    }

    [Fact]
    public void Without_a_chosen_model_the_first_installed_model_of_the_catalog_is_used()
    {
        var picked = LocalModelCatalog.PickInstalled(
            ["llama3:8b", "qwen3.8:27b", "gemma4:26b"],
            chosen: null
        );

        Assert.Equal("gemma4:26b", picked);
    }

    [Fact]
    public void A_model_that_left_the_catalog_still_works_when_it_is_chosen()
    {
        var picked = LocalModelCatalog.PickInstalled(
            ["qwen3-vl:32b", "gemma4:31b"],
            chosen: "qwen3-vl:32b"
        );

        Assert.Equal("qwen3-vl:32b", picked);
    }
}
