using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;

namespace ArtGrader.Core.Tests;

public partial class Lehrplan21Tests
{
    [Fact]
    public void The_catalog_has_the_twelve_competences_of_bildnerisches_gestalten()
    {
        var codes = Lehrplan21.Competences.Select(c => c.Code).ToList();

        Assert.Equal(12, codes.Count);
        Assert.Equal(codes.Count, codes.Distinct().Count());
        Assert.All(codes, code => Assert.Matches(Code(), code));
        Assert.Contains("BG.2.B.1", codes);
        Assert.All(Lehrplan21.Competences, c => Assert.False(string.IsNullOrWhiteSpace(c.Aspect + c.Summary)));
    }

    [Theory]
    [InlineData("BG.2.B.1", "BG.2.B.1")]
    [InlineData(" bg.2.b.1 ", "BG.2.B.1")]
    [InlineData("BG.9.Z.9", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void Only_codes_of_the_catalog_are_found(string? code, string? expected) =>
        Assert.Equal(expected, Lehrplan21.Find(code)?.Code);

    [Fact]
    public void The_ai_must_choose_a_competence_of_the_catalog_for_each_criterion()
    {
        var criterion = Schemas.Rubric()["properties"]!["categories"]!["items"]!["properties"]!["criteria"]!["items"]!;

        var allowed = criterion["properties"]!["competence"]!["enum"]!.AsArray().Select(v => (string)v!).ToList();

        Assert.Equal(Lehrplan21.Competences.Select(c => c.Code), allowed);
        Assert.Contains("competence", criterion["required"]!.AsArray().Select(v => (string)v!));
    }

    [Fact]
    public void Both_prompts_list_the_competences()
    {
        Assert.All(Lehrplan21.Competences, c =>
        {
            Assert.Contains(c.Code, Prompts.RubricImportSystem, StringComparison.Ordinal);
            Assert.Contains(c.Code, Prompts.RubricGenerateSystem, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void The_competence_of_each_criterion_is_kept_and_an_unknown_one_dropped()
    {
        const string Json = """
            {"categories":[{"name":"Perspektive","criteria":[
              {"text":"Die Fluchtlinien treffen sich.","assessedBy":"ai","competence":"BG.2.B.1"},
              {"text":"Sorgfältig gezeichnet.","assessedBy":"ai","competence":"BG.7.X.1"}]}]}
            """;

        var criteria = RubricImportService.Parse(Json).Single().Criteria;

        Assert.Equal(["BG.2.B.1", null], criteria.Select(k => k.Competence));
    }

    [GeneratedRegex(@"^BG\.[1-3]\.[A-D]\.[1-9]$")]
    private static partial Regex Code();
}
