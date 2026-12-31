using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

/// <summary>
/// Une tuile du menu principal : un symbole sur un cercle arcanique, un titre et une description.
/// Sous la souris : bordure dorée, halo violet et cercle plus lumineux.
/// </summary>
public class Tile : Control
{
    private string _symbol = "";
    private string _title = "";
    private string _description = "";
    private bool _hover;   // la souris est-elle sur la tuile ?

    /// <summary>
    /// DoubleBuffered : pas de scintillement. ResizeRedraw : redessinée quand sa taille change.
    /// Fond transparent : le ciel étoilé de la fenêtre se voit autour des coins arrondis.
    /// </summary>
    public Tile()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;   // le ciel étoilé se voit autour des coins
        Size = new Size(185, 110);
        Cursor = Cursors.Hand;
    }

    // [DesignerSerializationVisibility(Visible)] : le Designer enregistre la valeur (évite l'erreur WFO1000).
    // Chaque setter appelle Invalidate() : le contrôle sera redessiné avec la nouvelle valeur.

    /// <summary>Le symbole affiché en haut, en or.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Symbol
    {
        get { return _symbol; }
        set { _symbol = value; Invalidate(); }
    }

    /// <summary>Le titre, au centre.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Title
    {
        get { return _title; }
        set { _title = value; Invalidate(); }
    }

    /// <summary>La description, en bas, en texte discret.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Description
    {
        get { return _description; }
        set { _description = value; Invalidate(); }
    }

    /// <summary>La souris entre : bordure dorée.</summary>
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hover = true;
        Invalidate();
    }

    /// <summary>La souris sort : bordure normale.</summary>
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = false;
        Invalidate();
    }

    /// <summary>
    /// Dessine la carte arrondie (dégradé du ciel nocturne vers le panneau), son halo sous la souris,
    /// le cercle arcanique derrière le symbole, puis le symbole, le titre et la description.
    /// </summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;   // bords lisses

        // 7 px de marge : la place du halo autour de la carte
        var card = new RectangleF(7, 7, Width - 15, Height - 15);
        using (var path = Painter.RoundedRectangle(card, 12))
        {
            if (_hover)
                Painter.Glow(g, path, Theme.Arcane, 3);

            using (var brush = new LinearGradientBrush(card, Theme.NightSky, Theme.Panel, LinearGradientMode.Vertical))
                g.FillPath(brush, path);
            using (var pen = new Pen(_hover ? Theme.Gold : Theme.Border, 1.2f))
                g.DrawPath(pen, path);
        }

        // Le cercle arcanique derrière le symbole : pâle au repos, lumineux sous la souris
        var circleCenter = new PointF(Width / 2f, 37);
        Painter.ArcaneCircle(g, circleCenter, 27, Color.FromArgb(_hover ? 170 : 70, Theme.Gold), false);
        Painter.Sparkle(g, new PointF(card.Right - 16, card.Y + 14), 4, Color.FromArgb(_hover ? 230 : 90, Theme.LightGold));

        // Tous les objets de dessin sont libérés par "using"
        using (var center = new StringFormat { Alignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter })
        using (var titleFont = new Font("Palatino Linotype", 13F, FontStyle.Bold))
        using (var descriptionFont = new Font("Segoe UI", 8F))
        using (var goldBrush = new SolidBrush(Theme.Gold))
        using (var textBrush = new SolidBrush(Theme.Text))
        using (var mutedBrush = new SolidBrush(Theme.Muted))
        {
            var symbolArea = new RectangleF(0, 17, Width, 40);

            // La lueur du symbole : le même symbole en violet transparent, décalé de 2 px dans les 4 directions
            using (var glowBrush = new SolidBrush(Color.FromArgb(_hover ? 120 : 60, Theme.Arcane)))
            {
                g.DrawString(_symbol, Theme.SymbolFont, glowBrush, Offset(symbolArea, -2, 0), center);
                g.DrawString(_symbol, Theme.SymbolFont, glowBrush, Offset(symbolArea, 2, 0), center);
                g.DrawString(_symbol, Theme.SymbolFont, glowBrush, Offset(symbolArea, 0, -2), center);
                g.DrawString(_symbol, Theme.SymbolFont, glowBrush, Offset(symbolArea, 0, 2), center);
            }
            g.DrawString(_symbol, Theme.SymbolFont, goldBrush, symbolArea, center);
            g.DrawString(_title, titleFont, textBrush, new RectangleF(10, 66, Width - 20, 28), center);
            g.DrawString(_description, descriptionFont, mutedBrush, new RectangleF(10, Height - 34, Width - 20, 18), center);
        }
    }

    /// <summary>Le même rectangle, déplacé de dx et dy pixels.</summary>
    private static RectangleF Offset(RectangleF rect, float dx, float dy)
    {
        return new RectangleF(rect.X + dx, rect.Y + dy, rect.Width, rect.Height);
    }
}
