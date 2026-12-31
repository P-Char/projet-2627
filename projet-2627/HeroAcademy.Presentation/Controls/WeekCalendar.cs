using System.Drawing.Drawing2D;
using System.Drawing.Text;
using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

/// <summary>
/// La semaine dessinée. Les entraînements simultanés sont placés côte à côte (couloirs),
/// et le survol d'une carte affiche ses détails dans une infobulle.
/// </summary>
public class WeekCalendar : Control
{
    private const int Days = 5;
    private const int HourColumnWidth = 52;   // la colonne des heures, à gauche
    private const int HeaderHeight = 34;      // la ligne des jours, en haut

    private List<TrainingView> _trainings = new List<TrainingView>();
    private List<int> _lanes = new List<int>();                    // le couloir de chaque entraînement (même ordre que _trainings)
    private int[] _laneCounts = new int[Days];                     // le nombre de couloirs de chaque jour
    private List<RectangleF> _cards = new List<RectangleF>();      // le rectangle de chaque carte, gardé pour le survol
    private readonly ToolTip _toolTip = new ToolTip();
    private int _hoveredIndex = -1;                                // la carte sous la souris (-1 = aucune)

    /// <summary>DoubleBuffered : pas de scintillement. ResizeRedraw : redessiné quand sa taille change.</summary>
    public WeekCalendar()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
    }

    /// <summary>
    /// Reçoit les entraînements TRIÉS par jour puis par heure de début, calcule les couloirs, puis redessine.
    /// Un entraînement va dans le premier couloir libre ; s'il n'y en a pas, on en crée un nouveau.
    /// </summary>
    public void Display(List<TrainingView> trainings)
    {
        _trainings = trainings;
        _lanes = new List<int>();
        _laneCounts = new int[Days];

        // Pour chaque jour : l'heure de fin du dernier entraînement de chaque couloir
        var laneEnds = new List<TimeOnly>[Days];
        for (var d = 0; d < Days; d++)
            laneEnds[d] = new List<TimeOnly>();

        foreach (var view in trainings)
        {
            var ends = laneEnds[(int)view.Training.WeekDay];

            // Premier couloir libre : son dernier entraînement finit au plus tard quand celui-ci commence
            var lane = 0;
            while (lane < ends.Count && ends[lane] > view.Training.StartTime)
                lane++;

            if (lane == ends.Count)
                ends.Add(view.Training.EndTime);      // aucun couloir libre : on en crée un
            else
                ends[lane] = view.Training.EndTime;   // on réutilise ce couloir

            _lanes.Add(lane);
        }

        for (var d = 0; d < Days; d++)
            _laneCounts[d] = laneEnds[d].Count;

        _hoveredIndex = -1;
        _toolTip.Hide(this);
        Invalidate();
    }

    /// <summary>Dessine la grille, puis une carte par entraînement, à sa place (jour, couloir, heures).</summary>
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;   // texte net

        // La place disponible est partagée : 5 colonnes de jours, 600 minutes en hauteur
        var dayWidth = (Width - HourColumnWidth) / (float)Days;
        var totalMinutes = (float)(Timetable.Closing - Timetable.Opening).TotalMinutes;   // 600
        var minuteHeight = (Height - HeaderHeight) / totalMinutes;

        if (Width <= 0 || Height <= 0)
            return;   // fenêtre réduite : un dégradé de taille 0 lèverait une exception

        // Le ciel nocturne et quelques étoiles pâles, sous la grille
        using (var sky = new LinearGradientBrush(ClientRectangle, Theme.NightSky, Theme.Background, LinearGradientMode.Vertical))
            g.FillRectangle(sky, ClientRectangle);
        Painter.Stars(g, ClientRectangle, Width * Height / 6000, 11);

        DrawGrid(g, dayWidth, minuteHeight);

        _cards = new List<RectangleF>();
        for (var i = 0; i < _trainings.Count; i++)
        {
            var view = _trainings[i];
            var day = (int)view.Training.WeekDay;
            var laneWidth = dayWidth / _laneCounts[day];   // la colonne du jour est partagée entre ses couloirs

            var x = HourColumnWidth + day * dayWidth + _lanes[i] * laneWidth;
            var y = HeaderHeight + (float)(view.Training.StartTime - Timetable.Opening).TotalMinutes * minuteHeight;
            var height = (float)(view.Training.EndTime - view.Training.StartTime).TotalMinutes * minuteHeight;

            var card = new RectangleF(x + 2, y + 2, laneWidth - 4, height - 4);   // 2 px de marge autour
            _cards.Add(card);
            DrawCard(g, view, card);
        }
    }

    /// <summary>Les noms des jours, les lignes verticales, une ligne par demi-heure (plus marquée aux heures pleines).</summary>
    private void DrawGrid(Graphics g, float dayWidth, float minuteHeight)
    {
        using (var hourPen = new Pen(Theme.Border))
        using (var halfHourPen = new Pen(Color.FromArgb(48, Theme.Border)))   // transparente
        using (var dayFont = new Font("Palatino Linotype", 12F, FontStyle.Bold))
        using (var hourFont = new Font("Segoe UI", 8F))
        using (var goldBrush = new SolidBrush(Theme.Gold))
        using (var mutedBrush = new SolidBrush(Theme.Muted))
        using (var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
        {
            for (var d = 0; d < Days; d++)
            {
                var x = HourColumnWidth + d * dayWidth;
                g.DrawString(DisplayNames.Of((WeekDay)d), dayFont, goldBrush, new RectangleF(x, 0, dayWidth, HeaderHeight), center);
                g.DrawLine(hourPen, x, HeaderHeight, x, Height);
            }

            foreach (var hour in Timetable.Hours())
            {
                var y = HeaderHeight + (float)(hour - Timetable.Opening).TotalMinutes * minuteHeight;
                if (hour.Minute == 0)
                {
                    g.DrawLine(hourPen, HourColumnWidth, y, Width, y);
                    g.DrawString(hour.ToString("HH:mm"), hourFont, mutedBrush, 8, y + 2);
                }
                else
                {
                    g.DrawLine(halfHourPen, HourColumnWidth, y, Width, y);
                }
            }
        }
    }

    /// <summary>
    /// Un entraînement : carte arrondie dans la couleur de sa classe ; un annulé est gris avec une bordure pointillée.
    /// Le texte s'adapte à la hauteur : discipline, puis heures, puis lieu et mentor s'il reste de la place.
    /// </summary>
    private static void DrawCard(Graphics g, TrainingView view, RectangleF card)
    {
        var cancelled = view.Training.IsCancelled;
        var color = cancelled ? Theme.Border : Theme.ClassColor(view.HeroClass);

        using (var path = Painter.RoundedRectangle(card, 5))
        {
            using (var brush = new LinearGradientBrush(card, ControlPaint.Light(color, 0.2f), ControlPaint.Dark(color, 0.15f), LinearGradientMode.Vertical))
                g.FillPath(brush, path);
            using (var pen = new Pen(cancelled ? Theme.Muted : ControlPaint.Light(color, 0.6f)))
            {
                if (cancelled)
                    pen.DashStyle = DashStyle.Dot;
                g.DrawPath(pen, path);
            }
        }

        // Une seule ligne par texte, coupée avec « … » si elle est trop longue
        using (var oneLine = new StringFormat { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter })
        using (var titleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
        using (var smallFont = new Font("Segoe UI", 7.5F))
        using (var textBrush = new SolidBrush(cancelled ? Theme.Muted : Theme.Text))
        {
            var left = card.X + 5;
            var width = card.Width - 8;
            g.DrawString(view.DisciplineName, titleFont, textBrush, new RectangleF(left, card.Y + 3, width, 16), oneLine);
            if (card.Height >= 32)
                g.DrawString(view.StartText + " – " + view.EndText, smallFont, textBrush, new RectangleF(left, card.Y + 18, width, 14), oneLine);
            if (card.Height >= 46)
                g.DrawString(view.VenueName + " · " + view.MentorName, smallFont, textBrush, new RectangleF(left, card.Y + 31, width, 14), oneLine);
        }
    }

    /// <summary>Survol : on cherche la carte sous la souris et on affiche ses détails dans l'infobulle.</summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        var index = -1;
        for (var i = 0; i < _cards.Count; i++)
        {
            if (_cards[i].Contains(e.Location))
                index = i;
        }
        if (index == _hoveredIndex)
            return;   // même carte (ou toujours aucune) : l'infobulle reste comme elle est

        _hoveredIndex = index;
        if (index == -1)
        {
            _toolTip.Hide(this);
            return;
        }

        var view = _trainings[index];
        var details = view.DisciplineName + Environment.NewLine
                      + view.DayText + ", " + view.StartText + " – " + view.EndText + Environment.NewLine
                      + "Mentor: " + view.MentorName + Environment.NewLine
                      + "Venue: " + view.VenueName + Environment.NewLine
                      + "Status: " + view.StatusText;
        if (view.Training.IsCancelled)
            details += " (" + view.CancellationReason + ")";

        _toolTip.Show(details, this, e.X + 14, e.Y + 14);
    }

    /// <summary>La souris quitte le calendrier : on cache l'infobulle.</summary>
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoveredIndex = -1;
        _toolTip.Hide(this);
    }

    /// <summary>Libère l'infobulle avec le contrôle.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _toolTip.Dispose();
        base.Dispose(disposing);
    }
}
