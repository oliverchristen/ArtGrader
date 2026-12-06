using SkiaSharp;

namespace ArtGrader.Web.Export.Pdf;

/// <summary>
/// A table with relative column widths. Cells fill the rows from left to right; a cell can span several columns. All
/// cells of a row are as high as the highest one. On a page break the table goes on with its header row.
/// </summary>
internal sealed class Table(params float[] weights)
{
    private readonly List<(Element Content, int Span)> header = [];
    private readonly List<(Element Content, int Span)> body = [];

    public Slot HeaderCell() => Add(header, 1);

    public Slot Cell(int span = 1) => Add(body, span);

    private static Slot Add(List<(Element, int)> cells, int span)
    {
        var index = cells.Count;
        cells.Add((new Empty(), span));
        return new Slot(e => cells[index] = (e, span));
    }

    public Element? Header => header.Count == 0 ? null : Rows(header).Single();

    public IEnumerable<Element> Body => Rows(body);

    private IEnumerable<Element> Rows(List<(Element Content, int Span)> cells)
    {
        var row = new TableRow(weights);
        var column = 0;
        foreach (var (content, span) in cells)
        {
            row.Cells.Add((column, span, content));
            column += span;
            if (column < weights.Length)
            {
                continue;
            }
            yield return row;
            row = new TableRow(weights);
            column = 0;
        }
        if (row.Cells.Count > 0)
        {
            yield return row;
        }
    }

    private sealed class TableRow(float[] weights) : Element
    {
        public List<(int Column, int Span, Element Content)> Cells { get; } = [];

        private (float X, float Width) Place(int column, int span, float width)
        {
            var total = weights.Sum();
            var x = weights.Take(column).Sum() / total * width;
            return (x, weights.Skip(column).Take(span).Sum() / total * width);
        }

        public override SKSize Measure(SKSize available)
        {
            float height = 0;
            foreach (var (column, span, content) in Cells)
            {
                var (_, width) = Place(column, span, available.Width);
                height = Math.Max(
                    height,
                    content.Measure(new SKSize(width, float.PositiveInfinity)).Height
                );
            }
            return new SKSize(available.Width, height);
        }

        public override void Draw(SKCanvas canvas, SKRect area)
        {
            foreach (var (column, span, content) in Cells)
            {
                var (x, width) = Place(column, span, area.Width);
                content.Draw(
                    canvas,
                    new SKRect(area.Left + x, area.Top, area.Left + x + width, area.Bottom)
                );
            }
        }
    }
}
