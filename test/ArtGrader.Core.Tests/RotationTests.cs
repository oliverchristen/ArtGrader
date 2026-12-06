using ArtGrader.Core.Domain;
using ArtGrader.Core.Images;
using SkiaSharp;

namespace ArtGrader.Core.Tests;

public class RotationTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_turned_photo_swaps_width_and_height(bool clockwise)
    {
        using var turned = SKBitmap.Decode(
            ImageCover.Rotate(ImagePreprocessorTests.Image(300, 200), clockwise)
        );

        Assert.Equal((200, 300), (turned.Width, turned.Height));
    }

    [Fact]
    public void A_dark_corner_moves_with_the_turn()
    {
        using var bitmap = new SKBitmap(40, 20);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
            canvas.DrawRect(0, 0, 10, 10, new SKPaint { Color = SKColors.Black });
        }
        using var png = SKImage.FromBitmap(bitmap).Encode(SKEncodedImageFormat.Png, 100);

        using var right = SKBitmap.Decode(ImageCover.Rotate(png.ToArray(), clockwise: true));
        using var left = SKBitmap.Decode(ImageCover.Rotate(png.ToArray(), clockwise: false));

        Assert.True(
            right.GetPixel(right.Width - 3, 2).Red < 80,
            "turned right: the top left corner goes to the top right"
        );
        Assert.True(
            left.GetPixel(2, left.Height - 3).Red < 80,
            "turned left: the top left corner goes to the bottom left"
        );
    }

    [Fact]
    public void A_bar_turns_with_the_photo()
    {
        var bar = new CoverArea
        {
            X = 0.1,
            Y = 0.2,
            Width = 0.3,
            Height = 0.4,
        };

        var right = ImageCover.Rotate(bar, clockwise: true);
        var left = ImageCover.Rotate(bar, clockwise: false);

        Assert.Equal((0.4, 0.1, 0.4, 0.3), Rounded(right));
        Assert.Equal((0.2, 0.6, 0.4, 0.3), Rounded(left));
        Assert.Equal(Rounded(bar), Rounded(ImageCover.Rotate(right, clockwise: false)));
    }

    private static (double, double, double, double) Rounded(CoverArea a) =>
        (Math.Round(a.X, 6), Math.Round(a.Y, 6), Math.Round(a.Width, 6), Math.Round(a.Height, 6));
}
