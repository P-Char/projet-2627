using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation.Controls;

/// <summary>An achievement: gold card and full star when unlocked, dark card and empty star otherwise.</summary>
public class AchievementCard : Control
{
    private string _title = "";
    private string _description = "";
    private bool _unlocked;

    public AchievementCard()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        Size = new Size(305, 105);
        Font = new Font("Segoe UI", 9F);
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

    public bool Unlocked
    {
        get { return _unlocked; }
        set { _unlocked = value; Invalidate(); }
    }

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

    /// <summary>A 5-pointed star: 10 points, alternately far from and close to the center.</summary>
    private static void DrawStar(Graphics g, PointF center, float radius, bool filled)
    {
        var points = new PointF[10];
        for (var i = 0; i < 10; i++)
        {
            var distance = i % 2 == 0 ? radius : radius * 0.45f;
            var angle = Math.PI / 180 * (-90 + i * 36);   // starts at the top, one point every 36 degrees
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
