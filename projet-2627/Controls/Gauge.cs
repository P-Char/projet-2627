using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace HeroAcademy.Presentation.Controls;

/// <summary>Endurance: green, orange from 75 %, red above 100 %. Progress: always gold.</summary>
public enum GaugeMode
{
    Endurance,
    Progress
}

/// <summary>A drawn gauge: the caption on the left, "10 / 20 h" on the right, a rounded bar below.</summary>
public class Gauge : Control
{
    private const int TrackHeight = 12;
    private const decimal WarningRatio = 0.75m;   // check this threshold in the assignment

    private string _caption = "";
    private decimal _value;
    private decimal _maximum = 1;
    private GaugeMode _mode = GaugeMode.Progress;

    public Gauge()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(385, 44);
        Font = new Font("Segoe UI", 9.5F);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Caption
    {
        get { return _caption; }
        set { _caption = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Value
    {
        get { return _value; }
        set { _value = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public decimal Maximum
    {
        get { return _maximum; }
        set { _maximum = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public GaugeMode Mode
    {
        get { return _mode; }
        set { _mode = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        // The caption on the left, the amount on the right
        using (var textBrush = new SolidBrush(Theme.Text))
            g.DrawString(_caption, Font, textBrush, 0, 0);

        var amount = Theme.Hours(_value) + " / " + Theme.Hours(_maximum) + " h";
        using (var smallFont = new Font("Segoe UI", 8.5F))
        using (var mutedBrush = new SolidBrush(Theme.Muted))
        {
            var size = g.MeasureString(amount, smallFont);
            g.DrawString(amount, smallFont, mutedBrush, Width - size.Width, 2);
        }

        // The empty track, at the bottom of the control
        var track = new RectangleF(0, Height - TrackHeight - 2, Width - 1, TrackHeight);
        using (var path = Painter.RoundedRectangle(track, TrackHeight / 2f))
        using (var brush = new SolidBrush(Theme.Field))
            g.FillPath(brush, path);

        // The filled part (nothing at all for 0 h)
        if (_value <= 0 || _maximum <= 0)
            return;

        var ratio = Math.Min(_value / _maximum, 1m);                       // never wider than the track
        var width = Math.Max((float)ratio * track.Width, TrackHeight);     // at least a small pill
        var fill = new RectangleF(track.X, track.Y, width, track.Height);
        var color = FillColor();

        using (var path = Painter.RoundedRectangle(fill, TrackHeight / 2f))
        using (var brush = new LinearGradientBrush(fill, ControlPaint.Light(color, 0.4f), color, LinearGradientMode.Vertical))
            g.FillPath(brush, path);
    }

    private Color FillColor()
    {
        if (_mode == GaugeMode.Progress)
            return Theme.Gold;

        var ratio = _value / _maximum;
        if (ratio > 1)
            return Theme.Red;
        if (ratio >= WarningRatio)
            return Theme.Orange;
        return Theme.Green;
    }
}
