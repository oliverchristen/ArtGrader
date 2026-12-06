using ArtGrader.Core.Domain;
using SkiaSharp;
using static ArtGrader.Core.Localization.Texts;

namespace ArtGrader.Core.Images;

public static class ImageCover
{
    public static byte[] Apply(
        byte[] image,
        IReadOnlyCollection<CoverArea> areas,
        CoverArea? crop = null
    )
    {
        if (areas.Count == 0 && crop is null)
        {
            return image;
        }
        using var bitmap = SKBitmap.Decode(image)
            ?? throw new UnsupportedImageException(T("The image is damaged and cannot be read."));
        using (var canvas = new SKCanvas(bitmap))
        using (var paint = new SKPaint())
        {
            paint.Color = SKColors.Black;
            paint.Style = SKPaintStyle.Fill;
            foreach (var area in areas)
            {
                canvas.DrawRect(ToPixels(area, bitmap.Width, bitmap.Height), paint);
            }
        }
        using var snapshot = SKImage.FromBitmap(bitmap);
        var bounds = crop is null
            ? SKRectI.Create(bitmap.Width, bitmap.Height)
            : SKRectI.Round(ToPixels(crop, bitmap.Width, bitmap.Height));
        bounds.Intersect(SKRectI.Create(bitmap.Width, bitmap.Height));
        if (bounds.Width < 1 || bounds.Height < 1)
        {
            bounds = SKRectI.Create(bitmap.Width, bitmap.Height);
        }
        using var cropped = snapshot.Subset(bounds);
        using var encoded = cropped.Encode(SKEncodedImageFormat.Jpeg, 90);
        return encoded.ToArray();
    }

    /// <summary>The photo turned by 90°, to the right (clockwise) or to the left, as JPEG.</summary>
    public static byte[] Rotate(byte[] image, bool clockwise)
    {
        using var source = SKBitmap.Decode(image)
            ?? throw new UnsupportedImageException(T("The image is damaged and cannot be read."));
        using var turned = new SKBitmap(source.Height, source.Width);
        using (var canvas = new SKCanvas(turned))
        {
            canvas.Translate(clockwise ? source.Height : 0, clockwise ? 0 : source.Width);
            canvas.RotateDegrees(clockwise ? 90 : -90);
            using var sourceImage = SKImage.FromBitmap(source);
            canvas.DrawImage(sourceImage, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
        }
        using var snapshot = SKImage.FromBitmap(turned);
        using var encoded = snapshot.Encode(SKEncodedImageFormat.Jpeg, 92);
        return encoded.ToArray();
    }

    /// <summary>A bar or crop, in parts of the width and height, at its place on the turned photo.</summary>
    public static CoverArea Rotate(CoverArea area, bool clockwise) =>
        clockwise
            ? new CoverArea
            {
                X = 1 - (area.Y + area.Height),
                Y = area.X,
                Width = area.Height,
                Height = area.Width,
            }
            : new CoverArea
            {
                X = area.Y,
                Y = 1 - (area.X + area.Width),
                Width = area.Height,
                Height = area.Width,
            };

    public static CoverArea Normalize(double x1, double y1, double x2, double y2)
    {
        var left = Clamp(Math.Min(x1, x2));
        var top = Clamp(Math.Min(y1, y2));
        return new CoverArea
        {
            X = left,
            Y = top,
            Width = Clamp(Math.Max(x1, x2)) - left,
            Height = Clamp(Math.Max(y1, y2)) - top,
        };

        static double Clamp(double v) => Math.Clamp(v, 0, 1);
    }

    private static SKRect ToPixels(CoverArea area, int width, int height)
    {
        var left = (float)Math.Floor(area.X * width);
        var top = (float)Math.Floor(area.Y * height);
        var right = (float)Math.Ceiling((area.X + area.Width) * width);
        var bottom = (float)Math.Ceiling((area.Y + area.Height) * height);
        return new SKRect(left, top, right, bottom);
    }
}
