using System.Buffers.Binary;

namespace ArtGrader.Web.Export.Pdf;

/// <summary>
/// Makes a TrueType font smaller for embedding in a PDF: it keeps only the outlines of the glyphs that the document
/// uses. The glyph numbers stay the same; the other glyphs become empty. The tables for advanced typography (GSUB,
/// GPOS, …) and the glyph names are left out, because a PDF needs neither. The PDF writer of SkiaSharp embeds the whole
/// font file, so without this a one-page sheet carries more than 1 MB of fonts.
/// </summary>
internal static class FontSubset
{
    private static readonly HashSet<string> Dropped =
    [
        "GSUB",
        "GPOS",
        "GDEF",
        "JSTF",
        "BASE",
        "MATH",
        "kern",
        "DSIG",
        "hdmx",
        "LTSH",
        "VDMX",
    ];

    private const ushort MoreComponents = 0x20;
    private const ushort ArgsAreWords = 0x01;
    private const ushort HasScale = 0x08;
    private const ushort HasXYScale = 0x40;
    private const ushort HasTwoByTwo = 0x80;

    /// <summary>The font with only the given glyphs, or null if it is not a single TrueType font with outlines.</summary>
    public static byte[]? Create(byte[] font, IEnumerable<ushort> glyphs)
    {
        var tables = ReadTables(font);
        if (
            tables is null
            || !tables.TryGetValue("head", out var head)
            || !tables.TryGetValue("maxp", out var maxp)
            || !tables.TryGetValue("loca", out var loca)
            || !tables.TryGetValue("glyf", out var glyf)
        )
        {
            return null;
        }
        var longOffsets = BinaryPrimitives.ReadInt16BigEndian(head.AsSpan(50)) == 1;
        var count = BinaryPrimitives.ReadUInt16BigEndian(maxp.AsSpan(4));
        uint Offset(int glyph) =>
            longOffsets
                ? BinaryPrimitives.ReadUInt32BigEndian(loca.AsSpan(glyph * 4))
                : BinaryPrimitives.ReadUInt16BigEndian(loca.AsSpan(glyph * 2)) * 2u;

        var keep = new HashSet<ushort> { 0 };
        var pending = new Stack<ushort>(glyphs.Where(g => g < count));
        while (pending.TryPop(out var glyph))
        {
            if (!keep.Add(glyph) && glyph != 0)
            {
                continue;
            }
            var start = Offset(glyph);
            if (
                Offset(glyph + 1) - start >= 10
                && BinaryPrimitives.ReadInt16BigEndian(glyf.AsSpan((int)start)) < 0
            )
            {
                foreach (var component in Components(glyf, (int)start + 10))
                {
                    if (component < count && !keep.Contains(component))
                    {
                        pending.Push(component);
                    }
                }
            }
        }

        var newGlyf = new MemoryStream();
        var newLoca = new byte[(count + 1) * 4];
        for (var glyph = 0; glyph < count; glyph++)
        {
            BinaryPrimitives.WriteUInt32BigEndian(newLoca.AsSpan(glyph * 4), (uint)newGlyf.Length);
            if (keep.Contains((ushort)glyph))
            {
                var start = (int)Offset(glyph);
                newGlyf.Write(glyf, start, (int)Offset(glyph + 1) - start);
                while (newGlyf.Length % 4 != 0)
                {
                    newGlyf.WriteByte(0);
                }
            }
        }
        BinaryPrimitives.WriteUInt32BigEndian(newLoca.AsSpan(count * 4), (uint)newGlyf.Length);

        var newHead = (byte[])head.Clone();
        BinaryPrimitives.WriteInt16BigEndian(newHead.AsSpan(50), 1);
        BinaryPrimitives.WriteUInt32BigEndian(newHead.AsSpan(8), 0);
        tables["head"] = newHead;
        tables["loca"] = newLoca;
        tables["glyf"] = newGlyf.ToArray();
        if (tables.TryGetValue("post", out var post) && post.Length >= 32)
        {
            // Version 3: no glyph names.
            var newPost = post[..32];
            BinaryPrimitives.WriteUInt32BigEndian(newPost, 0x00030000);
            tables["post"] = newPost;
        }
        foreach (var tag in Dropped)
        {
            tables.Remove(tag);
        }
        return Write(tables);
    }

    private static IEnumerable<ushort> Components(byte[] glyf, int position)
    {
        ushort flags;
        do
        {
            flags = BinaryPrimitives.ReadUInt16BigEndian(glyf.AsSpan(position));
            yield return BinaryPrimitives.ReadUInt16BigEndian(glyf.AsSpan(position + 2));
            position += 4 + ((flags & ArgsAreWords) != 0 ? 4 : 2);
            if ((flags & HasScale) != 0)
            {
                position += 2;
            }
            else if ((flags & HasXYScale) != 0)
            {
                position += 4;
            }
            else if ((flags & HasTwoByTwo) != 0)
            {
                position += 8;
            }
        } while ((flags & MoreComponents) != 0);
    }

    private static Dictionary<string, byte[]>? ReadTables(byte[] font)
    {
        if (font.Length < 12 || BinaryPrimitives.ReadUInt32BigEndian(font) != 0x00010000)
        {
            return null;
        }
        var count = BinaryPrimitives.ReadUInt16BigEndian(font.AsSpan(4));
        var tables = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        for (var i = 0; i < count; i++)
        {
            var record = font.AsSpan(12 + i * 16, 16);
            var tag = System.Text.Encoding.ASCII.GetString(record[..4]);
            var offset = (int)BinaryPrimitives.ReadUInt32BigEndian(record[8..]);
            var length = (int)BinaryPrimitives.ReadUInt32BigEndian(record[12..]);
            tables[tag] = font.AsSpan(offset, length).ToArray();
        }
        return tables;
    }

    private static byte[] Write(Dictionary<string, byte[]> tables)
    {
        var tags = tables.Keys.Order(StringComparer.Ordinal).ToList();
        var power = 1;
        var exponent = 0;
        while (power * 2 <= tags.Count)
        {
            power *= 2;
            exponent++;
        }
        var output = new MemoryStream();
        var header = new byte[12 + tags.Count * 16];
        BinaryPrimitives.WriteUInt32BigEndian(header, 0x00010000);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(4), (ushort)tags.Count);
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(6), (ushort)(power * 16));
        BinaryPrimitives.WriteUInt16BigEndian(header.AsSpan(8), (ushort)exponent);
        BinaryPrimitives.WriteUInt16BigEndian(
            header.AsSpan(10),
            (ushort)((tags.Count - power) * 16)
        );
        output.Write(header);
        var headOffset = 0;
        for (var i = 0; i < tags.Count; i++)
        {
            var data = tables[tags[i]];
            var record = header.AsSpan(12 + i * 16, 16);
            System.Text.Encoding.ASCII.GetBytes(tags[i], record);
            BinaryPrimitives.WriteUInt32BigEndian(record[4..], Checksum(data));
            BinaryPrimitives.WriteUInt32BigEndian(record[8..], (uint)output.Length);
            BinaryPrimitives.WriteUInt32BigEndian(record[12..], (uint)data.Length);
            if (tags[i] == "head")
            {
                headOffset = (int)output.Length;
            }
            output.Write(data);
            while (output.Length % 4 != 0)
            {
                output.WriteByte(0);
            }
        }
        var font = output.ToArray();
        header.CopyTo(font, 0);
        BinaryPrimitives.WriteUInt32BigEndian(
            font.AsSpan(headOffset + 8),
            0xB1B0AFBA - Checksum(font)
        );
        return font;
    }

    private static uint Checksum(byte[] data)
    {
        uint sum = 0;
        for (var i = 0; i < data.Length; i += 4)
        {
            uint word = 0;
            for (var j = 0; j < 4; j++)
            {
                word = (word << 8) | (i + j < data.Length ? data[i + j] : 0u);
            }
            sum += word;
        }
        return sum;
    }
}
