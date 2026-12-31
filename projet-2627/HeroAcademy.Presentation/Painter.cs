using System.Drawing.Drawing2D;

namespace HeroAcademy.Presentation;

/// <summary>Les aides au dessin partagées par les contrôles dessinés et par le fond des fenêtres.</summary>
public static class Painter
{
    /// <summary>
    /// Un rectangle aux coins arrondis : un GraphicsPath fait de quatre arcs (un par coin).
    /// Le diamètre est limité à la taille du rectangle pour les très petites formes.
    /// </summary>
    public static GraphicsPath RoundedRectangle(RectangleF rect, float radius)
    {
        var diameter = radius * 2;
        if (diameter > rect.Height)
            diameter = rect.Height;
        if (diameter > rect.Width)
            diameter = rect.Width;

        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);                                  // coin haut gauche
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);                   // coin haut droit
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);     // coin bas droit
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);                   // coin bas gauche
        path.CloseFigure();
        return path;
    }

    /// <summary>
    /// Un halo magique autour d'une forme : le même contour tracé plusieurs fois,
    /// de plus en plus large et de plus en plus transparent.
    /// </summary>
    public static void Glow(Graphics g, GraphicsPath path, Color color, int layers)
    {
        for (var i = layers; i >= 1; i--)
        {
            var alpha = 70 / i;   // la couche la plus large est la plus pâle
            using (var pen = new Pen(Color.FromArgb(alpha, color), i * 2.5f))
            {
                pen.LineJoin = LineJoin.Round;
                g.DrawPath(pen, path);
            }
        }
    }

    /// <summary>
    /// Des étoiles semées dans le rectangle. Le Random a une graine fixe :
    /// les étoiles restent à la même place à chaque dessin (pas de scintillement aléatoire).
    /// </summary>
    public static void Stars(Graphics g, Rectangle area, int count, int seed)
    {
        var random = new Random(seed);
        for (var i = 0; i < count; i++)
        {
            var x = area.X + random.Next(area.Width);
            var y = area.Y + random.Next(area.Height);
            var size = random.Next(10) == 0 ? 2.6f : 1.4f;   // une étoile sur dix est plus grosse
            var alpha = 60 + random.Next(150);

            // Une étoile sur quatre est dorée, les autres blanc bleuté
            var color = random.Next(4) == 0 ? Theme.LightGold : Theme.Starlight;
            using (var brush = new SolidBrush(Color.FromArgb(alpha, color)))
                g.FillEllipse(brush, x, y, size, size);
        }
    }

    /// <summary>
    /// Une petite étincelle à quatre branches (✦) : deux losanges fins croisés.
    /// </summary>
    public static void Sparkle(Graphics g, PointF center, float radius, Color color)
    {
        var thin = radius * 0.22f;
        var points = new[]
        {
            new PointF(center.X, center.Y - radius),
            new PointF(center.X + thin, center.Y - thin),
            new PointF(center.X + radius, center.Y),
            new PointF(center.X + thin, center.Y + thin),
            new PointF(center.X, center.Y + radius),
            new PointF(center.X - thin, center.Y + thin),
            new PointF(center.X - radius, center.Y),
            new PointF(center.X - thin, center.Y - thin)
        };
        using (var brush = new SolidBrush(color))
            g.FillPolygon(brush, points);
    }

    /// <summary>
    /// Un cercle arcanique : deux cercles et douze petites marques entre eux, comme des runes.
    /// withStar : ajoute une étoile à six branches (deux triangles) au centre.
    /// Sans étoile pour les petits cercles, sinon le symbole posé dessus devient illisible.
    /// </summary>
    public static void ArcaneCircle(Graphics g, PointF center, float radius, Color color, bool withStar)
    {
        using (var pen = new Pen(color, 1.2f))
        {
            g.DrawEllipse(pen, center.X - radius, center.Y - radius, radius * 2, radius * 2);
            var inner = radius * 0.82f;
            g.DrawEllipse(pen, center.X - inner, center.Y - inner, inner * 2, inner * 2);

            // Les deux triangles de l'hexagramme : un pointe en haut (-90°), l'autre en bas (+90°)
            if (withStar)
            {
                g.DrawPolygon(pen, Polygon(center, inner, 3, -90));
                g.DrawPolygon(pen, Polygon(center, inner, 3, 90));
            }

            // Douze marques « runiques » entre les deux cercles, une tous les 30 degrés
            for (var i = 0; i < 12; i++)
            {
                var angle = Math.PI / 180 * (i * 30);
                var middle = (radius + inner) / 2;
                var x = center.X + (float)(middle * Math.Cos(angle));
                var y = center.Y + (float)(middle * Math.Sin(angle));
                var mark = (radius - inner) * 0.25f;
                if (i % 2 == 0)
                    g.DrawEllipse(pen, x - mark, y - mark, mark * 2, mark * 2);   // un petit rond
                else
                    g.DrawLine(pen, x - mark, y + mark, x + mark, y - mark);      // un petit trait
            }
        }
    }

    /// <summary>Les sommets d'un polygone régulier (3 = triangle), en commençant à l'angle donné en degrés.</summary>
    private static PointF[] Polygon(PointF center, float radius, int sides, double startAngle)
    {
        var points = new PointF[sides];
        for (var i = 0; i < sides; i++)
        {
            var angle = Math.PI / 180 * (startAngle + i * 360.0 / sides);
            points[i] = new PointF(center.X + (float)(radius * Math.Cos(angle)),
                                   center.Y + (float)(radius * Math.Sin(angle)));
        }
        return points;
    }

    /// <summary>
    /// Le fond étoilé des fenêtres, dessiné UNE fois dans une image (Bitmap) :
    /// un dégradé du ciel nocturne vers le fond, une nébuleuse violette, des étoiles,
    /// quelques étincelles dorées et un grand cercle arcanique très pâle dans le coin.
    /// </summary>
    public static Bitmap NightSky(Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height);
        using (var g = Graphics.FromImage(bitmap))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var all = new Rectangle(Point.Empty, size);

            // 1. Le ciel : violet nuit en haut, la couleur du fond en bas
            using (var brush = new LinearGradientBrush(all, Theme.NightSky, Theme.Background, LinearGradientMode.Vertical))
                g.FillRectangle(brush, all);

            // 2. La nébuleuse : une ellipse violette dont le bord devient transparent
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(size.Width * 0.35f, -size.Height * 0.35f, size.Width * 0.9f, size.Height * 0.9f);
                using (var brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(55, Theme.Arcane);
                    brush.SurroundColors = new[] { Color.FromArgb(0, Theme.Arcane) };
                    g.FillPath(brush, path);
                }
            }

            // 3. Les étoiles : environ une par 3000 pixels
            Painter.Stars(g, all, size.Width * size.Height / 3000, 42);

            // 4. Quelques étincelles dorées, toujours aux mêmes endroits (graine fixe)
            var random = new Random(7);
            for (var i = 0; i < 9; i++)
            {
                var center = new PointF(random.Next(size.Width), random.Next(size.Height));
                Sparkle(g, center, 3 + random.Next(4), Color.FromArgb(90 + random.Next(80), Theme.LightGold));
            }

            // 5. Le grand cercle arcanique, très pâle, à moitié sorti en bas à droite
            var radius = Math.Min(size.Width, size.Height) * 0.42f;
            ArcaneCircle(g, new PointF(size.Width - radius * 0.55f, size.Height - radius * 0.45f), radius,
                         Color.FromArgb(28, Theme.Gold), true);
        }
        return bitmap;
    }
}
