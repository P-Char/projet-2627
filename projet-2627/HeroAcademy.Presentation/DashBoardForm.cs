using HeroAcademy.BusinessLogic;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F6 - Le tableau de la guilde. Aucun calcul ici : tout vient de DashboardService.</summary>
    public partial class DashBoardForm : Form
    {
        private readonly Academy _academy;

        /// <summary>Reçoit l'Academy du menu principal.</summary>
        public DashBoardForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : construit le tableau.</summary>
        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                Reload();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Le prestige, une carte par haut fait, puis les trois colonnes de jauges.</summary>
        private void Reload()
        {
            lblTitrePrestige.Text = "✦ " + _academy.DashBoard.Prestige();

            // Les cartes sont créées par le code : leur nombre vient du service
            achievementsPanel.Controls.Clear();
            foreach (var achievement in _academy.DashBoard.Achievements())
            {
                achievementsPanel.Controls.Add(new AchievementCard
                {
                    Title = achievement.Title,
                    Description = achievement.Description,
                    Unlocked = achievement.Unlocked,
                    Size = new Size(305, 105),
                    Margin = new Padding(0, 0, 20, 0)
                });
            }

            FillGauges(mentorsPanel, _academy.DashBoard.MentorEndurance(), GaugeMode.Endurance);
            FillGauges(venuesPanel, _academy.DashBoard.VenueOccupancy(), GaugeMode.Progress);
            FillGauges(disciplinesPanel, _academy.DashBoard.IncompleteDisciplines(), GaugeMode.Progress);
        }

        /// <summary>Une jauge par mesure, l'une sous l'autre (FlowLayoutPanel vertical).</summary>
        private static void FillGauges(FlowLayoutPanel panel, List<Measure> measures, GaugeMode mode)
        {
            panel.Controls.Clear();
            foreach (var measure in measures)
            {
                panel.Controls.Add(new Gauge
                {
                    Caption = measure.Name,
                    Value = measure.Value,
                    Maximum = measure.Maximum,
                    Mode = mode,
                    Size = new Size(385, 44),
                    Margin = new Padding(0, 0, 0, 20)
                });
            }
        }
    }
}
