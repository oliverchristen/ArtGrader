using SkiaSharp;

namespace ArtGrader.Web.Export.Pdf;

/// <summary>
/// The place for one element. Each call wraps what follows, from the outside in: <c>slot.Padding(4).Border(…).Text(…)</c>
/// puts a border inside a padding and the text inside the border.
/// </summary>
internal readonly struct Slot(Action<Element> place)
{
    private Slot Wrap(Wrapper wrapper)
    {
        place(wrapper);
        return new Slot(child => wrapper.Child = child);
    }

    public Slot Padding(float all) => Wrap(new Padding(all, all, all, all));

    public Slot PaddingTop(float value) => Wrap(new Padding(0, value, 0, 0));

    public Slot PaddingBottom(float value) => Wrap(new Padding(0, 0, 0, value));

    public Slot PaddingRight(float value) => Wrap(new Padding(0, 0, value, 0));

    public Slot PaddingVertical(float value) => Wrap(new Padding(0, value, 0, value));

    public Slot PaddingHorizontal(float value) => Wrap(new Padding(value, 0, value, 0));

    public Slot Background(string color, float radius = 0) =>
        Background(color, Corners.All(radius));

    public Slot Background(string color, Corners corners) =>
        Wrap(new Background(SKColor.Parse(color), corners));

    /// <summary>A line around the whole area; with a radius, a rounded frame or, at half the size, a circle.</summary>
    public Slot Border(float width, string color, float radius = 0) =>
        Wrap(new Border(width, width, width, width, SKColor.Parse(color), radius));

    public Slot BorderLeft(float width, string color) =>
        Wrap(new Border(width, 0, 0, 0, SKColor.Parse(color), 0));

    public Slot BorderRight(float width, string color) =>
        Wrap(new Border(0, 0, width, 0, SKColor.Parse(color), 0));

    public Slot BorderBottom(float width, string color) =>
        Wrap(new Border(0, 0, 0, width, SKColor.Parse(color), 0));

    public Slot Width(float value) => Wrap(new Constraint(value, null, null));

    public Slot Height(float value) => Wrap(new Constraint(null, value, null));

    public Slot MaxHeight(float value) => Wrap(new Constraint(null, null, value));

    public Slot AlignCenter() => Wrap(new Align(Horizontal.Center, null));

    public Slot AlignRight() => Wrap(new Align(Horizontal.Right, null));

    public Slot AlignMiddle() => Wrap(new Align(null, Vertical.Middle));

    public Slot AlignBottom() => Wrap(new Align(null, Vertical.Bottom));

    public void Text(string text, TextStyle style) => place(new TextElement(text, style));

    public void Image(SKImage image) => place(new ImageElement(image));

    public void Column(float spacing, Action<ColumnItems> items)
    {
        var column = new Column(spacing);
        items(new ColumnItems(column));
        place(column);
    }

    public void Row(float spacing, Action<RowItems> items)
    {
        var row = new Row(spacing);
        items(new RowItems(row));
        place(row);
    }

    public void Layers(Action<LayerItems> items)
    {
        var layers = new Layers();
        items(new LayerItems(layers));
        place(layers);
    }
}

internal readonly struct ColumnItems(Column column)
{
    public Slot Item()
    {
        var items = column.Items;
        var index = items.Count;
        items.Add(new Empty());
        return new Slot(e => items[index] = e);
    }
}

internal readonly struct RowItems(Row row)
{
    public Slot RelativeItem(float weight = 1) => Add(RowItemKind.Relative, weight);

    public Slot ConstantItem(float width) => Add(RowItemKind.Constant, width);

    public Slot AutoItem() => Add(RowItemKind.Auto, 0);

    private Slot Add(RowItemKind kind, float value)
    {
        var items = row.Items;
        var index = items.Count;
        items.Add((kind, value, new Empty()));
        return new Slot(e => items[index] = (kind, value, e));
    }
}

internal readonly struct LayerItems(Layers layers)
{
    public Slot Layer()
    {
        var items = layers.Items;
        var index = items.Count;
        items.Add(new Empty());
        return new Slot(e => items[index] = e);
    }

    public Slot PrimaryLayer()
    {
        layers.Primary = layers.Items.Count;
        return Layer();
    }
}
