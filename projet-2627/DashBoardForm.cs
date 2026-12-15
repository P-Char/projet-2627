using HeroAcademy.BusinessLogic;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F6 - The guild board. No calculation here: everything comes from DashboardService.</summary>
    public partial class DashBoardForm : Form
    {
        private readonly Academy _academy;

        public DashBoardForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            Theme.Apply(this);
        }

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

        private void Reload()
        {
            lblTitrePrestige.Text = "✦ " + _academy.DashBoardServices.Prestige();

            achievementsPanel.Controls.Clear();
            foreach (var achievement in _academy.DashBoardServices.Achievements())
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

            FillGauges(mentorsPanel, _academy.DashBoardServices.MentorEndurance(), GaugeMode.Endurance);
            FillGauges(venuesPanel, _academy.DashBoardServices.VenueOccupancy(), GaugeMode.Progress);
            FillGauges(disciplinesPanel, _academy.DashBoardServices.IncompleteDisciplines(), GaugeMode.Progress);
        }

        /// <summary>One gauge per measure, one under the other.</summary>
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
