using HeroAcademy.Presentation;
using HeroAcademy.BusinessLogic;
using Microsoft.VisualBasic.Devices;

namespace projet_2627
{
    public partial class MainForm : Form
    {
        private readonly Academy _academy;
        private int _prestige;
        private bool _music = true;
        public MainForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;

            LoadSounds();
            ApplyColors();
            RefreshPrestige();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _prestige = _academy.DashBoardServices.Prestige();
                ShowPrestige();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void LoadSounds()
        {
            Sounds.Load("music", "music.wav");
            Sounds.Volume("music", 250);
            Sounds.Loop("music");
            Sounds.Load("click", "click.wav");
            Sounds.Load("success", "success.wav");
            Sounds.Load("fanfare", "fanfare.wav");
        }

        private void ApplyColors()
        {
            BackColor = Theme.Background;
            lblTitle.ForeColor = Theme.Gold;
            lblPrestige.ForeColor = Theme.Gold;
            lblSubtitle.ForeColor = Theme.Muted;
            btnMusic.ForeColor = Theme.Gold;
            btnMusic.BackColor = Theme.Background;
            btnMusic.FlatAppearance.BorderColor = Theme.Gold;
        }


        private void ShowPrestige()
        {
            lblPrestige.Text = "✦ " + _prestige + " prestige points";
        }

        /// <summary>After each window: recompute the prestige, fanfare if it went up.</summary>
        private void RefreshPrestige()
        {
            try
            {
                var newPrestige = _academy.DashBoardServices.Prestige();
                if (newPrestige > _prestige && _music)
                    Sounds.Play("fanfare");
                _prestige = newPrestige;
                ShowPrestige();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void btnMentors_Click(object sender, EventArgs e)
        {
            using (var window = new MentorsForm(_academy))
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnDisciplines_Click(object sender, EventArgs e)
        {
            using (var window = new DisciplinesForm(_academy))
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnVenues_Click(object sender, EventArgs e)
        {
            using (var window = new VenuesForm(_academy))
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnTraining_Click(object sender, EventArgs e)
        {
            using (var window = new TrainingsForm(_academy))
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            using (var window = new CalendarForm(_academy))
                window.ShowDialog(this);
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            using (var window = new DashBoardForm(_academy))
                window.ShowDialog(this);
        }

        private void btnMentorSchedules_Click(object sender, EventArgs e)
        {
            try
            {
                // Dossier "Exports" à côté de l'application (créé s'il n'existe pas)
                var folder = Path.Combine(AppContext.BaseDirectory, "Exports");
                var count = _academy.Exports.ExportMentorSchedules(folder);

                MessageBox.Show(count + " road maps exported to:" + Environment.NewLine + folder,
                                "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void btnMusic_Click(object sender, EventArgs e)
        {
            _music = !_music;
            if (_music)
                Sounds.Loop("music");
            else
                Sounds.Pause("music");
            btnMusic.Text = _music ? "♪ Music: on" : "♪ Music: off";
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Sounds.CloseAll();
        }
    }
}
