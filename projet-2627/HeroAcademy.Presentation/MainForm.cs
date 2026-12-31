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
            Theme.Apply(this);
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _prestige = _academy.DashBoard.Prestige();
                ShowPrestige();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Chaque son est ouvert une fois sous un petit nom, puis joué avec ce nom. La musique démarre ici.</summary>
        private void LoadSounds()
        {
            Sounds.Load("music", "music.wav");
            Sounds.Volume("music", 250);
            Sounds.Load("click", "click.wav");
            Sounds.Load("success", "success.wav");
            Sounds.Load("fanfare", "fanfare.wav");
            Sounds.StartMusic();
        }

        private void ShowPrestige()
        {
            lblPrestige.Text = "✦ " + _prestige + " prestige points";
        }

        /// <summary>Après chaque fenêtre : recalcule le prestige, et joue la fanfare s'il a augmenté.</summary>
        private void RefreshPrestige()
        {
            try
            {
                var newPrestige = _academy.DashBoard.Prestige();
                if (newPrestige > _prestige)
                    Sounds.Play("fanfare");
                _prestige = newPrestige;
                ShowPrestige();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Ouvre une fenêtre en modal (avec l'Academy), la libère à sa fermeture, puis rafraîchit le prestige.</summary>
        private void OpenWindow(Form window)
        {
            using (window)
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnMentors_Click(object sender, EventArgs e)
        {
            OpenWindow(new MentorsForm(_academy));
        }

        private void btnDisciplines_Click(object sender, EventArgs e)
        {
            OpenWindow(new DisciplinesForm(_academy));
        }

        private void btnVenues_Click(object sender, EventArgs e)
        {
            OpenWindow(new VenuesForm(_academy));
        }

        private void btnTraining_Click(object sender, EventArgs e)
        {
            using (var window = new TrainingsForm(_academy))
                window.ShowDialog(this);
            RefreshPrestige();
        }

        private void btnCalendar_Click(object sender, EventArgs e)
        {
            OpenWindow(new CalendarForm(_academy));
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            OpenWindow(new DashBoardForm(_academy));
        }

        private void btnMentorSchedules_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose the folder for the mentor road maps";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;   // l'utilisateur a annulé : rien à faire

                try
                {
                    var count = _academy.Export.ExportMentorSchedules(dialog.SelectedPath);
                    Sounds.Play("success");
                    MessageBox.Show(count + " road maps exported to:" + Environment.NewLine + dialog.SelectedPath,
                                    "Mentor schedules", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Messages.Error(ex);
                }
            }
        }

        /// <summary>Coupe tous les sons (musique et effets), ou les rétablit, et met à jour le texte du bouton.</summary>
        private void btnMusic_Click(object sender, EventArgs e)
        {
            Sounds.Toggle();
            btnMusic.Text = Sounds.IsMuted ? "♪ Sound: off" : "♪ Sound: on";
        }

        /// <summary>À la fermeture de l'application : on ferme tous les sons ouverts.</summary>
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Sounds.CloseAll();
        }
    }
}
