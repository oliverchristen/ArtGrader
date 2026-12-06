using SkiaSharp;

namespace ArtGrader.Web.Export.Pdf;

/// <summary>
/// One sheet: a header on top and a footer at the bottom of every page, and between them content items one below the
/// other. When the items do not fit on one page, the sheet goes on to the next page; a table breaks between its rows.
/// </summary>
internal sealed class Sheet
{
    private readonly List<object> items = [];

    public Element Header { get; private set; } = new Empty();

    public Element Footer { get; private set; } = new Empty();

    public Slot HeaderSlot() => new(e => Header = e);

    public Slot FooterSlot() => new(e => Footer = e);

    public Slot Item()
    {
        var index = items.Count;
        items.Add(new Empty());
        return new Slot(e => items[index] = e);
    }

    public void Item(Table table) => items.Add(table);

    internal IReadOnlyList<object> Items => items;
}

internal static class PdfDocument
{
    /// <summary>A4, in points.</summary>
    private const float PageWidth = 595.4f;
    private const float PageHeight = 842f;

    public static byte[] Generate(
        IEnumerable<Sheet> sheets,
        float margin,
        float contentTop,
        float spacing
    )
    {
        var list = sheets.ToList();
        using var fonts = FontUse.Begin();
        var recorder = new Recorder();
        foreach (var sheet in list)
        {
            new SheetWriter(recorder, sheet, margin, contentTop, spacing).Write();
        }
        fonts.MakeSubsets();

        using var output = new MemoryStream();
        using (
            var document = SKDocument.CreatePdf(
                output,
                new SKDocumentPdfMetadata { Creator = "ArtGrader", Producer = "ArtGrader" }
            )
        )
        {
            var pages = new PdfPages(document);
            foreach (var sheet in list)
            {
                new SheetWriter(pages, sheet, margin, contentTop, spacing).Write();
            }
            document.Close();
        }
        return output.ToArray();
    }

    private interface IPages
    {
        SKCanvas BeginPage();

        void EndPage();
    }

    private sealed class PdfPages(SKDocument document) : IPages
    {
        public SKCanvas BeginPage() => document.BeginPage(PageWidth, PageHeight);

        public void EndPage() => document.EndPage();
    }

    /// <summary>The first pass, which only finds out which glyphs the document uses.</summary>
    private sealed class Recorder : IPages
    {
        private readonly SKPictureRecorder recorder = new();

        public SKCanvas BeginPage() =>
            recorder.BeginRecording(new SKRect(0, 0, PageWidth, PageHeight));

        public void EndPage() => recorder.EndRecording().Dispose();
    }

    private sealed class SheetWriter(
        IPages document,
        Sheet sheet,
        float margin,
        float contentTop,
        float spacing
    )
    {
        private readonly float width = PageWidth - 2 * margin;
        private SKCanvas? canvas;
        private float y;
        private float bottom;
        private bool pageEmpty;

        public void Write()
        {
            NewPage();
            foreach (var item in sheet.Items)
            {
                if (item is Table table)
                {
                    WriteTable(table);
                }
                else
                {
                    Place((Element)item, keepWith: 0);
                }
            }
            document.EndPage();
        }

        private void WriteTable(Table table)
        {
            var header = table.Header;
            var rows = table.Body.ToList();
            var headerHeight = header is null ? 0 : Height(header);
            var first = rows.Count > 0 ? Height(rows[0]) : 0;
            Place(header ?? new Empty(), keepWith: first);
            foreach (var row in rows)
            {
                var height = Height(row);
                if (y + height > bottom + 0.01f)
                {
                    document.EndPage();
                    NewPage();
                    if (header is not null)
                    {
                        Draw(header, headerHeight);
                    }
                }
                Draw(row, height);
            }
        }

        /// <summary>Places an item after a gap, on a new page if it does not fit, together with the next part.</summary>
        private void Place(Element element, float keepWith)
        {
            var height = Height(element);
            var gap = pageEmpty ? 0 : spacing;
            if (!pageEmpty && y + gap + height + keepWith > bottom + 0.01f)
            {
                document.EndPage();
                NewPage();
                gap = 0;
            }
            y += gap;
            Draw(element, height);
        }

        private void Draw(Element element, float height)
        {
            element.Draw(canvas!, new SKRect(margin, y, margin + width, y + height));
            y += height;
            pageEmpty = false;
        }

        private float Height(Element element) =>
            element.Measure(new SKSize(width, float.PositiveInfinity)).Height;

        private void NewPage()
        {
            canvas = document.BeginPage();
            var headerHeight = Height(sheet.Header);
            var footerHeight = Height(sheet.Footer);
            sheet.Header.Draw(
                canvas,
                new SKRect(margin, margin, margin + width, margin + headerHeight)
            );
            bottom = PageHeight - margin - footerHeight;
            sheet.Footer.Draw(
                canvas,
                new SKRect(margin, bottom, margin + width, bottom + footerHeight)
            );
            y = margin + headerHeight + contentTop;
            pageEmpty = true;
        }
    }
}
