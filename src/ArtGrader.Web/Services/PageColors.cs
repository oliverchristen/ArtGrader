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
    int Radius)
{
    public static readonly PageColors Atelier = new("#ffffff", "#ffffff", "#141414", "#55534f", "#eeeeee", "#b3261e", "#ec3b2c", "#1f4fe0", 14);

    public static readonly PageColors Naegeli = new("#c9c7c1", "#ecebe7", "#0d0d0d", "#3d3c39", "#b9b6af", "#a61f14", "#d1301f", "#ecebe7", 3);

    public static readonly PageColors Marker = new("#c6c8c7", "#f3f4f2", "#161616", "#3d403f", "#b5b8b7", "#9c2d23", "#f2a487", "#6b3fa0", 12);

    public static readonly PageColors Riso = new("#f3ede2", "#fbf8f2", "#1b1d3a", "#4a4a63", "#e3d9c8", "#c4174f", "#ff48b0", "#0078bf", 6);

    public static PageColors For(AppTheme theme) => theme switch
    {
        AppTheme.Naegeli => Naegeli,
        AppTheme.Marker => Marker,
        AppTheme.Riso => Riso,
        _ => Atelier,
    };

    /// <summary>The colours as CSS variables, for a style block of the page.</summary>
    public string CssVariables() =>
        $":root {{ --bg: {Background}; --card: {Card}; --ink: {Ink}; --ink-soft: {InkSoft}; --line: {Line}; " +
        $"--error: {Error}; --first: {First}; --second: {Second}; --radius: {Radius}px; }}";
}
