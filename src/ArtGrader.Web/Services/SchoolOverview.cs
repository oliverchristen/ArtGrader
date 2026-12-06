using ArtGrader.Core.Localization;

namespace ArtGrader.Web.Services;

/// <summary>The overview for school management (docs/school-management.*.html), built into the app.</summary>
public static class SchoolOverview
{
    public static Stream Open(AppLanguage language) =>
        typeof(SchoolOverview).Assembly.GetManifestResourceStream(
            $"school-management.{language.ToString().ToLowerInvariant()}.html"
        )
        ?? throw new InvalidOperationException(
            $"The overview for school management is missing for {language}."
        );
}
