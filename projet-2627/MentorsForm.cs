using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F1 - The mentors: search, list, details with emblem and endurance gauge.</summary>
    public partial class MentorsForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = new mentor

        public MentorsForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            mentorsGrid.AutoGenerateColumns = false;
            gaugeEndurance.Mode = GaugeMode.Endurance;
            FillClasses();
            Theme.Apply(this);
        }

        private void MentorsForm_Load(object sender, EventArgs e)
        {
            Reload(0);
        }

        private void FillClasses()
        {
            classCB.Items.Clear();
            foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass)))
                classCB.Items.Add(DisplayNames.Of(heroClass));
            classCB.SelectedIndex = 0;
        }

        /// <summary>Reads the mentors again (with the search) and selects the one with this id.</summary>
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
                    mentorsGrid.CurrentCell = row.Cells[0];
                    return;
                }
            }

            mentorsGrid.CurrentCell = null;
            ClearForm();
        }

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

        // The class column in the class color, the hours with a dot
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

        private void searchFilter_TextChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        // The emblem and the gauge follow the form while the user types
        private void classCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (classCB.SelectedIndex >= 0)
                emblem.HeroClass = (HeroClass)classCB.SelectedIndex;
        }

        private void LevelNum_ValueChanged(object sender, EventArgs e)
        {
            emblem.Level = (int)LevelNum.Value;
        }

        private void enduranceNum_ValueChanged(object sender, EventArgs e)
        {
            gaugeEndurance.Maximum = enduranceNum.Value;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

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
                Reload(mentor.Id);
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

        /// <summary>A NumericUpDown refuses a value outside Minimum..Maximum: we keep it inside.</summary>
        private static void SetValue(NumericUpDown numeric, decimal value)
        {
            numeric.Value = Math.Max(numeric.Minimum, Math.Min(numeric.Maximum, value));
        }
    }
}
