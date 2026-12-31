using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

/// <summary>Endurance : vert sous 60 %, orange sous 85 %, rouge au-delà. Progress : une barre de mana (violet vers bleu).</summary>
public enum GaugeMode
{
    Endurance,
    Progress
}

/// <summary>Une jauge dessinée : le libellé à gauche, « 10 / 20 h » à droite, une barre arrondie en dessous.</summary>
public class Gauge : Control
{
    private const int TrackHeight = 12;
    private const decimal OrangeRatio = 0.60m;   // F6 : vert sous 60 %
    private const decimal RedRatio = 0.85m;      // F6 : orange sous 85 %, rouge au-delà

    private string _caption = "";
    private decimal _value;
    private decimal _maximum = 1;
    private GaugeMode _mode = GaugeMode.Progress;

    /// <summary>DoubleBuffered : pas de scintillement. ResizeRedraw : redessinée quand sa taille change.</summary>
    public Gauge()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;   // le ciel étoilé se voit derrière
        Size = new Size(385, 44);
        Font = new Font("Segoe UI", 9.5F);
    }

    /// <summary>Le libellé à gauche (nom du mentor, du lieu, de la discipline).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Caption
    {
        get { return _caption; }
        set { _caption = value; Invalidate(); }
    }

    /// <summary>Les heures déjà utilisées.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public decimal Value
    {
        get { return _value; }
        set { _value = value; Invalidate(); }
    }

    /// <summary>Les heures possibles (endurance, 50 h d'ouverture, heures par semaine).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public decimal Maximum
    {
        get { return _maximum; }
        set { _maximum = value; Invalidate(); }
    }

    /// <summary>Le mode de couleur (voir GaugeMode).</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public GaugeMode Mode
    {
        get { return _mode; }
        set { _mode = value; Invalidate(); }
    }

    /// <summary>Dessine le libellé, la quantité, la barre vide, puis la partie remplie.</summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // Le libellé à gauche, la quantité à droite
        using (var textBrush = new SolidBrush(Theme.Text))
            g.DrawString(_caption, Font, textBrush, 0, 0);

        var amount = Theme.Hours(_value) + " / " + Theme.Hours(_maximum) + " h";
        using (var smallFont = new Font("Segoe UI", 8.5F))
        using (var mutedBrush = new SolidBrush(Theme.Muted))
        {
            var size = g.MeasureString(amount, smallFont);   // pour l'aligner à droite
            g.DrawString(amount, smallFont, mutedBrush, Width - size.Width, 2);
        }

        // La barre vide, en bas du contrôle
        var track = new RectangleF(0, Height - TrackHeight - 2, Width - 1, TrackHeight);
        using (var path = Painter.RoundedRectangle(track, TrackHeight / 2f))
        using (var brush = new SolidBrush(Theme.Field))
            g.FillPath(brush, path);

        // La partie remplie (rien du tout pour 0 h)
        if (_value <= 0 || _maximum <= 0)
            return;

        var ratio = Math.Min(_value / _maximum, 1m);                       // jamais plus large que la barre
        var width = Math.Max((float)ratio * track.Width, TrackHeight);     // au moins une petite pastille
        var fill = new RectangleF(track.X, track.Y, width, track.Height);
        using (var path = Painter.RoundedRectangle(fill, TrackHeight / 2f))
        {
            if (_mode == GaugeMode.Progress)
            {
                // Barre de mana : du violet arcanique au bleu, de gauche à droite
                using (var brush = new LinearGradientBrush(fill, Theme.Mage, Theme.Mana, LinearGradientMode.Horizontal))
                    g.FillPath(brush, path);
            }
            else
            {
                var color = FillColor();
                using (var brush = new LinearGradientBrush(fill, ControlPaint.Light(color, 0.4f), color, LinearGradientMode.Vertical))
                    g.FillPath(brush, path);
            }
        }

        // Une étincelle au bout de la barre, comme une goutte de magie
        Painter.Sparkle(g, new PointF(fill.Right - TrackHeight / 2f, fill.Y + fill.Height / 2f), TrackHeight * 0.55f,
                        Color.FromArgb(220, Theme.Starlight));
    }

    /// <summary>La couleur d'une jauge d'endurance selon le pourcentage utilisé.</summary>
    private Color FillColor()
    {
        var ratio = _value / _maximum;
        if (ratio >= RedRatio)
            return Theme.Red;
        if (ratio >= OrangeRatio)
            return Theme.Orange;
        return Theme.Green;
    }
}
