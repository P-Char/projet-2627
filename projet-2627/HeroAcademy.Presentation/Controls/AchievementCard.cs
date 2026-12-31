using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

/// <summary>Un haut fait : carte dorée et étoile pleine s'il est obtenu, carte sombre et étoile vide sinon.</summary>
public class AchievementCard : Control
{
    private string _title = "";
    private string _description = "";
    private bool _unlocked;

    /// <summary>DoubleBuffered : pas de scintillement. ResizeRedraw : redessinée quand sa taille change.</summary>
    public AchievementCard()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(305, 105);
        Font = new Font("Segoe UI", 9F);
    }

    /// <summary>Le nom du haut fait.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Title
    {
        get { return _title; }
        set { _title = value; Invalidate(); }
    }

    /// <summary>La condition pour l'obtenir, écrite sous le titre.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Description
    {
        get { return _description; }
        set { _description = value; Invalidate(); }
    }

    /// <summary>Vrai si le haut fait est obtenu (carte dorée, étoile pleine).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Unlocked
    {
        get { return _unlocked; }
        set { _unlocked = value; Invalidate(); }
    }

    /// <summary>Dessine la carte arrondie, l'étoile, le titre et la description.</summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var card = new RectangleF(1, 1, Width - 3, Height - 3);
        using (var path = Painter.RoundedRectangle(card, 10))
        {
            if (_unlocked)
            {
                // Obtenu : dégradé doré vers le panneau
                using (var brush = new LinearGradientBrush(card, Theme.GoldDark, Theme.Panel, LinearGradientMode.Vertical))
                    g.FillPath(brush, path);
            }
            else
            {
                using (var brush = new SolidBrush(Theme.Panel))
                    g.FillPath(brush, path);
            }

            using (var pen = new Pen(_unlocked ? Theme.Gold : Theme.Border, 1.5f))
                g.DrawPath(pen, path);
        }

        DrawStar(g, new PointF(34, Height / 2f), 13, _unlocked);

        using (var titleFont = new Font(Font, FontStyle.Bold))
        using (var titleBrush = new SolidBrush(_unlocked ? Theme.LightGold : Theme.Text))
            g.DrawString(_title, titleFont, titleBrush, 62, 18);

        using (var mutedBrush = new SolidBrush(Theme.Muted))
            g.DrawString(_description, Font, mutedBrush, new RectangleF(62, 40, Width - 75, Height - 48));
    }

    /// <summary>Une étoile à 5 branches : 10 points, alternativement loin et près du centre.</summary>
    private static void DrawStar(Graphics g, PointF center, float radius, bool filled)
    {
        var points = new PointF[10];
        for (var i = 0; i < 10; i++)
        {
            var distance = i % 2 == 0 ? radius : radius * 0.45f;   // pointe ou creux
            var angle = Math.PI / 180 * (-90 + i * 36);            // commence en haut, un point tous les 36 degrés
            points[i] = new PointF(center.X + (float)(distance * Math.Cos(angle)),
                                   center.Y + (float)(distance * Math.Sin(angle)));
        }

        if (filled)
        {
            using (var brush = new SolidBrush(Theme.Gold))
                g.FillPolygon(brush, points);
        }
        else
        {
            using (var pen = new Pen(Theme.Muted, 1.5f))
                g.DrawPolygon(pen, points);
        }
    }
}
