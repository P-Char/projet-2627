using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F5 - The week, drawn, with a filter by mentor, discipline or venue.</summary>
    public partial class CalendarForm : Form
    {
        private readonly Academy _academy;

        public CalendarForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            Theme.Apply(this);
        }

        private void CalendarForm_Load(object sender, EventArgs e)
        {
            try
            {
                FillCategories();   // already triggers FillFilter and FillCalendar
                FillCalendar();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>1st filter: the category.</summary>
        private void FillCategories()
        {
            academyFilterCB.Items.Clear();
            academyFilterCB.Items.Add("Whole academy");   // 0
            academyFilterCB.Items.Add("Mentors");         // 1
            academyFilterCB.Items.Add("Disciplines");     // 2
            academyFilterCB.Items.Add("Venues");          // 3
            academyFilterCB.SelectedIndex = 0;
        }

        /// <summary>2nd filter: the elements of the chosen category.</summary>
        private void FillFilter()
        {
            everythingFilterCB.Items.Clear();

            if (academyFilterCB.SelectedIndex == 1)
            {
                foreach (var mentor in _academy.Mentors.GetAll(""))
                    everythingFilterCB.Items.Add(mentor);
            }
            else if (academyFilterCB.SelectedIndex == 2)
            {
                foreach (var discipline in _academy.Disciplines.GetAll())
                    everythingFilterCB.Items.Add(discipline);
            }
            else if (academyFilterCB.SelectedIndex == 3)
            {
                foreach (var venue in _academy.Venues.GetAll())
                    everythingFilterCB.Items.Add(venue);
            }

            everythingFilterCB.Enabled = everythingFilterCB.Items.Count > 0;   // greyed for "Whole academy"
            if (everythingFilterCB.Items.Count > 0)
                everythingFilterCB.SelectedIndex = 0;
        }

        /// <summary>The sessions that pass the filter, given to the drawn calendar.</summary>
        private void FillCalendar()
        {
            var shown = new List<TrainingView>();
            var plannedCount = 0;
            decimal plannedHours = 0;

            foreach (var view in _academy.Trainings.GetAll(cancelCkBox.Checked))   // sorted by day and time
            {
                if (!Matches(view))
                    continue;
                shown.Add(view);
                if (!view.Training.IsCancelled)
                {
                    plannedCount++;
                    plannedHours += view.Training.DurationHours;
                }
            }

            weekCalendar.Display(shown);
            lblSousSummary.Text = plannedCount + " training session(s) · " + Theme.Hours(plannedHours) + " h this week";
        }

        /// <summary>Does this session match the element chosen in the 2nd filter?</summary>
        private bool Matches(TrainingView view)
        {
            var selected = everythingFilterCB.SelectedItem;

            var mentor = selected as Mentor;
            if (mentor != null)
                return view.Training.MentorId == mentor.Id;

            var discipline = selected as Discipline;
            if (discipline != null)
                return view.Training.DisciplineId == discipline.Id;

            var venue = selected as Venue;
            if (venue != null)
                return view.Training.VenueId == venue.Id;

            return true;   // "Whole academy": everything is shown
        }

        private void academyFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FillFilter();
                FillCalendar();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void everythingFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                FillCalendar();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void cancelCkBox_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                FillCalendar();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }
    }
}
