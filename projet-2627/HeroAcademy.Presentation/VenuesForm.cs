using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation
{
    /// <summary>F3 - The venues: filter by type, list, details with the weekly occupancy.</summary>
    public partial class VenuesForm : Form
    {
        private readonly Academy _academy;
        private int _currentId;   // 0 = new venue

        public VenuesForm(Academy academy)
        {
            InitializeComponent();
            _academy = academy;
            venuesGrid.AutoGenerateColumns = false;
            gaugeOccupancy.Mode = GaugeMode.Progress;
            gaugeOccupancy.Maximum = Timetable.OpeningHoursPerWeek;   // 50 h
            FillTypes();
            Theme.Apply(this);
        }

        private void VenuesForm_Load(object sender, EventArgs e)
        {
            venueFilterCB.SelectedIndex = 0;   // "(All types)": its items are in the designer
            Reload(0);
        }

        private void FillTypes()
        {
            typeVenueCB.Items.Clear();
            foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
                typeVenueCB.Items.Add(DisplayNames.Of(type));
            typeVenueCB.SelectedIndex = 0;
        }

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
                    venuesGrid.CurrentCell = row.Cells[0];
                    return;
                }
            }

            venuesGrid.CurrentCell = null;
            ClearForm();
        }

        private void ClearForm()
        {
            _currentId = 0;
            venuesGrid.ClearSelection();
            nameBox.Clear();
            typeVenueCB.SelectedIndex = 0;
            SetValue(capacityNum, 20);
            gaugeOccupancy.Value = 0;
        }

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

        private void venueFilterCB_SelectedIndexChanged(object sender, EventArgs e)
        {
            Reload(_currentId);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            nameBox.Focus();
        }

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
                Reload(venue.Id);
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

        private static void SetValue(NumericUpDown numeric, decimal value)
        {
            numeric.Value = Math.Max(numeric.Minimum, Math.Min(numeric.Maximum, value));
        }
    }
}
