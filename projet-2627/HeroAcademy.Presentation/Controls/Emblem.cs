using System.ComponentModel;
using System.Drawing.Drawing2D;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

/// <summary>L'emblème d'un mentor : un disque de la couleur de sa classe, son symbole, et un badge « Lvl 42 » en dessous.</summary>
public class Emblem : Control
{
    private HeroClass _heroClass;
    private int _level = 1;

    /// <summary>
    /// DoubleBuffered : pas de scintillement. ResizeRedraw : redessiné quand sa taille change.
    /// Fond transparent : le fond de la fenêtre se voit autour du disque.
    /// </summary>
    public Emblem()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;   // le fond de la fenêtre se voit autour du disque
        Size = new Size(90, 100);
    }

    /// <summary>La classe du mentor : donne la couleur du disque et le symbole.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public HeroClass HeroClass
    {
        get { return _heroClass; }
        set { _heroClass = value; Invalidate(); }
    }

    /// <summary>Le niveau affiché dans le badge.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Level
    {
        get { return _level; }
        set { _level = value; Invalidate(); }
    }

    /// <summary>Dessine le disque, le symbole de la classe, puis le badge du niveau.</summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Le disque : la couleur de la classe, plus claire en haut, avec un anneau doré
        var size = Math.Min(Width, Height - 14) - 6;
        var disc = new RectangleF((Width - size) / 2f, 3, size, size);
        var color = Theme.ClassColor(_heroClass);

        // L'aura : trois anneaux de la couleur de la classe, de plus en plus pâles vers l'extérieur
        for (var i = 3; i >= 1; i--)
        {
            using (var aura = new Pen(Color.FromArgb(40 * (4 - i), ControlPaint.Light(color, 0.5f)), i * 2))
                g.DrawEllipse(aura, disc);
        }

        using (var brush = new LinearGradientBrush(disc, ControlPaint.Light(color, 0.3f), ControlPaint.Dark(color, 0.1f), LinearGradientMode.Vertical))
            g.FillEllipse(brush, disc);
        using (var pen = new Pen(Theme.Gold, 3))
            g.DrawEllipse(pen, disc);

        // Le cercle de runes, à l'intérieur de l'anneau doré
        var runeRadius = size / 2f - 7;
        Painter.ArcaneCircle(g, new PointF(disc.X + size / 2f, disc.Y + size / 2f), runeRadius,
                             Color.FromArgb(70, Theme.LightGold), false);

        // Le symbole de la classe, au milieu du disque (taille proportionnelle au disque)
        using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        using (var symbolFont = new Font("Segoe UI Symbol", size / 3.2f))
        using (var textBrush = new SolidBrush(Theme.Text))
            g.DrawString(Theme.ClassSymbol(_heroClass), symbolFont, textBrush, disc, center);

        // Le badge du niveau, par-dessus le bas du disque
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
