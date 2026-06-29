using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Revision.Data;
using Revision.Models;
using Revision.Services;
using Revision.Exceptions;

namespace Revision.Forms
{
    /// <summary>
    /// MemberForm - Main interface for members to book events and view bookings.
    /// 
    /// WINDOWS FORMS TEACHING - EVENT HANDLERS:
    /// ========================================
    /// 
    /// EVENT HANDLER PATTERNS:
    /// - Click: User clicks button
    /// - Load: Form displays
    /// - SelectedIndexChanged: ComboBox/ListBox selection changes
    /// - TextChanged: TextBox content changes
    /// - ValueChanged: NumericUpDown/TrackBar value changes
    /// - KeyPress: User presses key
    /// 
    /// SENDER AND EVENTARGS:
    /// Every event handler receives (object sender, EventArgs e)
    /// - sender: The control that triggered event (cast to get specific type)
    /// - e: Event-specific information (EventArgs subclass)
    /// 
    /// EXAMPLE:
    /// private void btnBook_Click(object sender, EventArgs e)
    /// {
    ///     Button btn = (Button)sender;  // sender is the button
    ///     // e is EventArgs for button click
    /// }
    /// </summary>
    public partial class MemberForm : Form
    {
        private DataStore _dataStore;
        private Member _currentMember;
        private BookingService _bookingService;

        /// <summary>
        /// Initialises the MemberForm for a specific member.
        /// </summary>
        public MemberForm(DataStore dataStore, Member member)
        {
            InitializeComponent();
            _dataStore = dataStore;
            _currentMember = member;
            _bookingService = new BookingService(dataStore);
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Member Portal - {_currentMember.Name}";
            this.StartPosition = FormStartPosition.CenterScreen;

            // Subscribe to DataStore events
            _dataStore.BookingSuccessful += OnBookingSuccessful;
            _dataStore.BookingCancelled += OnBookingCancelled;

            RefreshUI();
        }

        /// <summary>
        /// Refreshes all UI elements with current data.
        /// 
        /// TEACHING: Reusable method for updating UI
        /// Called from multiple event handlers
        /// Makes code maintainable
        /// </summary>
        private void RefreshUI()
        {
            RefreshBalance();
            RefreshEventList();
            RefreshTransactionHistory();
        }

        /// <summary>
        /// Updates the balance display label.
        /// </summary>
        private void RefreshBalance()
        {
            lblBalance.Text = $"Balance: R{_currentMember.Balance:N2}";

            // TEACHING: Color coding for visual feedback
            if (_currentMember.Balance < 100)
                lblBalance.ForeColor = System.Drawing.Color.Red;
            else if (_currentMember.Balance < 500)
                lblBalance.ForeColor = System.Drawing.Color.Orange;
            else
                lblBalance.ForeColor = System.Drawing.Color.Green;
        }

        /// <summary>
        /// Populates the events list with upcoming events.
        /// </summary>
        private void RefreshEventList()
        {
            lstEvents.Items.Clear();
            var events = _dataStore.GetUpcomingEvents();

            foreach (var evt in events)
            {
                string display = $"{evt.Name} - R{evt.TicketPrice:N2} " +
                                $"({evt.AvailableTickets} available) - " +
                                $"{evt.EventDate:dd/MM/yyyy HH:mm}";
                lstEvents.Items.Add(display);
            }
        }

        /// <summary>
        /// Displays member's transaction history.
        /// </summary>
        private void RefreshTransactionHistory()
        {
            dgvTransactions.DataSource = null;
            var transactions = _dataStore.GetMemberTransactions(_currentMember.PersonID);

            // TEACHING: DataGridView displays data from list
            if (transactions.Count > 0)
            {
                dgvTransactions.DataSource = transactions;
            }
        }

        /// <summary>
        /// Event handler for booking button.
        /// </summary>
        private void btnBook_Click(object sender, EventArgs e)
        {
            if (lstEvents.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an event first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TEACHING: Extract event from list
            var events = _dataStore.GetUpcomingEvents();
            Event selectedEvent = events[lstEvents.SelectedIndex];

            // TEACHING: Get quantity from NumericUpDown
            int quantity = (int)numQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.", "Invalid Quantity",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TEACHING: Use booking service to attempt booking
            var result = _bookingService.AttemptBooking(
                _currentMember.PersonID,
                selectedEvent.EventID,
                quantity
            );

            if (result.Success)
            {
                MessageBox.Show($"Booking successful!\n{result.Message}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                numQuantity.Value = 1;  // Reset quantity
                RefreshUI();
            }
            else
            {
                MessageBox.Show($"Booking failed.\n{result.Message}", "Booking Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Event handler for cancellation button.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a booking to cancel.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TEACHING: Get selected transaction from DataGridView
            var selectedTransaction = (Transaction)dgvTransactions.SelectedRows[0].DataBoundItem;

            if (selectedTransaction.TransactionType != "Booking")
            {
                MessageBox.Show("Can only cancel booking transactions.", "Invalid Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm cancellation
            DialogResult result = MessageBox.Show(
                $"Cancel booking for {selectedTransaction.EventName}?\n" +
                $"You will be refunded R{selectedTransaction.Amount:N2}.",
                "Confirm Cancellation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    _dataStore.CancelBooking(
                        _currentMember.PersonID,
                        selectedTransaction.EventID,
                        selectedTransaction.TicketQuantity
                    );

                    MessageBox.Show("Booking cancelled successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshUI();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Cancellation failed: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Event handler for viewing event details.
        /// </summary>
        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (lstEvents.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an event.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var events = _dataStore.GetUpcomingEvents();
            Event selectedEvent = events[lstEvents.SelectedIndex];

            MessageBox.Show(selectedEvent.GetDetailedInfo(), "Event Details",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Event handler for logout button.
        /// </summary>
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Unsubscribe from events
            _dataStore.BookingSuccessful -= OnBookingSuccessful;
            _dataStore.BookingCancelled -= OnBookingCancelled;

            this.Close();
        }

        /// <summary>
        /// Callback when booking is successful (from event).
        /// 
        /// EVENTS AND DELEGATES TEACHING:
        /// - This method is "subscribed" to BookingSuccessful event
        /// - When DataStore raises the event, this method is called
        /// - Demonstrates pub-sub pattern
        /// </summary>
        private void OnBookingSuccessful(Revision.Delegates.BookingEventArgs e)
        {
            // TEACHING: Update UI based on event data
            lblLastTransaction.Text = 
                $"Last: {e.EventName} - {e.TicketsBooked} tickets for R{e.AmountPaid:N2}";
            lblLastTransaction.ForeColor = System.Drawing.Color.Green;
        }

        /// <summary>
        /// Callback when booking is cancelled (from event).
        /// </summary>
        private void OnBookingCancelled(Revision.Delegates.BookingEventArgs e)
        {
            lblLastTransaction.Text = 
                $"Cancelled: {e.EventName} - Refund R{e.AmountPaid:N2}";
            lblLastTransaction.ForeColor = System.Drawing.Color.Orange;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _dataStore.BookingSuccessful -= OnBookingSuccessful;
            _dataStore.BookingCancelled -= OnBookingCancelled;
            base.OnFormClosing(e);
        }
    }
}
