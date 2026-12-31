using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F3 - Les lieux : filtre par type, liste, fiche avec l'occupation de la semaine.</summary>
    public partial class VenuesForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = nouveau lieu

        /// <summary>Reçoit l'Academy du menu principal, prépare la grille, la jauge (sur 50 h) et la liste des types.</summary>
        public VenuesForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            venuesGrid.AutoGenerateColumns = false;   // on garde les colonnes du Designer
            gaugeOccupancy.Mode = GaugeMode.Progress;
            gaugeOccupancy.Maximum = Timetable.OpeningHoursPerWeek;   // 50 h
            FillTypes();
            Theme.Apply(this);
        }

        /// <summary>À l'ouverture : filtre sur « tous les types », puis affiche la liste.</summary>
        private void VenuesForm_Load(object sender, EventArgs e)
        {
            venueFilterCB.SelectedIndex = 0;   // "(All types)" : ses éléments sont dans le Designer
            Reload(0);
        }

        /// <summary>Remplit la liste des types de lieu, dans l'ordre de l'énumération.</summary>
        private void FillTypes()
        {
            typeVenueCB.Items.Clear();
            foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
                typeVenueCB.Items.Add(DisplayNames.Of(type));
            typeVenueCB.SelectedIndex = 0;
        }

        /// <summary>
        /// Relit les lieux (avec le filtre) et sélectionne celui qui a cet identifiant.
        /// Index 0 du filtre = tous ; index n = le type n - 1.
        /// </summary>
        private void Reload(int idToSelect)
        {
            try
            {
                if (venueFilterCB.SelectedIndex <= 0)
                    venuesGrid.DataSource = _academy.Venues.GetAll();
                else
                    venuesGrid.DataSource = _academy.Venues.GetAll((VenueType)(venueFilterCB.SelectedIndex - 1));
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
                return;
            }

            foreach (DataGridViewRow row in venuesGrid.Rows)
            {
                var venue = row.DataBoundItem as Venue;
                if (venue != null && venue.Id == idToSelect)
                {
                    venuesGrid.CurrentCell = row.Cells[0];   // déclenche SelectionChanged
                    return;
                }
            }

            // Pas trouvé (ou 0) : aucune ligne sélectionnée, fiche vide
            venuesGrid.CurrentCell = null;
            ClearForm();
        }

        /// <summary>Vide la fiche pour saisir un nouveau lieu.</summary>
        private void ClearForm()
        {
            _currentId = 0;
            venuesGrid.ClearSelection();
            nameBox.Clear();
            typeVenueCB.SelectedIndex = 0;
            SetValue(capacityNum, 20);
            gaugeOccupancy.Value = 0;
        }

        /// <summary>Une ligne est sélectionnée : on copie le lieu dans la fiche et on met la jauge d'occupation à jour.</summary>
        private void venuesGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (venuesGrid.SelectedRows.Count == 0)
                return;
            var venue = venuesGrid.SelectedRows[0].DataBoundItem as Venue;
            if (venue == null)
                return;

            _currentId = venue.Id;
            nameBox.Text = venue.Name;
            typeVenueCB.SelectedIndex = (int)venue.Type;
            SetValue(capacityNum, venue.Capacity);

            try
            {
                gaugeOccupancy.Value = _academy.Venues.BookedHours(venue.Id);
            }
            catch (Exception ex)
            {
                Messages.Error(ex);
            }
        }

        /// <summary>Changement du filtre : on relit la liste en gardant la sélection si possible.</summary>
        private void venueFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        /// <summary>Bouton « New » : fiche vide, curseur dans le nom.</summary>
        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

        /// <summary>Bouton « Save » : ajoute (identifiant 0) ou modifie le lieu. Les règles sont dans VenueService.</summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            var venue = new Venue
            {
                Id = _currentId,
                Name = nameBox.Text,
                Type = (VenueType)typeVenueCB.SelectedIndex,
                Capacity = (int)capacityNum.Value
            };

            try
            {
                if (_currentId == 0)
                    _academy.Venues.Add(venue);
                else
                    _academy.Venues.Update(venue);
                Sounds.Play("success");
                Reload(venue.Id);   // après Add, le dépôt a rempli venue.Id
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
            if (!Messages.Confirm("Delete the venue “" + nameBox.Text + "”?"))
                return;

            try
            {
                _academy.Venues.Delete(_currentId);   // R9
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
