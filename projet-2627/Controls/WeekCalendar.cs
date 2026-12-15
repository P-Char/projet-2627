using System.Drawing.Drawing2D;
using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation.Controls;

/// <summary>The week, drawn. Simultaneous training sessions are placed side by side (lanes).</summary>
public class WeekCalendar : Control
{
    private const int Days = 5;
    private const int HourColumnWidth = 52;   // the column of the hours, on the left
    private const int HeaderHeight = 34;      // the row of the days, at the top

    private List<TrainingView> _trainings = new List<TrainingView>();
    private List<int> _lanes = new List<int>();     // the lane of each session (same order as _trainings)
    private int[] _laneCounts = new int[Days];      // the number of lanes of each day

    public WeekCalendar()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
    }

    /// <summary>Receives the sessions SORTED by day then start time, computes the lanes, then redraws.</summary>
    public void Display(List<TrainingView> trainings)
    {
        _trainings = trainings;
        _lanes = new List<int>();
        _laneCounts = new int[Days];

        // For each day: the end time of the last session of each lane
        var laneEnds = new List<TimeOnly>[Days];
        for (var d = 0; d < Days; d++)
            laneEnds[d] = new List<TimeOnly>();

        foreach (var view in trainings)
        {
            var ends = laneEnds[(int)view.Training.WeekDay];

            // first free lane: its last session ends at the latest when this one starts
            var lane = 0;
            while (lane < ends.Count && ends[lane] > view.Training.StartTime)
                lane++;

            if (lane == ends.Count)
                ends.Add(view.Training.EndTime);      // no free lane: create one
            else
                ends[lane] = view.Training.EndTime;   // reuse this lane

            _lanes.Add(lane);
        }

        for (var d = 0; d < Days; d++)
            _laneCounts[d] = laneEnds[d].Count;

        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var dayWidth = (Width - HourColumnWidth) / (float)Days;
        var totalMinutes = (float)(Timetable.Closing - Timetable.Opening).TotalMinutes;   // 600
        var minuteHeight = (Height - HeaderHeight) / totalMinutes;

        DrawGrid(g, dayWidth, minuteHeight);

        for (var i = 0; i < _trainings.Count; i++)
        {
            var view = _trainings[i];
            var day = (int)view.Training.WeekDay;
            var laneWidth = dayWidth / _laneCounts[day];

            var x = HourColumnWidth + day * dayWidth + _lanes[i] * laneWidth;
            var y = HeaderHeight + (float)(view.Training.StartTime - Timetable.Opening).TotalMinutes * minuteHeight;
            var height = (float)(view.Training.EndTime - view.Training.StartTime).TotalMinutes * minuteHeight;

            DrawCard(g, view, new RectangleF(x + 2, y + 2, laneWidth - 4, height - 4));
        }
    }

    // The day names, the vertical lines and one line per hour
    private void DrawGrid(Graphics g, float dayWidth, float minuteHeight)
    {
        using (var linePen = new Pen(Theme.Border))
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
                g.DrawLine(linePen, x, HeaderHeight, x, Height);
            }

            foreach (var hour in Timetable.Hours())
            {
                if (hour.Minute != 0)
                    continue;
                var y = HeaderHeight + (float)(hour - Timetable.Opening).TotalMinutes * minuteHeight;
                g.DrawLine(linePen, HourColumnWidth, y, Width, y);
                g.DrawString(hour.ToString("HH:mm"), hourFont, mutedBrush, 8, y + 2);
            }
        }
    }

    // A session: rounded card in the class color (grey when cancelled), with 3 lines of text
    private static void DrawCard(Graphics g, TrainingView view, RectangleF card)
    {
        var color = view.Training.IsCancelled ? Theme.Border : Theme.ClassColor(view.HeroClass);

        using (var path = Painter.RoundedRectangle(card, 5))
        {
            using (var brush = new LinearGradientBrush(card, ControlPaint.Light(color, 0.2f), ControlPaint.Dark(color, 0.15f), LinearGradientMode.Vertical))
                g.FillPath(brush, path);
            using (var pen = new Pen(ControlPaint.Light(color, 0.6f)))
                g.DrawPath(pen, path);
        }

        using (var oneLine = new StringFormat { FormatFlags = StringFormatFlags.NoWrap, Trimming = StringTrimming.EllipsisCharacter })
        using (var titleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
        using (var smallFont = new Font("Segoe UI", 7.5F))
        using (var textBrush = new SolidBrush(Theme.Text))
        {
            var left = card.X + 5;
            var width = card.Width - 8;
            g.DrawString(view.DisciplineName, titleFont, textBrush, new RectangleF(left, card.Y + 3, width, 16), oneLine);
            if (card.Height >= 32)
                g.DrawString(view.Training.StartTime.ToString("HH:mm") + " – " + view.Training.EndTime.ToString("HH:mm"),
                             smallFont, textBrush, new RectangleF(left, card.Y + 18, width, 14), oneLine);
            if (card.Height >= 46)
                g.DrawString(view.VenueName + " · " + view.MentorName, smallFont, textBrush, new RectangleF(left, card.Y + 31, width, 14), oneLine);
        }
    }
}
