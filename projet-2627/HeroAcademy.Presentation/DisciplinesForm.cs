using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F2 - Les disciplines : filtre par lieu requis, liste, fiche avec les heures planifiées.</summary>
    public partial class DisciplinesForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = nouvelle discipline

        /// <summary>Reçoit l'Academy du menu principal, prépare la grille, la jauge et les listes déroulantes.</summary>
        public DisciplinesForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            disciplinesGrid.AutoGenerateColumns = false;   // on garde les colonnes du Designer
            gaugePlanned.Mode = GaugeMode.Progress;
            FillLists();
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : filtre sur « tous les lieux », puis affiche la liste.</summary>
        private void DisciplinesForm_Load(object sender, EventArgs e)
        {
            venuesFilterCB.SelectedIndex = 0;   // "(All venues)" : ses éléments sont dans le Designer
            Reload(0);
        }

        /// <summary>Remplit les listes des classes et des types de lieu, dans l'ordre des énumérations.</summary>
        private void FillLists()
        {
            classCB.Items.Clear();
            foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass)))
                classCB.Items.Add(DisplayNames.Of(heroClass));

            requiredVenueCB.Items.Clear();
            foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
                requiredVenueCB.Items.Add(DisplayNames.Of(type));

            classCB.SelectedIndex = 0;
            requiredVenueCB.SelectedIndex = 0;
        }

        /// <summary>
        /// Relit les disciplines (avec le filtre) et sélectionne celle qui a cet identifiant.
        /// Index 0 du filtre = toutes ; index n = le type de lieu n - 1.
        /// </summary>
        private void Reload(int idToSelect)
        {
            try
            {
                if (venuesFilterCB.SelectedIndex <= 0)
                    disciplinesGrid.DataSource = _academy.Disciplines.GetAll();
                else
                    disciplinesGrid.DataSource = _academy.Disciplines.GetAll((VenueType)(venuesFilterCB.SelectedIndex - 1));
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
                return;
            }

            foreach (DataGridViewRow row in disciplinesGrid.Rows)
            {
                var discipline = row.DataBoundItem as Discipline;
                if (discipline != null && discipline.Id == idToSelect)
                {
                    disciplinesGrid.CurrentCell = row.Cells[0];   // déclenche SelectionChanged
                    return;
                }
            }

            // Pas trouvée (ou 0) : aucune ligne sélectionnée, fiche vide
            disciplinesGrid.CurrentCell = null;
            ClearForm();
        }

        /// <summary>Vide la fiche pour saisir une nouvelle discipline.</summary>
        private void ClearForm()
        {
            _currentId = 0;
            disciplinesGrid.ClearSelection();
            nameBox.Clear();
            classCB.SelectedIndex = 0;
            requiredVenueCB.SelectedIndex = 0;
            SetValue(apprenticeNum, 10);
            SetValue(hoursNum, 2);
            gaugePlanned.Value = 0;
            gaugePlanned.Maximum = hoursNum.Value;
        }

        /// <summary>Une ligne est sélectionnée : on copie la discipline dans la fiche et on met la jauge à jour.</summary>
        private void disciplinesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (disciplinesGrid.SelectedRows.Count == 0)
                return;
            var discipline = disciplinesGrid.SelectedRows[0].DataBoundItem as Discipline;
            if (discipline == null)
                return;

            _currentId = discipline.Id;
            nameBox.Text = discipline.Name;
            classCB.SelectedIndex = (int)discipline.HeroClass;
            requiredVenueCB.SelectedIndex = (int)discipline.RequiredVenue;
            SetValue(apprenticeNum, discipline.Apprentices);
            SetValue(hoursNum, discipline.HoursPerWeek);

            try
            {
                gaugePlanned.Value = _academy.Disciplines.PlannedHours(discipline.Id);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
            gaugePlanned.Maximum = discipline.HoursPerWeek;
        }

        /// <summary>La colonne Classe dans la couleur de la classe, les heures avec un point.</summary>
        private void disciplinesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var discipline = disciplinesGrid.Rows[e.RowIndex].DataBoundItem as Discipline;
            if (discipline == null)
                return;

            if (disciplinesGrid.Columns[e.ColumnIndex] == classesDisciplines)
                e.CellStyle.ForeColor = Theme.ClassTextColor(discipline.HeroClass);
            else if (disciplinesGrid.Columns[e.ColumnIndex] == hoursDisciplines)
            {
                e.Value = Theme.Hours(discipline.HoursPerWeek);
                e.FormattingApplied = true;
            }
        }

        /// <summary>Changement du filtre : on relit la liste en gardant la sélection si possible.</summary>
        private void venuesFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        /// <summary>Le maximum de la jauge suit les heures par semaine saisies.</summary>
        private void hoursNum_ValueChanged(object sender, EventArgs e)
        {
            gaugePlanned.Maximum = hoursNum.Value;
        }

        /// <summary>Bouton « New » : fiche vide, curseur dans le nom.</summary>
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

        /// <summary>Bouton « Save » : ajoute (identifiant 0) ou modifie la discipline. Les règles sont dans DisciplineService.</summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            var discipline = new Discipline
            {
                Id = _currentId,
                Name = nameBox.Text,
                HeroClass = (HeroClass)classCB.SelectedIndex,
                Apprentices = (int)apprenticeNum.Value,
                RequiredVenue = (VenueType)requiredVenueCB.SelectedIndex,
                HoursPerWeek = hoursNum.Value
            };

            try
            {
                if (_currentId == 0)
                    _academy.Disciplines.Add(discipline);
                else
                    _academy.Disciplines.Update(discipline);
                Sounds.Play("success");
                Reload(discipline.Id);   // après Add, le dépôt a rempli discipline.Id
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
            if (!Messages.Confirm("Delete the discipline “" + nameBox.Text + "”?"))
                return;

            try
            {
                _academy.Disciplines.Delete(_currentId);   // R9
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
