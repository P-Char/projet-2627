using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F2 - The disciplines: filter by required venue, list, details with the planned hours.</summary>
    public partial class DisciplinesForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = new discipline

        public DisciplinesForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            disciplinesGrid.AutoGenerateColumns = false;
            gaugePlanned.Mode = GaugeMode.Progress;
            FillLists();
            Theme.Apply(this);
        }

        private void DisciplinesForm_Load(object sender, EventArgs e)
        {
            venuesFilterCB.SelectedIndex = 0;   // "(All venues)": its items are in the designer
            Reload(0);
        }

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
                    disciplinesGrid.CurrentCell = row.Cells[0];
                    return;
                }
            }

            disciplinesGrid.CurrentCell = null;
            ClearForm();
        }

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

        // The class column in the class color, the hours with a dot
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

        private void venuesFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        private void hoursNum_ValueChanged(object sender, EventArgs e)
        {
            gaugePlanned.Maximum = hoursNum.Value;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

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
                Reload(discipline.Id);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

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

        private static void SetValue(NumericUpDown numeric, decimal value)
        {
            numeric.Value = Math.Max(numeric.Minimum, Math.Min(numeric.Maximum, value));
        }
    }
}
