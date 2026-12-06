using ArtGrader.Core.Domain;
using ArtGrader.Web.Services;

namespace ArtGrader.Web.Export;

/// <summary>
/// The colours of the assessment sheet, taken from the theme chosen in the app. The sheet is printed, so the paper stays
/// white; text, lines, the AI marks and the levels follow the theme.
/// </summary>
public sealed record PdfColors(
    string Ink,
    string InkSoft,
    string Line,
    string Paper,
    string Accent,
    string Grade,
    string Ai,
    string AiWash,
    string AiInk,
    string Level3,
    string Level2,
    string Level1,
    string Level0
)
{
    /// <summary>The final grade: a calm, deep blue-green. Never red, which on the sheet reads as a warning.</summary>
    private const string CalmGrade = "#1f6b68";

    public static readonly PdfColors Atelier = new(
        "#141414",
        "#55534f",
        "#e4e2dc",
        "#f1f0ec",
        "#ec3b2c",
        CalmGrade,
        "#1f4fe0",
        "#e5ecff",
        "#1236a8",
        "#0f9a63",
        "#8bd067",
        "#ffc31f",
        "#ec3b2c"
    );

    public static readonly PdfColors Spray = new(
        "#0d0d0d",
        "#3d3c39",
        "#b3b0a9",
        "#ecebe7",
        "#d1301f",
        CalmGrade,
        "#1f4fe0",
        "#e5ecff",
        "#1236a8",
        "#0f9a63",
        "#8bd067",
        "#ffc31f",
        "#d1301f"
    );

    public static readonly PdfColors Marker = new(
        "#161616",
        "#3d403f",
        "#d6d8d6",
        "#f3f4f2",
        "#c2453a",
        CalmGrade,
        "#6b3fa0",
        "#ece3f7",
        "#4a2780",
        "#2f9a6c",
        "#9cc8b2",
        "#f2a487",
        "#c2453a"
    );

    public static readonly PdfColors Riso = new(
        "#1b1d3a",
        "#4a4a63",
        "#e3d9c8",
        "#f7f1e6",
        "#d81f7c",
        CalmGrade,
        "#0078bf",
        "#dcecf7",
        "#00507f",
        "#00a95c",
        "#8fd6a0",
        "#ffb511",
        "#ff4c65"
    );

    public static PdfColors For(AppTheme theme) =>
        theme switch
        {
            AppTheme.Spray => Spray,
            AppTheme.Marker => Marker,
            AppTheme.Riso => Riso,
            _ => Atelier,
        };

    public string LevelColor(Level level) =>
        level switch
        {
            Level.Exceeded => Level3,
            Level.Met => Level2,
            Level.PartlyMet => Level1,
            _ => Level0,
        };

    /// <summary>The cross on a level: dark on the two light levels, white on the dark ones, as in the app.</summary>
    public string MarkInk(Level level) => level is Level.Met or Level.PartlyMet ? Ink : "#ffffff";
}
