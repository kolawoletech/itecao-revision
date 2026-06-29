using System;
using System.Windows.Forms;
using Revision.Data;
using Revision.Models;

namespace Revision.Forms
{
    /// <summary>
    /// AdminForm - Administrator interface for creating and managing events.
    /// 
    /// ADMINISTRATION TEACHING:
    /// The admin panel demonstrates:
    /// - Creating new events
    /// - Viewing event statistics
    /// - Managing system
    /// </summary>
    public partial class AdminForm : Form
    {
        private DataStore _dataStore;
        private Administrator _currentAdmin;

        public AdminForm(DataStore dataStore, Administrator admin)
        {
            InitializeComponent();
            _dataStore = dataStore;
            _currentAdmin = admin;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Administrator Panel - {_currentAdmin.Name}";
            this.StartPosition = FormStartPosition.CenterScreen;
            RefreshUI();
        }

        private void RefreshUI()
        {
            RefreshEventsList();
            RefreshAdminStats();
        }

        private void RefreshEventsList()
        {
            dgvEvents.DataSource = null;
            var events = _dataStore.GetAllEvents();
            if (events.Count > 0)
            {
                dgvEvents.DataSource = events;
            }
        }

        private void RefreshAdminStats()
        {
            lblAdminName.Text = $"Admin: {_currentAdmin.Name}";
            lblAdminLevel.Text = $"Access Level: {_currentAdmin.PermissionLevel}";
            lblEventsCreated.Text = $"Events Created: {_currentAdmin.EventsCreated}";

            var allEvents = _dataStore.GetAllEvents();
            decimal totalRevenue = 0;
            int totalBookings = 0;

            foreach (var evt in allEvents)
            {
                var transactions = _dataStore.GetEventTransactions(evt.EventID);
                foreach (var trans in transactions)
                {
                    if (trans.TransactionType == "Booking")
                    {
                        totalBookings += trans.TicketQuantity;
                        totalRevenue += trans.Amount;
                    }
                }
            }

            lblTotalRevenue.Text = $"Total Revenue: R{totalRevenue:N2}";
            lblTotalBookings.Text = $"Total Bookings: {totalBookings}";
        }

        private void btnCreateEvent_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtEventName.Text;
                string description = txtDescription.Text;
                if (!DateTime.TryParse(txtEventDate.Text, out DateTime eventDate))
                {
                    MessageBox.Show("Invalid date format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtTicketPrice.Text, out decimal price))
                {
                    MessageBox.Show("Invalid price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtTotalTickets.Text, out int totalTickets))
                {
                    MessageBox.Show("Invalid ticket count.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _dataStore.AddEvent(name, description, eventDate, price, totalTickets, _currentAdmin.PersonID);
                _currentAdmin.IncrementEventsCreated();

                MessageBox.Show("Event created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear inputs
                txtEventName.Clear();
                txtDescription.Clear();
                txtEventDate.Clear();
                txtTicketPrice.Clear();
                txtTotalTickets.Clear();

                RefreshUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
