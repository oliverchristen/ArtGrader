using ArtGrader.Core.Localization;
using ArtGrader.Web.Services;

namespace ArtGrader.Web.Tests;

public class SchoolOverviewTests
{
    [Theory]
    [InlineData(AppLanguage.De, "de-CH", "<title>ArtGrader für die Schulleitung</title>")]
    [InlineData(AppLanguage.En, "en", "<title>ArtGrader for school management</title>")]
    [InlineData(AppLanguage.Fr, "fr-CH", "<title>ArtGrader pour la direction d'école</title>")]
    [InlineData(AppLanguage.It, "it-CH", "<title>ArtGrader per la direzione scolastica</title>")]
    [InlineData(AppLanguage.Rm, "rm", "<title>ArtGrader per la direcziun da scola</title>")]
    public void The_overview_for_school_management_is_built_into_the_app_in_each_language(
        AppLanguage language,
        string code,
        string title
    )
    {
        using var stream = SchoolOverview.Open(language);

        var html = new StreamReader(stream).ReadToEnd();
        Assert.Contains($"<html lang=\"{code}\">", html);
        Assert.Contains(title, html);
    }
}
