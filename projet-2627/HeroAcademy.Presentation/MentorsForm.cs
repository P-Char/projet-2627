using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F1 - Les mentors : recherche, liste, fiche avec emblème et jauge d'endurance.</summary>
    public partial class MentorsForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = nouveau mentor

        /// <summary>Reçoit l'Academy du menu principal, prépare la grille, la jauge et la liste des classes.</summary>
        public MentorsForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            mentorsGrid.AutoGenerateColumns = false;   // on garde les colonnes du Designer
            gaugeEndurance.Mode = GaugeMode.Endurance;
            FillClasses();
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : affiche tous les mentors, aucun sélectionné.</summary>
        private void MentorsForm_Load(object sender, EventArgs e)
        {
            Reload(0);
        }

        /// <summary>Remplit la liste des classes de héros, dans l'ordre de l'énumération.</summary>
        private void FillClasses()
        {
            classCB.Items.Clear();
            foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass)))
                classCB.Items.Add(DisplayNames.Of(heroClass));
            classCB.SelectedIndex = 0;
        }

        /// <summary>Relit les mentors (avec la recherche) et sélectionne celui qui a cet identifiant.</summary>
        private void Reload(int idToSelect)
        {
            try
            {
                mentorsGrid.DataSource = _academy.Mentors.GetAll(searchFilter.Text);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
                return;
            }

            foreach (DataGridViewRow row in mentorsGrid.Rows)
            {
                var mentor = row.DataBoundItem as Mentor;
                if (mentor != null && mentor.Id == idToSelect)
                {
                    mentorsGrid.CurrentCell = row.Cells[0];   // déclenche SelectionChanged
                    return;
                }
            }

            // Pas trouvé (ou 0) : aucune ligne sélectionnée, fiche vide
            mentorsGrid.CurrentCell = null;
            ClearForm();
        }

        /// <summary>Vide la fiche pour saisir un nouveau mentor.</summary>
        private void ClearForm()
        {
            _currentId = 0;
            mentorsGrid.ClearSelection();
            nameBox.Clear();
            nicknameBox.Clear();
            classCB.SelectedIndex = 0;
            SetValue(LevelNum, 1);
            SetValue(enduranceNum, 20);
            gaugeEndurance.Value = 0;
            gaugeEndurance.Maximum = enduranceNum.Value;
        }

        /// <summary>Une ligne est sélectionnée : on copie le mentor dans la fiche et on met la jauge à jour.</summary>
        private void mentorsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (mentorsGrid.SelectedRows.Count == 0)
                return;
            var mentor = mentorsGrid.SelectedRows[0].DataBoundItem as Mentor;
            if (mentor == null)
                return;

            _currentId = mentor.Id;
            nameBox.Text = mentor.Name;
            nicknameBox.Text = mentor.NickName;
            classCB.SelectedIndex = (int)mentor.HeroClass;
            SetValue(LevelNum, mentor.Level);
            SetValue(enduranceNum, mentor.MaxEndurance);

            try
            {
                gaugeEndurance.Value = _academy.Mentors.PlannedHours(mentor.Id);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
            gaugeEndurance.Maximum = mentor.MaxEndurance;
        }

        /// <summary>La colonne Classe dans la couleur de la classe, les heures avec un point.</summary>
        private void mentorsGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var mentor = mentorsGrid.Rows[e.RowIndex].DataBoundItem as Mentor;
            if (mentor == null)
                return;

            if (mentorsGrid.Columns[e.ColumnIndex] == classesMentors)
                e.CellStyle.ForeColor = Theme.ClassTextColor(mentor.HeroClass);
            else if (mentorsGrid.Columns[e.ColumnIndex] == endurancesMentors)
            {
                e.Value = Theme.Hours(mentor.MaxEndurance);
                e.FormattingApplied = true;
            }
        }

        /// <summary>La recherche filtre la liste à chaque lettre tapée, en gardant la sélection si possible.</summary>
        private void searchFilter_TextChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        /// <summary>L'emblème suit la classe choisie pendant la saisie.</summary>
        private void classCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (classCB.SelectedIndex >= 0)
                emblem.HeroClass = (HeroClass)classCB.SelectedIndex;
        }

        /// <summary>L'emblème affiche le niveau saisi.</summary>
        private void LevelNum_ValueChanged(object sender, EventArgs e)
        {
            emblem.Level = (int)LevelNum.Value;
        }

        /// <summary>Le maximum de la jauge suit l'endurance saisie.</summary>
        private void enduranceNum_ValueChanged(object sender, EventArgs e)
        {
            gaugeEndurance.Maximum = enduranceNum.Value;
        }

        /// <summary>Bouton « New » : fiche vide, curseur dans le nom.</summary>
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

        /// <summary>Bouton « Save » : ajoute (identifiant 0) ou modifie le mentor. Les règles sont dans MentorService.</summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            var mentor = new Mentor
            {
                Id = _currentId,
                Name = nameBox.Text,
                NickName = nicknameBox.Text,
                HeroClass = (HeroClass)classCB.SelectedIndex,
                Level = (int)LevelNum.Value,
                MaxEndurance = enduranceNum.Value
            };

            try
            {
                if (_currentId == 0)
                    _academy.Mentors.Add(mentor);
                else
                    _academy.Mentors.Update(mentor);
                Sounds.Play("success");
                Reload(mentor.Id);   // après Add, le dépôt a rempli mentor.Id
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Bouton « Delete » : demande confirmation, puis supprime (R9 vérifiée par le service).</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            if (!Messages.Confirm("Delete the mentor “" + nameBox.Text + "”?"))
                return;

            try
            {
                _academy.Mentors.Delete(_currentId);   // R9
                Reload(0);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Un NumericUpDown refuse une valeur hors de Minimum..Maximum : on la garde dedans.</summary>
        private static void SetValue(NumericUpDown numeric, decimal value)
        {
            numeric.Value = Math.Max(numeric.Minimum, Math.Min(numeric.Maximum, value));
        }
    }
}
