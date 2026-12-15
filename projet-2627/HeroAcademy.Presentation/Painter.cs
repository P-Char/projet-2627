using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation;

/// <summary>Drawing helpers shared by the drawn controls.</summary>
public static class Painter
{
    /// <summary>A rectangle with rounded corners.</summary>
    public static GraphicsPath RoundedRectangle(RectangleF rect, float radius)
    {
        var diameter = radius * 2;
        if (diameter > rect.Height)
            diameter = rect.Height;
        if (diameter > rect.Width)
            diameter = rect.Width;

        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);                                  // top left
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);                   // top right
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);     // bottom right
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);                   // bottom left
        path.CloseFigure();
        return path;
    }
}
