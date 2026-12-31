using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F5 - La semaine dessinée, avec un filtre par mentor, par discipline ou par lieu.</summary>
    public partial class CalendarForm : Form
    {
        private readonly Academy _academy;

        /// <summary>Reçoit l'Academy du menu principal.</summary>
        public CalendarForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : remplit les filtres, puis dessine la semaine.</summary>
        private void CalendarForm_Load(object sender, EventArgs e)
        {
            try
            {
                FillCategories();   // déclenche déjà FillFilter et FillCalendar
                FillCalendar();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>1er filtre : la catégorie.</summary>
        private void FillCategories()
        {
            academyFilterCB.Items.Clear();
            academyFilterCB.Items.Add("Whole academy");   // 0
            academyFilterCB.Items.Add("Mentors");         // 1
            academyFilterCB.Items.Add("Disciplines");     // 2
            academyFilterCB.Items.Add("Venues");          // 3
            academyFilterCB.SelectedIndex = 0;
        }

        /// <summary>2e filtre : les éléments de la catégorie choisie (des objets, affichés par leur ToString()).</summary>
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

            everythingFilterCB.Enabled = everythingFilterCB.Items.Count > 0;   // grisé pour « Whole academy »
            if (everythingFilterCB.Items.Count > 0)
                everythingFilterCB.SelectedIndex = 0;
        }

        /// <summary>Les entraînements qui passent le filtre sont donnés au calendrier dessiné ; le résumé compte les planifiés.</summary>
        private void FillCalendar()
        {
            var shown = new List<TrainingView>();
            var plannedCount = 0;
            decimal plannedHours = 0;

            foreach (var view in _academy.Trainings.GetAll(cancelCkBox.Checked))   // triés par jour et par heure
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

        /// <summary>
        /// Cet entraînement correspond-il à l'élément choisi dans le 2e filtre ?
        /// On essaie les trois types avec "as" : un seul ne donne pas null.
        /// </summary>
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

            return true;   // « Whole academy » : tout est affiché
        }

        /// <summary>Changement de catégorie : on remplit le 2e filtre, puis on redessine.</summary>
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

        /// <summary>Changement d'élément dans le 2e filtre : on redessine.</summary>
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

        /// <summary>Case « afficher les annulés » : on redessine.</summary>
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
