using System.Collections.Concurrent;
using System.Text;
using SkiaSharp;
using SkiaSharp.HarfBuzz;

namespace ArtGrader.Web.Export.Pdf;

/// <param name="LetterSpacing">Extra space after each character, as a share of the font size.</param>
/// <param name="LineHeight">The height of a line as a multiple of the font size; null for the height the font sets.</param>
internal readonly record struct TextStyle(
    float Size,
    SKColor Color,
    bool Bold = false,
    bool Italic = false,
    float LetterSpacing = 0,
    float? LineHeight = null
);

/// <summary>
/// The sheet is set in Lato (SIL Open Font License, Export/Fonts), built into the app so that the PDF looks the same on
/// every computer. A character that Lato does not have, for example in a name, comes from a system font.
/// </summary>
internal static class Fonts
{
    private static readonly ConcurrentDictionary<SKTypeface, byte[]> Files = new();
    private static readonly SKTypeface Regular = Load("Lato-Regular.ttf");
    private static readonly SKTypeface Bold = Load("Lato-Bold.ttf");
    private static readonly SKTypeface Italic = Load("Lato-Italic.ttf");
    private static readonly SKTypeface BoldItalic = Load("Lato-BoldItalic.ttf");
    private static readonly ConcurrentDictionary<
        (int Codepoint, bool Bold, bool Italic),
        SKTypeface
    > Fallbacks = new();

    private static SKTypeface Load(string name)
    {
        using var stream = typeof(Fonts).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"The font {name} is missing.");
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        var file = bytes.ToArray();
        using var data = SKData.CreateCopy(file);
        var typeface = SKTypeface.FromData(data)
            ?? throw new InvalidOperationException($"The font {name} cannot be read.");
        Files[typeface] = file;
        return typeface;
    }

    /// <summary>The font file of a typeface, to make a subset of it; null for a font in a collection.</summary>
    public static byte[]? File(SKTypeface typeface)
    {
        if (Files.TryGetValue(typeface, out var file))
        {
            return file;
        }
        using var stream = typeface.OpenStream(out var index);
        if (stream is null || index != 0)
        {
            return null;
        }
        var bytes = new byte[stream.Length];
        stream.Read(bytes, bytes.Length);
        return bytes;
    }

    private static SKTypeface Lato(TextStyle style) =>
        (style.Bold, style.Italic) switch
        {
            (true, true) => BoldItalic,
            (true, false) => Bold,
            (false, true) => Italic,
            _ => Regular,
        };

    public static SKFont Font(SKTypeface typeface, float size) =>
        new(typeface, size)
        {
            Subpixel = true,
            LinearMetrics = true,
            Hinting = SKFontHinting.None,
            Edging = SKFontEdging.Antialias,
        };

    /// <summary>The text cut into pieces that each come from one typeface.</summary>
    public static List<(string Text, SKTypeface Typeface)> Runs(string text, TextStyle style)
    {
        var lato = Lato(style);
        using var probe = new SKFont(lato);
        var runs = new List<(string, SKTypeface)>();
        var current = new StringBuilder();
        SKTypeface? typeface = null;
        foreach (var rune in text.EnumerateRunes())
        {
            var face =
                rune.Value < 0x20 || probe.ContainsGlyph(rune.Value)
                    ? lato
                    : Fallback(rune.Value, style);
            if (typeface is not null && face != typeface)
            {
                runs.Add((current.ToString(), typeface));
                current.Clear();
            }
            typeface = face;
            current.Append(rune.ToString());
        }
        if (typeface is not null)
        {
            runs.Add((current.ToString(), typeface));
        }
        return runs;
    }

    private static SKTypeface Fallback(int codepoint, TextStyle style) =>
        Fallbacks.GetOrAdd((codepoint, style.Bold, style.Italic), key =>
            SKFontManager.Default.MatchCharacter(
                null,
                key.Bold ? SKFontStyleWeight.Bold : SKFontStyleWeight.Normal,
                SKFontStyleWidth.Normal,
                key.Italic ? SKFontStyleSlant.Italic : SKFontStyleSlant.Upright,
                null,
                codepoint
            ) ?? Lato(style)
        );

    /// <summary>
    /// The glyphs of a run and where each one starts, shaped by HarfBuzz with the kerning of the font, and the width
    /// of the run.
    /// </summary>
    private static (ushort[] Glyphs, SKPoint[] Positions, float Width) Shape(
        string run,
        SKTypeface typeface,
        TextStyle style
    )
    {
        using var font = Font(typeface, style.Size);
        var result = Shaper(typeface).Shape(run, font);
        var glyphs = result.Codepoints.Select(g => (ushort)g).ToArray();
        var spacing = style.LetterSpacing * style.Size;
        var positions = result.Points.Select((p, i) => new SKPoint(p.X + i * spacing, 0)).ToArray();
        return (glyphs, positions, result.Width + glyphs.Length * spacing);
    }

    [ThreadStatic]
    private static Dictionary<SKTypeface, SKShaper>? _shapers;

    private static SKShaper Shaper(SKTypeface typeface)
    {
        _shapers ??= [];
        if (!_shapers.TryGetValue(typeface, out var shaper))
        {
            _shapers[typeface] = shaper = new SKShaper(typeface);
        }
        return shaper;
    }

    public static float Width(string text, TextStyle style) =>
        Runs(text, style).Sum(run => Shape(run.Text, run.Typeface, style).Width);

    public static void Draw(SKCanvas canvas, string text, float x, float baseline, TextStyle style)
    {
        using var paint = new SKPaint();
        paint.Color = style.Color;
        paint.IsAntialias = true;
        var use = FontUse.Current;
        foreach (var (run, typeface) in Runs(text, style))
        {
            var (glyphs, positions, width) = Shape(run, typeface, style);
            use?.Record(typeface, glyphs);
            using var font = Font(use?.ForDrawing(typeface) ?? typeface, style.Size);
            using var builder = new SKTextBlobBuilder();
            builder.AddPositionedRun(glyphs, font, positions);
            using var blob = builder.Build();
            if (blob is not null)
            {
                canvas.DrawText(blob, x, baseline, paint);
            }
            x += width;
        }
    }

    /// <summary>The space a line needs and where its baseline sits, from the top of the line.</summary>
    public static (float Height, float Baseline) Line(TextStyle style)
    {
        using var font = Font(Lato(style), style.Size);
        var metrics = font.Metrics;
        var natural = metrics.Descent - metrics.Ascent + metrics.Leading;
        var height = style.LineHeight is { } factor ? factor * style.Size : natural;
        return (height, (height - natural) / 2 + metrics.Leading / 2 - metrics.Ascent);
    }
}

/// <summary>
/// The glyphs a document uses, per typeface. A first pass over the document records them; the second pass draws with
/// typefaces that contain only those glyphs (see <see cref="FontSubset"/>).
/// </summary>
internal sealed class FontUse : IDisposable
{
    private static readonly AsyncLocal<FontUse?> Active = new();
    private readonly Dictionary<SKTypeface, HashSet<ushort>> glyphs = [];
    private readonly Dictionary<SKTypeface, SKTypeface> subsets = [];
    private FontUse? previous;

    public static FontUse? Current => Active.Value;

    public static FontUse Begin()
    {
        var use = new FontUse { previous = Active.Value };
        Active.Value = use;
        return use;
    }

    public void Record(SKTypeface typeface, ReadOnlySpan<ushort> used)
    {
        if (subsets.Count > 0)
        {
            return;
        }
        if (!glyphs.TryGetValue(typeface, out var set))
        {
            glyphs[typeface] = set = [];
        }
        foreach (var glyph in used)
        {
            set.Add(glyph);
        }
    }

    /// <summary>Ends the first pass: from now on the text is drawn with the subsets.</summary>
    public void MakeSubsets()
    {
        foreach (var (typeface, used) in glyphs)
        {
            if (
                Fonts.File(typeface) is { } file
                && FontSubset.Create(file, used) is { } subset
                && SKTypeface.FromData(SKData.CreateCopy(subset)) is { } small
            )
            {
                subsets[typeface] = small;
            }
        }
    }

    public SKTypeface? ForDrawing(SKTypeface typeface) => subsets.GetValueOrDefault(typeface);

    public void Dispose()
    {
        Active.Value = previous;
        foreach (var subset in subsets.Values)
        {
            subset.Dispose();
        }
    }
}

/// <summary>A text that breaks into lines between words; a line break in the text starts a new line.</summary>
internal sealed class TextElement(string text, TextStyle style) : Element
{
    private (float Width, List<(string Text, float Width)> Lines)? cache;

    public Horizontal Alignment { get; set; } = Horizontal.Left;

    private List<(string Text, float Width)> Lines(float maxWidth)
    {
        if (cache is { } hit && hit.Width.Equals(maxWidth))
        {
            return hit.Lines;
        }
        var lines = new List<(string, float)>();
        foreach (var paragraph in text.Replace("\r\n", "\n").Split('\n'))
        {
            Wrap(paragraph, maxWidth, lines);
        }
        cache = (maxWidth, lines);
        return lines;
    }

    private void Wrap(string paragraph, float maxWidth, List<(string, float)> lines)
    {
        var line = "";
        foreach (var word in paragraph.Split(' '))
        {
            var candidate = line.Length == 0 ? word : line + " " + word;
            if (line.Length == 0 || Fonts.Width(candidate, style) <= maxWidth + 0.01f)
            {
                line = candidate;
            }
            else
            {
                lines.Add((line, Fonts.Width(line, style)));
                line = word;
            }
            while (Fonts.Width(line, style) > maxWidth + 0.01f && line.Length > 1)
            {
                var fits = 1;
                while (
                    fits < line.Length && Fonts.Width(line[..(fits + 1)], style) <= maxWidth + 0.01f
                )
                {
                    fits++;
                }
                lines.Add((line[..fits], Fonts.Width(line[..fits], style)));
                line = line[fits..];
            }
        }
        lines.Add((line, Fonts.Width(line, style)));
    }

    public override SKSize Measure(SKSize available)
    {
        var lines = Lines(available.Width);
        return new SKSize(lines.Max(l => l.Width), lines.Count * Fonts.Line(style).Height);
    }

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        var (height, baseline) = Fonts.Line(style);
        var y = area.Top;
        foreach (var (line, width) in Lines(area.Width))
        {
            var x = Alignment switch
            {
                Horizontal.Center => area.Left + (area.Width - width) / 2,
                Horizontal.Right => area.Right - width,
                _ => area.Left,
            };
            Fonts.Draw(canvas, line, x, y + baseline, style);
            y += height;
        }
    }
}
