using System.Drawing.Drawing2D;
using HeroAcademy.Models;
using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

/// <summary>The emblem of a mentor: a disc in the color of his class, his symbol, and a "Lvl 42" badge below.</summary>
public class Emblem : Control
{
    private HeroClass _heroClass;
    private int _level = 1;

    public Emblem()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(90, 100);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public HeroClass HeroClass
    {
        get { return _heroClass; }
        set { _heroClass = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Level
    {
        get { return _level; }
        set { _level = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // The disc: the class color, lighter at the top, with a gold ring
        var size = Math.Min(Width, Height - 14) - 6;
        var disc = new RectangleF((Width - size) / 2f, 3, size, size);
        var color = Theme.ClassColor(_heroClass);
        using (var brush = new LinearGradientBrush(disc, ControlPaint.Light(color, 0.3f), ControlPaint.Dark(color, 0.1f), LinearGradientMode.Vertical))
            g.FillEllipse(brush, disc);
        using (var pen = new Pen(Theme.Gold, 3))
            g.DrawEllipse(pen, disc);

        // The symbol of the class, in the middle of the disc
        using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        using (var symbolFont = new Font("Segoe UI Symbol", size / 3.2f))
        using (var textBrush = new SolidBrush(Theme.Text))
            g.DrawString(Theme.ClassSymbol(_heroClass), symbolFont, textBrush, disc, center);

        // The level badge, over the bottom of the disc
        var badge = new RectangleF((Width - 60) / 2f, Height - 24, 60, 22);
        using (var path = Painter.RoundedRectangle(badge, 11))
        {
            using (var brush = new SolidBrush(Theme.Background))
                g.FillPath(brush, path);
            using (var pen = new Pen(Theme.Gold, 1.5f))
                g.DrawPath(pen, path);
        }
        using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        using (var goldBrush = new SolidBrush(Theme.LightGold))
            g.DrawString("Lvl " + _level, Theme.BoldFont, goldBrush, badge, center);
    }
}
