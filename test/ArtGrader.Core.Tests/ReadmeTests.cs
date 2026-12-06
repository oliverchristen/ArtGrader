using System.Text.RegularExpressions;

namespace ArtGrader.Core.Tests;

/// <summary>
/// README.md is the English main version; the other languages translate the part for teachers above the marker. These
/// tests catch a translation that was not changed together with the main version.
/// </summary>
public partial class ReadmeTests
{
    private const string Marker = "<!-- developers";

    public static TheoryData<string> Translations => new("de", "fr", "it", "rm");

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_has_the_same_sections_as_the_main_version(string language) =>
        Assert.Equal(HeadingLevels(TeacherPart("en")), HeadingLevels(TeacherPart(language)));

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_has_the_same_links_as_the_main_version(string language) =>
        // A link to a guide in docs/ may go to its translation: docs/api-key.de.md for docs/api-key.md.
        Assert.Equal(
            Links(TeacherPart("en")),
            Links(TeacherPart(language))
                .Select(link => link.Replace($".{language}.md", ".md", StringComparison.Ordinal))
        );

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_shows_the_same_screenshots_in_its_own_language(string language)
    {
        var expected = Images(TeacherPart("en"))
            .Select(path => path.Replace("/en/", $"/{language}/", StringComparison.Ordinal));

        Assert.Equal(expected, Images(TeacherPart(language)));
    }

    [Theory]
    [MemberData(nameof(Translations))]
    public void A_translation_links_to_the_english_part_for_developers(string language)
    {
        var developers = Text(language)[Text(language).IndexOf(Marker, StringComparison.Ordinal)..];

        Assert.Contains("(README.md#for-developers)", developers, StringComparison.Ordinal);
        Assert.Contains(
            "## For developers",
            Text("en")[Text("en").IndexOf(Marker, StringComparison.Ordinal)..],
            StringComparison.Ordinal
        );
    }

    [Theory]
    [InlineData("en")]
    [MemberData(nameof(Translations))]
    public void Every_version_starts_with_links_to_all_other_versions(string language)
    {
        var bar = Text(language).Split('\n')[0];

        Assert.All(Languages.Where(other => other != language), other =>
            Assert.Contains($"]({FileName(other)})", bar, StringComparison.Ordinal)
        );
    }

    [Theory]
    [InlineData("en")]
    [MemberData(nameof(Translations))]
    public void Every_screenshot_exists(string language) =>
        Assert.All(Images(TeacherPart(language)), path =>
            Assert.True(File.Exists(Path.Combine(Root, path)), $"{path} is missing")
        );

    private static readonly string[] Languages = ["en", "de", "fr", "it", "rm"];

    private static readonly string Root = RepositoryRoot();

    private static string FileName(string language) =>
        language == "en" ? "README.md" : $"README.{language}.md";

    private static string Text(string language) =>
        File.ReadAllText(Path.Combine(Root, FileName(language))).ReplaceLineEndings("\n");

    /// <summary>Without the language bar in the first line and without the part for developers.</summary>
    private static string TeacherPart(string language)
    {
        var text = Text(language);
        var end = text.IndexOf(Marker, StringComparison.Ordinal);
        Assert.True(end > 0, $"{FileName(language)} has no marker {Marker}");
        return text[(text.IndexOf('\n') + 1)..end];
    }

    private static List<int> HeadingLevels(string text) =>
        [
            .. text.Split('\n')
                .Where(line => Heading().IsMatch(line))
                .Select(line => line.TakeWhile(c => c == '#').Count()),
        ];

    private static List<string> Links(string text) =>
        [.. Link().Matches(text).Select(m => m.Groups[1].Value)];

    private static List<string> Images(string text) =>
        [
            .. MarkdownImage().Matches(text).Select(m => m.Groups[1].Value),
            .. HtmlImage().Matches(text).Select(m => m.Groups[1].Value),
        ];

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (
            directory is not null
            && !File.Exists(Path.Combine(directory.FullName, "ArtGrader.slnx"))
        )
        {
            directory = directory.Parent;
        }
        return directory?.FullName
            ?? throw new InvalidOperationException("Repository root not found.");
    }

    [GeneratedRegex("^#{1,6} ")]
    private static partial Regex Heading();

    [GeneratedRegex(@"(?<!!)\[[^\]]*\]\(([^)]+)\)")]
    private static partial Regex Link();

    [GeneratedRegex(@"!\[[^\]]*\]\(([^)]+)\)")]
    private static partial Regex MarkdownImage();

    [GeneratedRegex(
        """
        <img src="([^"]+)"
        """
    )]
    private static partial Regex HtmlImage();
}
