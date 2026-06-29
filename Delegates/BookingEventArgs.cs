using System;

namespace Revision.Delegates
{
    /// <summary>
    /// EventArgs for booking success events.
    /// 
    /// EVENTARGS TEACHING NOTES:
    /// ==========================
    /// 
    /// WHY EVENTARGS?
    /// - Events need to pass information to subscribers
    /// - EventArgs is the standard way to pass data
    /// - All events should have associated EventArgs
    /// - Inherit from EventArgs base class
    /// 
    /// NAMING CONVENTION:
    /// - End with "EventArgs"
    /// - Example: BookingEventArgs, BookingSuccessfulEventArgs
    /// 
    /// WHAT TO INCLUDE:
    /// - Relevant data from the event (bookingID, amount, time)
    /// - Properties (read-only preferred)
    /// - Constructor to set values
    /// 
    /// EVENT SIGNATURE PATTERN:
    /// public delegate void EventName(object sender, EventArgsName e);
    ///                     ↓                    ↓                   ↓
    ///                  return void        who raised event    data about event
    /// </summary>
    public class BookingEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the ID of the member who made the booking.
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Gets the name of the event booked.
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// Gets the number of tickets booked.
        /// </summary>
        public int TicketsBooked { get; set; }

        /// <summary>
        /// Gets the total amount paid.
        /// </summary>
        public decimal AmountPaid { get; set; }

        /// <summary>
        /// Gets the date and time of the booking.
        /// </summary>
        public DateTime BookingDateTime { get; set; }

        /// <summary>
        /// Initialises a new instance of BookingEventArgs.
        /// </summary>
        public BookingEventArgs(int memberId, string eventName, int ticketsBooked, 
                               decimal amountPaid, DateTime bookingDateTime)
        {
            MemberId = memberId;
            EventName = eventName;
            TicketsBooked = ticketsBooked;
            AmountPaid = amountPaid;
            BookingDateTime = bookingDateTime;
        }
    }

    /// <summary>
    /// EventArgs for booking cancellation events.
    /// </summary>
    public class BookingCancelledEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the ID of the member who cancelled.
        /// </summary>
        public int MemberId { get; set; }

        /// <summary>
        /// Gets the name of the event.
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// Gets the number of tickets cancelled.
        /// </summary>
        public int TicketsCancelled { get; set; }

        /// <summary>
        /// Gets the refund amount.
        /// </summary>
        public decimal RefundAmount { get; set; }

        /// <summary>
        /// Gets the cancellation date and time.
        /// </summary>
        public DateTime CancellationDateTime { get; set; }

        /// <summary>
        /// Initialises a new instance of BookingCancelledEventArgs.
        /// </summary>
        public BookingCancelledEventArgs(int memberId, string eventName, int ticketsCancelled,
                                        decimal refundAmount, DateTime cancellationDateTime)
        {
            MemberId = memberId;
            EventName = eventName;
            TicketsCancelled = ticketsCancelled;
            RefundAmount = refundAmount;
            CancellationDateTime = cancellationDateTime;
        }
    }
}
