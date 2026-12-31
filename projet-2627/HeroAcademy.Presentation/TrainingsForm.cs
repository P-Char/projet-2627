using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation
{
    /// <summary>F4 - Les entraînements de la semaine : filtre, liste, fiche, annulation et réactivation.</summary>
    public partial class TrainingsForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;          // 0 = nouvel entraînement
        private bool _currentCancelled;  // l'entraînement sélectionné est-il annulé ?

        /// <summary>Reçoit l'Academy du menu principal et prépare la grille.</summary>
        public TrainingsForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            trainingGrid.AutoGenerateColumns = false;   // on garde les colonnes du Designer
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : remplit les listes déroulantes, puis affiche les entraînements.</summary>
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

        /// <summary>
        /// Les listes déroulantes contiennent les OBJETS (Mentor, Discipline, Venue) : elles affichent leur ToString().
        /// Les heures viennent de Timetable.Hours() : de 08:00 à 18:00 par demi-heure.
        /// </summary>
        private void FillLists()
        {
            disciplineCB.Items.Clear();
            foreach (var discipline in _academy.Disciplines.GetAll())
                disciplineCB.Items.Add(discipline);

            mentorCB.Items.Clear();
            mentorFilterCB.Items.Clear();
            mentorFilterCB.Items.Add("(All mentors)");   // index 0 du filtre = pas de filtre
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

        /// <summary>Relit les entraînements (avec ou sans les annulés, filtrés par mentor) et sélectionne celui qui a cet identifiant.</summary>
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
                    trainingGrid.CurrentCell = row.Cells[0];   // déclenche SelectionChanged
                    return;
                }
            }

            // Pas trouvé (ou 0) : aucune ligne sélectionnée, fiche vide
            trainingGrid.CurrentCell = null;
            ClearForm();
        }

        /// <summary>Vide la fiche pour planifier un nouvel entraînement (1 h par défaut).</summary>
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
                endCB.SelectedIndex = 2;   // 1 h par défaut (deux demi-heures après le début)
            reasonBox.Clear();
            UpdateButtons();
        }

        /// <summary>Une ligne est sélectionnée : on copie l'entraînement dans la fiche et on active les bons boutons.</summary>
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
            startCB.SelectedIndex = hours.IndexOf(training.StartTime);   // la position de l'heure dans la liste
            endCB.SelectedIndex = hours.IndexOf(training.EndTime);
            reasonBox.Text = training.CancellationReason;
            UpdateButtons();
        }

        /// <summary>R10 dans l'interface : on n'annule qu'un entraînement planifié ; on ne réactive ou supprime qu'un annulé.</summary>
        private void UpdateButtons()
        {
            btnCancel.Enabled = _currentId != 0 && !_currentCancelled;
            btnReactivate.Enabled = _currentId != 0 && _currentCancelled;
            btnDelete.Enabled = _currentId != 0 && _currentCancelled;
            btnSave.Enabled = !_currentCancelled;
        }

        /// <summary>La discipline dans la couleur de sa classe ; un entraînement annulé en texte discret.</summary>
        private void trainingGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var view = trainingGrid.Rows[e.RowIndex].DataBoundItem as TrainingView;
            if (view == null)
                return;

            if (view.Training.IsCancelled)
                e.CellStyle.ForeColor = Theme.Muted;
            else if (trainingGrid.Columns[e.ColumnIndex] == Column3)   // la colonne de la discipline
                e.CellStyle.ForeColor = Theme.ClassTextColor(view.HeroClass);
        }

        /// <summary>Changement du filtre par mentor : on relit la liste.</summary>
        private void mentorFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        /// <summary>Case « afficher les annulés » : on relit la liste.</summary>
        private void cancelledCkBox_CheckedChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        /// <summary>Bouton « New » : fiche vide.</summary>
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Bouton « Save » : planifie (identifiant 0) ou modifie l'entraînement.
        /// R1 à R7 sont vérifiées par TrainingService ; ici on vérifie seulement que les listes ont un choix.
        /// </summary>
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
                Sounds.Play("success");
                Reload(training.Id);   // après Schedule, le dépôt a rempli training.Id
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Bouton « Cancel » : annule l'entraînement avec le motif saisi.</summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            try
            {
                _academy.Trainings.Cancel(_currentId, reasonBox.Text);   // R10 : le motif est obligatoire
                Reload(_currentId);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Bouton « Reactivate » : replanifie un entraînement annulé.</summary>
        private void btnReactivate_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            try
            {
                _academy.Trainings.Reactivate(_currentId);   // toutes les règles sont revérifiées
                Sounds.Play("success");
                Reload(_currentId);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Bouton « Delete » : demande confirmation, puis supprime définitivement un entraînement annulé.</summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
                return;
            if (!Messages.Confirm("Delete this training session for good?"))
                return;
            try
            {
                _academy.Trainings.Delete(_currentId);   // R10 : seulement un entraînement annulé
                Reload(0);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Sélectionne le premier élément de la liste, s'il y en a un.</summary>
        private static void SelectFirst(ComboBox combo)
        {
            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        /// <summary>Sélectionne dans la liste l'élément (Mentor, Discipline, Venue) qui a cet identifiant.</summary>
        private static void SelectById(ComboBox combo, int id)
        {
            for (var i = 0; i < combo.Items.Count; i++)
            {
                var entity = combo.Items[i] as Entity;   // les trois héritent d'Entity
                if (entity != null && entity.Id == id)
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
            combo.SelectedIndex = -1;   // pas trouvé : aucune sélection
        }
    }
}
