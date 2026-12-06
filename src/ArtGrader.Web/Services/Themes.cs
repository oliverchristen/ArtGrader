using MudBlazor;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Web.Services;

public enum AppTheme
{
    /// <summary>Bright primary colours on white paper; the original look.</summary>
    Atelier,

    /// <summary>Black spray lines on grey concrete.</summary>
    Spray,

    /// <summary>Pastel paint markers (violet, salmon, mint, green) on brushed steel.</summary>
    Marker,

    /// <summary>A risograph school print: fluorescent pink and riso blue on grainy paper, slightly out of register.</summary>
    Riso,
}

/// <summary>
/// The looks of ArtGrader. A theme is the value of <c>data-theme</c> on the html element, which swaps the colour variables
/// in app.css, plus the matching MudBlazor palette for its components.
/// </summary>
public static class Themes
{
    private static readonly string[] Sans =
    [
        "DM Sans",
        "Segoe UI",
        "-apple-system",
        "BlinkMacSystemFont",
        "Helvetica Neue",
        "Arial",
        "sans-serif",
    ];

    /// <summary>All themes in the order the settings show them, with name, description and three colours for the preview.</summary>
    public static IReadOnlyList<(
        AppTheme Theme,
        string Name,
        string Description,
        string[] Swatches
    )> All =>
        [
            (
                AppTheme.Atelier,
                T("Atelier"),
                T("Bright colours on white paper."),
                ["#ffffff", "#1f4fe0", "#ffc31f", "#ec3b2c"]
            ),
            (
                AppTheme.Spray,
                T("Spray"),
                T("Black spray lines on grey concrete."),
                ["#c9c7c1", "#0d0d0d", "#ecebe7", "#d1301f"]
            ),
            (
                AppTheme.Marker,
                T("Marker"),
                T("Pastel markers on brushed steel."),
                ["#c6c8c7", "#6b3fa0", "#f2a487", "#9cc8b2", "#2f9a6c"]
            ),
            (
                AppTheme.Riso,
                T("Riso"),
                T(
                    "Fluorescent pink and riso blue on grainy paper, printed a little out of register like a school print."
                ),
                ["#f3ede2", "#ff48b0", "#0078bf", "#ffe800", "#1b1d3a"]
            ),
        ];

    /// <summary>The value of the data-theme attribute.</summary>
    public static string Attribute(AppTheme theme) => theme.ToString().ToLowerInvariant();

    public static MudTheme MudThemeFor(AppTheme theme) =>
        theme switch
        {
            AppTheme.Spray => Spray,
            AppTheme.Marker => Marker,
            AppTheme.Riso => Riso,
            _ => Atelier,
        };

    private static Typography Typography =>
        new()
        {
            Default = new DefaultTypography { FontFamily = Sans },
            H4 = new H4Typography { FontFamily = Sans, FontWeight = "800" },
            H5 = new H5Typography { FontFamily = Sans, FontWeight = "800" },
            H6 = new H6Typography { FontFamily = Sans, FontWeight = "800" },
            Button = new ButtonTypography
            {
                FontFamily = Sans,
                FontWeight = "600",
                TextTransform = "none",
            },
        };

    private static readonly MudTheme Atelier = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#1f4fe0",
            Secondary = "#ec3b2c",
            Tertiary = "#ffc31f",
            Success = "#0f9a63",
            Warning = "#c98a00",
            Error = "#d42a1c",
            Info = "#1f4fe0",
            Background = "#ffffff",
            Surface = "#ffffff",
            TextPrimary = "#141414",
            TextSecondary = "#55534f",
            LinesInputs = "#c4c1b9",
            Divider = "#e4e2dc",
            ActionDefault = "#55534f",
        },
        Typography = Typography,
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "10px" },
    };

    private static readonly MudTheme Spray = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#0d0d0d",
            Secondary = "#d1301f",
            Tertiary = "#8f8c86",
            Success = "#0f8a58",
            Warning = "#b07800",
            Error = "#c4281a",
            Info = "#1f4fe0",
            Background = "#c9c7c1",
            Surface = "#ecebe7",
            TextPrimary = "#0d0d0d",
            TextSecondary = "#3d3c39",
            LinesInputs = "#8f8c86",
            Divider = "#b3b0a9",
            ActionDefault = "#3d3c39",
        },
        Typography = Typography,
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "3px" },
    };

    private static readonly MudTheme Marker = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#6b3fa0",
            Secondary = "#c2453a",
            Tertiary = "#f2a487",
            Success = "#237a55",
            Warning = "#9a5216",
            Error = "#c2453a",
            Info = "#6b3fa0",
            Background = "#c6c8c7",
            Surface = "#f3f4f2",
            TextPrimary = "#161616",
            TextSecondary = "#3d403f",
            LinesInputs = "#9a9e9c",
            Divider = "#d6d8d6",
            ActionDefault = "#3d403f",
        },
        Typography = Typography,
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "12px" },
    };

    private static readonly MudTheme Riso = new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = "#0078bf",
            Secondary = "#d81f7c",
            Tertiary = "#ffe800",
            Success = "#00a95c",
            Warning = "#9a7400",
            Error = "#d6204e",
            Info = "#0078bf",
            Background = "#f3ede2",
            Surface = "#fbf8f2",
            TextPrimary = "#1b1d3a",
            TextSecondary = "#4a4a63",
            LinesInputs = "#b9ae9a",
            Divider = "#e3d9c8",
            ActionDefault = "#4a4a63",
        },
        Typography = Typography,
        LayoutProperties = new LayoutProperties { DefaultBorderRadius = "6px" },
    };
}
