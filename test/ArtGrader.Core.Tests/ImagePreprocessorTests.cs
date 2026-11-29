using ArtGrader.Core.Images;
using SkiaSharp;

namespace ArtGrader.Core.Tests;

public class ImagePreprocessorTests
{
    public static byte[] Image(int width, int height, SKEncodedImageFormat format = SKEncodedImageFormat.Png)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.White);
        }
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 90);
        return data.ToArray();
    }

    [Fact]
    public async Task Large_image_is_downscaled_to_jpeg_with_max_side()
    {
        var jpeg = await ImagePreprocessor.ToJpegAsync(new MemoryStream(Image(4000, 3000)), ImagePreprocessor.ModelMaxSide, TestContext.Current.CancellationToken);

        using var codec = SKCodec.Create(new MemoryStream(jpeg));
        Assert.Equal(1568, codec.Info.Width);
        Assert.Equal(1176, codec.Info.Height);
        Assert.Equal(SKEncodedImageFormat.Jpeg, codec.EncodedFormat);
    }

    [Fact]
    public async Task Small_image_keeps_its_size()
    {
        var jpeg = await ImagePreprocessor.ToJpegAsync(new MemoryStream(Image(800, 600)), ImagePreprocessor.ModelMaxSide, TestContext.Current.CancellationToken);

        using var codec = SKCodec.Create(new MemoryStream(jpeg));
        Assert.Equal(800, codec.Info.Width);
    }

    [Fact]
    public async Task Phone_photo_held_upright_stays_portrait()
    {
        // Phones store the sensor's landscape pixels and an EXIF tag that says «turn by 90°».
        var photo = WithExifOrientation(Image(400, 300, SKEncodedImageFormat.Jpeg), orientation: 6);

        var jpeg = await ImagePreprocessor.ToJpegAsync(new MemoryStream(photo), ImagePreprocessor.ModelMaxSide, TestContext.Current.CancellationToken);

        using var codec = SKCodec.Create(new MemoryStream(jpeg));
        Assert.Equal(300, codec.Info.Width);
        Assert.Equal(400, codec.Info.Height);
    }

    /// <summary>Puts a minimal EXIF block with only the orientation tag right after the JPEG start marker.</summary>
    private static byte[] WithExifOrientation(byte[] jpeg, ushort orientation)
    {
        byte[] tiff =
        [
            (byte)'I', (byte)'I', 42, 0, 8, 0, 0, 0, // little endian, first IFD at offset 8
            1, 0, // one entry
            0x12, 0x01, 3, 0, 1, 0, 0, 0, (byte)orientation, 0, 0, 0, // tag 0x0112, SHORT, count 1, value
            0, 0, 0, 0, // no next IFD
        ];
        byte[] exif = [.. "Exif\0\0"u8, .. tiff];
        var length = exif.Length + 2;
        return [jpeg[0], jpeg[1], 0xFF, 0xE1, (byte)(length >> 8), (byte)length, .. exif, .. jpeg[2..]];
    }

    [Fact]
    public async Task Heic_is_rejected_with_a_hint()
    {
        var heic = new byte[64];
        "\0\0\0\u0018ftypheic"u8.ToArray().CopyTo(heic, 0);

        var ex = await Assert.ThrowsAsync<UnsupportedImageException>(() => ImagePreprocessor.ToJpegAsync(new MemoryStream(heic), 1568, TestContext.Current.CancellationToken));

        Assert.Contains("HEIC", ex.Message);
    }

    [Fact]
    public async Task Garbage_is_rejected()
    {
        await Assert.ThrowsAsync<UnsupportedImageException>(() => ImagePreprocessor.ToJpegAsync(new MemoryStream([1, 2, 3, 4, 5]), 1568, TestContext.Current.CancellationToken));
    }
}
