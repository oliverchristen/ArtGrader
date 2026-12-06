namespace ArtGrader.Web.Services;

/// <summary>
/// The colours of the plain pages outside the app (the page on the phone and the page after quitting), which cannot use
/// app.css. They follow the theme chosen in the app.
/// </summary>
public sealed record PageColors(
    string Background,
    string Card,
    string Ink,
    string InkSoft,
    string Line,
    string Error,
    string First,
    string Second,
    int Radius
)
{
    /// <summary>The colour of small print, such as the line under the brand name.</summary>
    public string InkFaint { get; init; } = InkSoft;

    /// <summary>The colour that marks the main action: the number of the work and the icon of the main button.</summary>
    public string Accent { get; init; } = First;

    /// <summary>The colour of a photo that arrived.</summary>
    public string Done { get; init; } = "#0f9a63";

    /// <summary>The colour of the small bar in front of the line above the heading.</summary>
    public string Mark { get; init; } = First;

    /// <summary>The colours of the pins that hold the photos, in turn.</summary>
    public (string First, string Second, string Third) Pins { get; init; } = (First, Second, First);

    /// <summary>The line under «Grader» in the brand name.</summary>
    public string Underline { get; init; } = First;

    /// <summary>True if the line under the brand name is blurred, like spray paint.</summary>
    public bool SprayedUnderline { get; init; }

    /// <summary>The CSS background image of the page: the texture of the theme, or none.</summary>
    public string Texture { get; init; } = "none";

    /// <summary>More CSS rules of the theme, such as shadows.</summary>
    public string Extra { get; init; } = "";

    public static readonly PageColors Atelier = new(
        "#ffffff",
        "#ffffff",
        "#141414",
        "#55534f",
        "#e4e2dc",
        "#b3261e",
        "#ec3b2c",
        "#1f4fe0",
        10
    )
    {
        InkFaint = "#8d8a84",
        Accent = "#ffc31f",
        Done = "#0f9a63",
        Mark = "#ec3b2c",
        Pins = ("#ec3b2c", "#1f4fe0", "#ffc31f"),
        Underline = "#ec3b2c",
    };

    public static readonly PageColors Spray = new(
        "#c9c7c1",
        "#ecebe7",
        "#0d0d0d",
        "#3d3c39",
        "#b9b6af",
        "#a61f14",
        "#d1301f",
        "#ecebe7",
        3
    )
    {
        InkFaint = "#67645e",
        Accent = "#f4f1e6",
        Done = "#0f9a63",
        Mark = "#0d0d0d",
        Pins = ("#d1301f", "#1f4fe0", "#ffc31f"),
        Underline = "#0d0d0d",
        SprayedUnderline = true,
        Texture =
            "url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='240' height='240'><filter id='n'>"
            + "<feTurbulence type='fractalNoise' baseFrequency='.85' numOctaves='3' stitchTiles='stitch'/>"
            + "<feColorMatrix values='0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 .55 0'/></filter>"
            + "<rect width='100%25' height='100%25' filter='url(%23n)' opacity='.22'/></svg>\")",
        Extra =
            ".sheet { box-shadow: 0 0 0 1px rgba(13,13,13,.12), 0 0 7px rgba(13,13,13,.28); } "
            + "h1, .brand-name { text-shadow: 0 0 1.5px rgba(13,13,13,.45); } .button.primary { box-shadow: 0 0 5px rgba(13,13,13,.35); }",
    };

    public static readonly PageColors Marker = new(
        "#c6c8c7",
        "#f3f4f2",
        "#161616",
        "#3d403f",
        "#b5b8b7",
        "#9c2d23",
        "#f2a487",
        "#6b3fa0",
        12
    )
    {
        InkFaint = "#646867",
        Accent = "#9cc8b2",
        Done = "#237a55",
        Mark = "#f2a487",
        Pins = ("#6b3fa0", "#f2a487", "#9cc8b2"),
        Underline = "#6b3fa0",
        Texture =
            "linear-gradient(105deg, rgba(255,255,255,0) 18%, rgba(255,255,255,.34) 36%, rgba(255,255,255,0) 52%), "
            + "repeating-linear-gradient(0deg, rgba(255,255,255,.08) 0 1px, rgba(0,0,0,.035) 1px 2px, rgba(0,0,0,0) 2px 3px)",
        Extra = ".sheet { box-shadow: 0 14px 26px -20px rgba(0,0,0,.55); }",
    };

    public static readonly PageColors Riso = new(
        "#f3ede2",
        "#fbf8f2",
        "#1b1d3a",
        "#4a4a63",
        "#e3d9c8",
        "#c4174f",
        "#ff48b0",
        "#0078bf",
        6
    )
    {
        InkFaint = "#7c7b8e",
        Accent = "#ff48b0",
        Done = "#00a95c",
        Mark = "#ffe800",
        Pins = ("#ff48b0", "#0078bf", "#ffe800"),
        Underline = "#0078bf",
        Texture =
            "radial-gradient(rgba(27,29,58,.07) 1px, transparent 1.2px), radial-gradient(rgba(255,72,176,.06) 1px, transparent 1.2px)",
        Extra =
            "body { background-size: 7px 7px, 11px 11px; background-position: 0 0, 3px 5px; } "
            + "h1, .brand-name { text-shadow: 2px 2px 0 rgba(255,72,176,.55); } .sheet { box-shadow: 4px 4px 0 rgba(0,120,191,.28); }",
    };

    public static PageColors For(AppTheme theme) =>
        theme switch
        {
            AppTheme.Spray => Spray,
            AppTheme.Marker => Marker,
            AppTheme.Riso => Riso,
            _ => Atelier,
        };

    /// <summary>The colours as CSS variables, for a style block of the page.</summary>
    public string CssVariables() =>
        $":root {{ --bg: {Background}; --card: {Card}; --ink: {Ink}; --ink-soft: {InkSoft}; --ink-faint: {InkFaint}; --line: {Line}; "
        + $"--error: {Error}; --first: {First}; --second: {Second}; --pin1: {Pins.First}; --pin2: {Pins.Second}; --pin3: {Pins.Third}; --accent: {Accent}; --done: {Done}; "
        + $"--mark: {Mark}; --radius: {Radius}px; --texture: {Texture}; --underline: {UnderlineImage()}; }}";

    /// <summary>The wavy line under «Grader», as in app.css.</summary>
    private string UnderlineImage()
    {
        var blur = SprayedUnderline
            ? "<filter id='s'><feGaussianBlur stdDeviation='.4'/></filter>"
            : "";
        var filter = SprayedUnderline ? " filter='url(%23s)'" : "";
        return "url(\"data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 100 8' preserveAspectRatio='none'>"
            + blur
            + $"<path d='M2 5 C 20 1, 35 8, 52 4 S 85 2, 98 5' fill='none' stroke='{Underline.Replace("#", "%23", StringComparison.Ordinal)}' "
            + $"stroke-width='3' stroke-linecap='round'{filter}/></svg>\")";
    }
}
