using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation
{
    /// <summary>F4 - The training sessions of the week: filter, list, form, cancellation.</summary>
    public partial class TrainingsForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;          // 0 = new training session
        private bool _currentCancelled;  // is the selected session cancelled?

        public TrainingsForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            trainingGrid.AutoGenerateColumns = false;
            Theme.Apply(this);
        }

        private void TrainingsForm_Load(object sender, EventArgs e)
        {
            try
            {
                FillLists();
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
            Reload(0);
        }

        /// <summary>The drop-down lists contain the OBJECTS (Mentor, Discipline, Venue): they display ToString().</summary>
        private void FillLists()
        {
            disciplineCB.Items.Clear();
            foreach (var discipline in _academy.Disciplines.GetAll())
                disciplineCB.Items.Add(discipline);

            mentorCB.Items.Clear();
            mentorFilterCB.Items.Clear();
            mentorFilterCB.Items.Add("(All mentors)");
            foreach (var mentor in _academy.Mentors.GetAll(""))
            {
                mentorCB.Items.Add(mentor);
                mentorFilterCB.Items.Add(mentor);
            }

            venueCB.Items.Clear();
            foreach (var venue in _academy.Venues.GetAll())
                venueCB.Items.Add(venue);

            dayCB.Items.Clear();
            foreach (WeekDay day in Enum.GetValues(typeof(WeekDay)))
                dayCB.Items.Add(DisplayNames.Of(day));

            startCB.Items.Clear();
            endCB.Items.Clear();
            foreach (var hour in Timetable.Hours())
            {
                startCB.Items.Add(hour.ToString("HH:mm"));
                endCB.Items.Add(hour.ToString("HH:mm"));
            }

            mentorFilterCB.SelectedIndex = 0;
        }

        private void Reload(int idToSelect)
        {
            try
            {
                var views = _academy.Trainings.GetAll(cancelledCkBox.Checked);

                var mentor = mentorFilterCB.SelectedItem as Mentor;   // null = "(All mentors)"
                if (mentor != null)
                {
                    var filtered = new List<TrainingView>();
                    foreach (var view in views)
                    {
                        if (view.Training.MentorId == mentor.Id)
                            filtered.Add(view);
                    }
                    views = filtered;
                }

                trainingGrid.DataSource = views;
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
                return;
            }

            foreach (DataGridViewRow row in trainingGrid.Rows)
            {
                var view = row.DataBoundItem as TrainingView;
                if (view != null && view.Id == idToSelect)
                {
                    trainingGrid.CurrentCell = row.Cells[0];
                    return;
                }
            }

            trainingGrid.CurrentCell = null;
            ClearForm();
        }

        private void ClearForm()
        {
            _currentId = 0;
            _currentCancelled = false;
            trainingGrid.ClearSelection();
            SelectFirst(disciplineCB);
            SelectFirst(mentorCB);
            SelectFirst(venueCB);
            SelectFirst(dayCB);
            SelectFirst(startCB);
            if (endCB.Items.Count > 2)
                endCB.SelectedIndex = 2;   // 1 h by default
            reasonBox.Clear();
            UpdateButtons();
        }

        private void trainingGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (trainingGrid.SelectedRows.Count == 0)
                return;
            var view = trainingGrid.SelectedRows[0].DataBoundItem as TrainingView;
            if (view == null)
                return;

            var training = view.Training;
            var hours = Timetable.Hours();

            _currentId = training.Id;
            _currentCancelled = training.IsCancelled;
            SelectById(disciplineCB, training.DisciplineId);
            SelectById(mentorCB, training.MentorId);
            SelectById(venueCB, training.VenueId);
            dayCB.SelectedIndex = (int)training.WeekDay;
            startCB.SelectedIndex = hours.IndexOf(training.StartTime);
            endCB.SelectedIndex = hours.IndexOf(training.EndTime);
            reasonBox.Text = training.CancellationReason;
            UpdateButtons();
        }

        /// <summary>Cancel only a planned session; reactivate or delete only a cancelled one.</summary>
        private void UpdateButtons()
        {
            btnCancel.Enabled = _currentId != 0 && !_currentCancelled;
            btnReactivate.Enabled = _currentId != 0 && _currentCancelled;
            btnDelete.Enabled = _currentId != 0 && _currentCancelled;
            btnSave.Enabled = !_currentCancelled;
        }

        // The discipline in its class color; a cancelled session in muted text
        private void trainingGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var view = trainingGrid.Rows[e.RowIndex].DataBoundItem as TrainingView;
            if (view == null)
                return;

            if (view.Training.IsCancelled)
                e.CellStyle.ForeColor = Theme.Muted;
            else if (trainingGrid.Columns[e.ColumnIndex] == Column3)   // the discipline column
                e.CellStyle.ForeColor = Theme.ClassTextColor(view.HeroClass);
        }

        private void mentorFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        private void cancelledCkBox_CheckedChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var discipline = disciplineCB.SelectedItem as Discipline;
                var mentor = mentorCB.SelectedItem as Mentor;
                var venue = venueCB.SelectedItem as Venue;
                if (discipline == null || mentor == null || venue == null || startCB.SelectedIndex < 0 || endCB.SelectedIndex < 0)
                {
                    MessageBox.Show("Choose a discipline, a mentor, a venue and the hours.", "Training session",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var hours = Timetable.Hours();
                var training = new Training
                {
                    Id = _currentId,
                    DisciplineId = discipline.Id,
                    MentorId = mentor.Id,
                    VenueId = venue.Id,
                    WeekDay = (WeekDay)dayCB.SelectedIndex,
                    StartTime = hours[startCB.SelectedIndex],
                    EndTime = hours[endCB.SelectedIndex]
                };

                if (_currentId == 0)
                    _academy.Trainings.Schedule(training);
                else
                    _academy.Trainings.Update(training);
                Reload(training.Id);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            try
            {
                _academy.Trainings.Cancel(_currentId, reasonBox.Text);   // R10: the reason is required
                Reload(_currentId);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private void btnReactivate_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            try
            {
                _academy.Trainings.Reactivate(_currentId);   // all the rules are checked again
                Reload(_currentId);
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
            if (!Messages.Confirm("Delete this training session for good?"))
                return;
            try
            {
                _academy.Trainings.Delete(_currentId);   // R10: only a cancelled session
                Reload(0);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        private static void SelectFirst(ComboBox combo)
        {
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        /// <summary>Selects in the list the element (Mentor, Discipline, Venue) that has this id.</summary>
        private static void SelectById(ComboBox combo, int id)
        {
            for (var i = 0; i < combo.Items.Count; i++)
            {
                var entity = combo.Items[i] as Entity;
                if (entity != null && entity.Id == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedIndex = -1;
        }
    }
}
