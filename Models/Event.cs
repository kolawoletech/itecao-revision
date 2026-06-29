using System;
using System.Text;
using Revision.Interfaces;
using Revision.Delegates;

namespace Revision.Models
{
    /// <summary>
    /// Represents an event in the ticketing system.
    /// Implements IBookable interface to demonstrate interface polymorphism.
    /// 
    /// INTERFACE IMPLEMENTATION TEACHING:
    /// ===================================
    /// 
    /// WHAT DOES "IMPLEMENTS INTERFACE" MEAN?
    /// - Class promises to implement all members defined in the interface
    /// - Must have all properties/methods from interface
    /// - Provides actual implementation (interface only has signature)
    /// - Can be used anywhere IBookable is expected
    /// 
    /// SYNTAX:
    /// public class Event : IBookable
    /// {
    ///     // Must implement all IBookable members here
    /// }
    /// 
    /// INTERFACE POLYMORPHISM:
    /// // Different implementations, same interface
    /// IBookable booking = new Event(...);
    /// booking.BookTickets(2);
    /// // OR
    /// IBookable booking = new Concert(...);  // If Concert also implements IBookable
    /// booking.BookTickets(5);
    /// 
    /// BENEFITS:
    /// - Treat different types the same way
    /// - Easy to test (create mock objects)
    /// - Loosely coupled code
    /// - Easy to extend (add new types)
    /// </summary>
    public class Event : IBookable
    {
        private int _eventID;
        private string _name;
        private string _description;
        private DateTime _eventDate;
        private decimal _ticketPrice;
        private int _totalTickets;
        private int _availableTickets;
        private int _administratorID;

        /// <summary>
        /// Gets the unique event ID.
        /// </summary>
        public int EventID
        {
            get { return _eventID; }
            set { _eventID = value; }
        }

        /// <summary>
        /// Gets or sets the event name (IBookable interface requirement).
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Gets or sets the event description.
        /// </summary>
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        /// <summary>
        /// Gets or sets the event date and time.
        /// </summary>
        public DateTime EventDate
        {
            get { return _eventDate; }
            set { _eventDate = value; }
        }

        /// <summary>
        /// Gets or sets the ticket price (IBookable interface requirement).
        /// </summary>
        public decimal TicketPrice
        {
            get { return _ticketPrice; }
            set { _ticketPrice = value; }
        }

        /// <summary>
        /// Gets the total number of tickets for this event.
        /// </summary>
        public int TotalTickets
        {
            get { return _totalTickets; }
            set { _totalTickets = value; }
        }

        /// <summary>
        /// Gets the number of available tickets.
        /// </summary>
        public int AvailableTickets
        {
            get { return _availableTickets; }
            set { _availableTickets = value; }
        }

        /// <summary>
        /// Gets or sets the administrator ID who created this event.
        /// </summary>
        public int AdministratorID
        {
            get { return _administratorID; }
            set { _administratorID = value; }
        }

        /// <summary>
        /// Initialises a new instance of the Event class.
        /// </summary>
        public Event(int eventID, string name, string description, DateTime eventDate,
                    decimal ticketPrice, int totalTickets, int administratorID)
        {
            _eventID = eventID;
            _name = name;
            _description = description;
            _eventDate = eventDate;
            _ticketPrice = ticketPrice;
            _totalTickets = totalTickets;
            _availableTickets = totalTickets;
            _administratorID = administratorID;
        }

        /// <summary>
        /// Books tickets for this event (IBookable interface implementation).
        /// 
        /// INTERFACE IMPLEMENTATION TEACHING:
        /// - Must match method signature exactly
        /// - public bool BookTickets(int quantity) - from interface
        /// - Implements the actual booking logic
        /// - Returns true/false to match interface contract
        /// </summary>
        /// <param name="quantity">Number of tickets to book.</param>
        /// <returns>True if successful; otherwise false.</returns>
        public bool BookTickets(int quantity)
        {
            // TEACHING: Validation
            if (quantity <= 0)
                return false;

            if (quantity > _availableTickets)
                return false;

            // TEACHING: Modification
            _availableTickets -= quantity;
            return true;
        }

        /// <summary>
        /// Cancels tickets for this event (IBookable interface implementation).
        /// </summary>
        /// <param name="quantity">Number of tickets to cancel.</param>
        /// <returns>True if successful; otherwise false.</returns>
        public bool CancelTickets(int quantity)
        {
            // TEACHING: Validation
            if (quantity <= 0)
                return false;

            if (_availableTickets + quantity > _totalTickets)
                return false;

            // TEACHING: Modification
            _availableTickets += quantity;
            return true;
        }

        /// <summary>
        /// Gets the current available ticket count (IBookable interface implementation).
        /// </summary>
        /// <returns>Number of available tickets.</returns>
        public int GetAvailableTickets()
        {
            return _availableTickets;
        }

        /// <summary>
        /// Determines if this event is still in the future.
        /// </summary>
        /// <returns>True if event date is after now; otherwise false.</returns>
        public bool IsUpcoming()
        {
            return _eventDate > DateTime.Now;
        }

        /// <summary>
        /// Calculates the percentage of tickets sold.
        /// </summary>
        /// <returns>Percentage of total tickets sold.</returns>
        public double GetSalesPercentage()
        {
            if (_totalTickets == 0)
                return 0;
            return ((double)(_totalTickets - _availableTickets) / _totalTickets) * 100;
        }

        /// <summary>
        /// Returns a string representation of the Event.
        /// </summary>
        public override string ToString()
        {
            return $"Event: {Name} | Date: {EventDate:dd/MM/yyyy HH:mm} | " +
                   $"Price: R{TicketPrice:N2} | Available: {AvailableTickets}/{TotalTickets}";
        }

        /// <summary>
        /// Returns detailed information about the Event.
        /// </summary>
        public string GetDetailedInfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Event ID: {EventID}");
            sb.AppendLine($"Name: {Name}");
            sb.AppendLine($"Description: {Description}");
            sb.AppendLine($"Date: {EventDate:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Ticket Price: R{TicketPrice:N2}");
            sb.AppendLine($"Available Tickets: {AvailableTickets}/{TotalTickets}");
            sb.AppendLine($"Sales: {GetSalesPercentage():F1}%");
            sb.AppendLine($"Created by Admin ID: {AdministratorID}");
            return sb.ToString();
        }
    }
}
