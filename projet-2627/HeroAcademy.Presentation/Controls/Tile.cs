using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

/// <summary>A tile of the main menu: a symbol, a title and a description. The border turns gold under the mouse.</summary>
public class Tile : Control
{
    private string _symbol = "";
    private string _title = "";
    private string _description = "";
    private bool _hover;

    public Tile()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(185, 110);
        Cursor = Cursors.Hand;
    }

    public string Symbol
    {
        get { return _symbol; }
        set { _symbol = value; Invalidate(); }
    }

    public string Title
    {
        get { return _title; }
        set { _title = value; Invalidate(); }
    }

    public string Description
    {
        get { return _description; }
        set { _description = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var card = new RectangleF(1, 1, Width - 3, Height - 3);
        using (var path = Painter.RoundedRectangle(card, 12))
        {
            using (var brush = new LinearGradientBrush(card, Theme.Panel, Theme.Background, LinearGradientMode.Vertical))
                g.FillPath(brush, path);
            using (var pen = new Pen(_hover ? Theme.Gold : Theme.Border, 1.2f))
                g.DrawPath(pen, path);
        }

        using (var center = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
        using (var titleFont = new Font("Palatino Linotype", 13F, FontStyle.Bold))
        using (var descriptionFont = new Font("Segoe UI", 8F))
        using (var goldBrush = new SolidBrush(Theme.Gold))
        using (var textBrush = new SolidBrush(Theme.Text))
        using (var mutedBrush = new SolidBrush(Theme.Muted))
        {
            g.DrawString(_symbol, Theme.SymbolFont, goldBrush, new RectangleF(0, 10, Width, 40), center);
            g.DrawString(_title, titleFont, textBrush, new RectangleF(4, 52, Width - 8, 28), center);
            g.DrawString(_description, descriptionFont, mutedBrush, new RectangleF(4, Height - 26, Width - 8, 18), center);
        }
    }
}
