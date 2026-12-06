using SkiaSharp;

namespace ArtGrader.Web.Export.Pdf;

/// <summary>
/// A piece of the page. <see cref="Measure"/> returns the size it needs when at most the given space is available;
/// <see cref="Draw"/> draws it into an area at least that large. Units are PDF points (1/72 inch).
/// </summary>
internal abstract class Element
{
    public abstract SKSize Measure(SKSize available);

    public abstract void Draw(SKCanvas canvas, SKRect area);
}

internal sealed class Empty : Element
{
    public override SKSize Measure(SKSize available) => SKSize.Empty;

    public override void Draw(SKCanvas canvas, SKRect area) { }
}

internal abstract class Wrapper : Element
{
    public Element Child { get; set; } = new Empty();
}

internal sealed class Padding(float left, float top, float right, float bottom) : Wrapper
{
    public override SKSize Measure(SKSize available)
    {
        var size = Child.Measure(
            new SKSize(
                Math.Max(0, available.Width - left - right),
                Math.Max(0, available.Height - top - bottom)
            )
        );
        return new SKSize(size.Width + left + right, size.Height + top + bottom);
    }

    public override void Draw(SKCanvas canvas, SKRect area) =>
        Child.Draw(
            canvas,
            new SKRect(
                area.Left + left,
                area.Top + top,
                Math.Max(area.Left + left, area.Right - right),
                Math.Max(area.Top + top, area.Bottom - bottom)
            )
        );
}

/// <summary>The radii of the four corners, clockwise from the top left.</summary>
internal readonly record struct Corners(
    float TopLeft,
    float TopRight,
    float BottomRight,
    float BottomLeft
)
{
    public static Corners All(float radius) => new(radius, radius, radius, radius);

    public bool IsZero => TopLeft == 0 && TopRight == 0 && BottomRight == 0 && BottomLeft == 0;

    public SKRoundRect Shape(SKRect rect)
    {
        var shape = new SKRoundRect();
        shape.SetRectRadii(
            rect,
            [
                new SKPoint(TopLeft, TopLeft),
                new SKPoint(TopRight, TopRight),
                new SKPoint(BottomRight, BottomRight),
                new SKPoint(BottomLeft, BottomLeft),
            ]
        );
        return shape;
    }
}

/// <summary>A filled area behind the child, with rounded corners if asked.</summary>
internal sealed class Background(SKColor color, Corners corners) : Wrapper
{
    public override SKSize Measure(SKSize available) => Child.Measure(available);

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        using var paint = new SKPaint();
        paint.Color = color;
        paint.IsAntialias = true;
        paint.Style = SKPaintStyle.Fill;
        if (corners.IsZero)
        {
            canvas.DrawRect(area, paint);
        }
        else
        {
            using var shape = corners.Shape(area);
            canvas.DrawRoundRect(shape, paint);
        }
        Child.Draw(canvas, area);
    }
}

/// <summary>
/// Lines on the sides of the child, drawn over the child. A border takes no space. A straight line lies on the edge
/// of the area; a rounded frame lies inside it, so that a circle keeps its size. With a radius, all four sides have
/// the same width.
/// </summary>
internal sealed class Border(
    float left,
    float top,
    float right,
    float bottom,
    SKColor color,
    float radius
) : Wrapper
{
    public override SKSize Measure(SKSize available) => Child.Measure(available);

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        Child.Draw(canvas, area);
        if (radius > 0)
        {
            using var stroke = new SKPaint();
            stroke.Color = color;
            stroke.IsAntialias = true;
            stroke.Style = SKPaintStyle.Stroke;
            stroke.StrokeWidth = top;
            var inner = radius - top / 2;
            canvas.DrawRoundRect(SKRect.Inflate(area, -top / 2, -top / 2), inner, inner, stroke);
            return;
        }
        using var paint = new SKPaint();
        paint.Color = color;
        paint.IsAntialias = true;
        paint.Style = SKPaintStyle.Fill;
        if (left > 0)
        {
            canvas.DrawRect(
                new SKRect(
                    area.Left - left / 2,
                    area.Top - top / 2,
                    area.Left + left / 2,
                    area.Bottom + bottom / 2
                ),
                paint
            );
        }
        if (right > 0)
        {
            canvas.DrawRect(
                new SKRect(
                    area.Right - right / 2,
                    area.Top - top / 2,
                    area.Right + right / 2,
                    area.Bottom + bottom / 2
                ),
                paint
            );
        }
        if (top > 0)
        {
            canvas.DrawRect(
                new SKRect(
                    area.Left - left / 2,
                    area.Top - top / 2,
                    area.Right + right / 2,
                    area.Top + top / 2
                ),
                paint
            );
        }
        if (bottom > 0)
        {
            canvas.DrawRect(
                new SKRect(
                    area.Left - left / 2,
                    area.Bottom - bottom / 2,
                    area.Right + right / 2,
                    area.Bottom + bottom / 2
                ),
                paint
            );
        }
    }
}

/// <summary>Limits the size of the child: a fixed width or height, or a maximum height.</summary>
internal sealed class Constraint(float? width, float? height, float? maxHeight) : Wrapper
{
    private float? MaxHeight => height ?? maxHeight;

    public override SKSize Measure(SKSize available)
    {
        var size = Child.Measure(
            new SKSize(
                width ?? available.Width,
                MaxHeight is { } max ? Math.Min(max, available.Height) : available.Height
            )
        );
        return new SKSize(
            width ?? size.Width,
            height ?? (maxHeight is { } m ? Math.Min(m, size.Height) : size.Height)
        );
    }

    public override void Draw(SKCanvas canvas, SKRect area) =>
        Child.Draw(
            canvas,
            new SKRect(
                area.Left,
                area.Top,
                width is { } w ? area.Left + Math.Min(w, area.Width) : area.Right,
                MaxHeight is { } h ? area.Top + Math.Min(h, area.Height) : area.Bottom
            )
        );
}

internal enum Horizontal
{
    Left,
    Center,
    Right,
}

internal enum Vertical
{
    Top,
    Middle,
    Bottom,
}

/// <summary>Gives the child only the size it needs and places it in the area. A text also aligns its lines.</summary>
internal sealed class Align(Horizontal? horizontal, Vertical? vertical) : Wrapper
{
    public override SKSize Measure(SKSize available) => Child.Measure(available);

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        if (horizontal is { } h && Child is TextElement text)
        {
            text.Alignment = h;
        }
        var size = Child.Measure(area.Size);
        var width = horizontal is null ? area.Width : Math.Min(size.Width, area.Width);
        var height = vertical is null ? area.Height : Math.Min(size.Height, area.Height);
        var x = horizontal switch
        {
            Horizontal.Center => area.Left + (area.Width - width) / 2,
            Horizontal.Right => area.Right - width,
            _ => area.Left,
        };
        var y = vertical switch
        {
            Vertical.Middle => area.Top + (area.Height - height) / 2,
            Vertical.Bottom => area.Bottom - height,
            _ => area.Top,
        };
        Child.Draw(canvas, new SKRect(x, y, x + width, y + height));
    }
}

/// <summary>Items one below the other, each as wide as the column.</summary>
internal sealed class Column(float spacing) : Element
{
    public List<Element> Items { get; } = [];

    public override SKSize Measure(SKSize available)
    {
        float width = 0,
            height = 0;
        foreach (
            var size in Items.Select(item =>
                item.Measure(new SKSize(available.Width, float.PositiveInfinity))
            )
        )
        {
            width = Math.Max(width, size.Width);
            height += size.Height;
        }
        return new SKSize(width, height + spacing * Math.Max(0, Items.Count - 1));
    }

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        var y = area.Top;
        foreach (var item in Items)
        {
            var height = item.Measure(new SKSize(area.Width, float.PositiveInfinity)).Height;
            item.Draw(canvas, new SKRect(area.Left, y, area.Right, y + height));
            y += height + spacing;
        }
    }
}

internal enum RowItemKind
{
    Relative,
    Constant,
    Auto,
}

/// <summary>
/// Items side by side. A constant item has a fixed width, an auto item the width its content needs, and the relative
/// items share the rest by their weight. Every item is as high as the row.
/// </summary>
internal sealed class Row(float spacing) : Element
{
    public List<(RowItemKind Kind, float Value, Element Content)> Items { get; } = [];

    private float[] Widths(float total)
    {
        var widths = new float[Items.Count];
        var used = spacing * Math.Max(0, Items.Count - 1);
        for (var i = 0; i < Items.Count; i++)
        {
            widths[i] = Items[i].Kind switch
            {
                RowItemKind.Constant => Items[i].Value,
                RowItemKind.Auto => Items[i]
                    .Content.Measure(new SKSize(float.PositiveInfinity, float.PositiveInfinity))
                    .Width,
                _ => 0,
            };
            used += widths[i];
        }
        var weights = Items.Where(i => i.Kind == RowItemKind.Relative).Sum(i => i.Value);
        var rest = float.IsInfinity(total) ? 0 : Math.Max(0, total - used);
        for (var i = 0; i < Items.Count; i++)
        {
            if (Items[i].Kind == RowItemKind.Relative && weights > 0)
            {
                widths[i] = rest * Items[i].Value / weights;
            }
        }
        return widths;
    }

    public override SKSize Measure(SKSize available)
    {
        var widths = Widths(available.Width);
        float height = 0;
        for (var i = 0; i < Items.Count; i++)
        {
            height = Math.Max(
                height,
                Items[i].Content.Measure(new SKSize(widths[i], available.Height)).Height
            );
        }
        var relative =
            Items.Any(i => i.Kind == RowItemKind.Relative) && !float.IsInfinity(available.Width);
        return new SKSize(
            relative ? available.Width : widths.Sum() + spacing * Math.Max(0, Items.Count - 1),
            height
        );
    }

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        var widths = Widths(area.Width);
        var x = area.Left;
        for (var i = 0; i < Items.Count; i++)
        {
            Items[i].Content.Draw(canvas, new SKRect(x, area.Top, x + widths[i], area.Bottom));
            x += widths[i] + spacing;
        }
    }
}

/// <summary>Elements drawn on top of each other in the same area; the primary layer gives the size.</summary>
internal sealed class Layers : Element
{
    public List<Element> Items { get; } = [];

    public int Primary { get; set; } = -1;

    public override SKSize Measure(SKSize available) =>
        Primary < 0 ? SKSize.Empty : Items[Primary].Measure(available);

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        foreach (var layer in Items)
        {
            layer.Draw(canvas, area);
        }
    }
}

/// <summary>A picture, as large as fits into the area, with its own aspect ratio, at the top left.</summary>
internal sealed class ImageElement(SKImage image) : Element
{
    public override SKSize Measure(SKSize available)
    {
        var scale = Math.Min(available.Width / image.Width, available.Height / image.Height);
        if (float.IsInfinity(scale))
        {
            scale = 1;
        }
        return new SKSize(image.Width * scale, image.Height * scale);
    }

    public override void Draw(SKCanvas canvas, SKRect area)
    {
        var size = Measure(area.Size);
        canvas.DrawImage(
            image,
            new SKRect(area.Left, area.Top, area.Left + size.Width, area.Top + size.Height),
            new SKSamplingOptions(SKCubicResampler.Mitchell)
        );
    }
}
