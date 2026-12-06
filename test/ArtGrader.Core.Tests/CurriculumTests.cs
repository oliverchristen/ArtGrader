using ArtGrader.Core.Ai;
using ArtGrader.Core.Domain;
using ArtGrader.Core.Localization;

namespace ArtGrader.Core.Tests;

[Collection(nameof(LanguageSwitching))]
public sealed class CurriculumTests : IDisposable
{
    public void Dispose()
    {
        Curricula.Chosen = null;
        Language.Current = AppLanguage.De;
    }

    [Theory]
    [InlineData(AppLanguage.De, CurriculumKind.Lehrplan21)]
    [InlineData(AppLanguage.Rm, CurriculumKind.Lehrplan21)]
    [InlineData(AppLanguage.En, CurriculumKind.Lehrplan21)]
    [InlineData(AppLanguage.Fr, CurriculumKind.Per)]
    [InlineData(AppLanguage.It, CurriculumKind.PianoDiStudio)]
    public void Without_a_choice_the_curriculum_follows_the_language(
        AppLanguage language,
        CurriculumKind expected
    )
    {
        Language.Current = language;

        Assert.Equal(expected, Curricula.Current.Kind);
    }

    [Fact]
    public void The_chosen_curriculum_wins_over_the_language()
    {
        Language.Current = AppLanguage.It;
        Curricula.Chosen = CurriculumKind.Lehrplan21;

        Assert.Equal(CurriculumKind.Lehrplan21, Curricula.Current.Kind);
    }

    [Fact]
    public void Each_curriculum_has_competences_with_codes_unique_over_all_curricula()
    {
        var codes = Curricula
            .All.SelectMany(c => c.Competences)
            .Select(c => c.Code.ToUpperInvariant())
            .ToList();

        Assert.All(Curricula.All, c => Assert.NotEmpty(c.Competences));
        Assert.Equal(codes.Count, codes.Distinct().Count());
    }

    [Fact]
    public void Each_competence_has_a_description_of_its_own_and_an_official_link()
    {
        Assert.All(Curricula.All.SelectMany(c => c.Competences), c =>
        {
            Assert.False(string.IsNullOrWhiteSpace(c.Area + c.Summary));
            Assert.InRange(c.Description.Length, 120, 500);
            Assert.EndsWith(".", c.Description, StringComparison.Ordinal);
            Assert.Equal(Uri.UriSchemeHttps, c.Url.Scheme);
        });
    }

    [Fact]
    public void A_criterion_keeps_a_competence_of_another_curriculum()
    {
        Curricula.Chosen = CurriculumKind.Per;
        var code = Lehrplan21.Competences[0].Code;

        Assert.Null(Curricula.Current.Find(code));
        Assert.Equal(code, Curricula.Find(code)?.Code);
    }

    [Theory]
    [InlineData(CurriculumKind.Per)]
    [InlineData(CurriculumKind.PianoDiStudio)]
    public void The_ai_chooses_from_the_competences_of_the_current_curriculum(CurriculumKind kind)
    {
        Curricula.Chosen = kind;
        var curriculum = Curricula.Of(kind);
        var criterion = Schemas.Rubric()["properties"]!["categories"]!["items"]!["properties"]![
            "criteria"
        ]!["items"]!;

        var allowed = criterion["properties"]!["competence"]!["enum"]!
            .AsArray()
            .Select(v => (string)v!);

        Assert.Equal(curriculum.Competences.Select(c => c.Code), allowed);
        Assert.All(curriculum.Competences, c =>
        {
            Assert.Contains(c.Code, Prompts.RubricImportSystem, StringComparison.Ordinal);
            Assert.Contains(c.Code, Prompts.RubricGenerateSystem, StringComparison.Ordinal);
        });
        Assert.Contains(curriculum.Name, Prompts.RubricGenerateSystem, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "Lehrplan 21",
            Prompts.RubricGenerateSystem,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void The_import_keeps_a_competence_of_the_current_curriculum()
    {
        Curricula.Chosen = CurriculumKind.Per;
        var code = Curricula.Current.Competences[0].Code;
        var json = $$"""
            {"categories":[{"name":"Perspective","criteria":[
              {"text":"Les lignes de fuite se rejoignent.","assessedBy":"ai","competence":"{{code}}"}]}]}
            """;

        var criterion = RubricImportService.Parse(json).Single().Criteria.Single();

        Assert.Equal(code, criterion.Competence);
    }
}
