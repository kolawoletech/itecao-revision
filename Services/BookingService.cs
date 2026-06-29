using System;
using System.Collections.Generic;
using Revision.Data;
using Revision.Models;
using Revision.Exceptions;

namespace Revision.Services
{
    /// <summary>
    /// Service layer for booking operations.
    /// 
    /// SERVICES TEACHING:
    /// ==================
    /// 
    /// ARCHITECTURE PRINCIPLE - Separation of Concerns:
    /// 
    ///    ┌─────────────────────────────┐
    ///    │    User Interface (Forms)    │
    ///    └──────────────┬──────────────┘
    ///                   │
    ///    ┌──────────────▼──────────────┐
    ///    │    Services (Business Logic)│
    ///    └──────────────┬──────────────┘
    ///                   │
    ///    ┌──────────────▼──────────────┐
    ///    │    DataStore (Data Access)  │
    ///    └─────────────────────────────┘
    /// 
    /// BENEFITS:
    /// ✅ Forms: Focus on UI, call services
    /// ✅ Services: Handle business logic
    /// ✅ DataStore: Handle data storage
    /// ✅ Easy testing: Can mock services
    /// ✅ Easy changes: Business logic in one place
    /// 
    /// COMMON MISTAKE:
    /// ❌ Button Click: Direct DataStore access + business logic
    /// ✅ Button Click: Call Service method
    ///    Service: Call DataStore + business logic
    /// </summary>
    public class BookingService
    {
        private readonly DataStore _dataStore;

        /// <summary>
        /// Initialises the BookingService with a DataStore instance.
        /// </summary>
        /// <param name="dataStore">The data store to use.</param>
        public BookingService(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        /// <summary>
        /// Attempts to book tickets for a member.
        /// 
        /// TEACHING: Methods should encapsulate related operations
        /// - Validation happens here
        /// - Calls DataStore to perform actual booking
        /// - Handles exceptions and returns meaningful result
        /// </summary>
        /// <param name="memberId">The member booking.</param>
        /// <param name="eventId">The event to book.</param>
        /// <param name="quantity">Number of tickets.</param>
        /// <returns>Booking result with success status and message.</returns>
        public BookingResult AttemptBooking(int memberId, int eventId, int quantity)
        {
            try
            {
                // TEACHING: Validation in service layer
                Member member = _dataStore.GetMemberByID(memberId);
                if (member == null)
                    return new BookingResult(false, "Member not found.");

                Event evt = _dataStore.GetEventByID(eventId);
                if (evt == null)
                    return new BookingResult(false, "Event not found.");

                if (quantity <= 0)
                    return new BookingResult(false, "Quantity must be positive.");

                if (!evt.IsUpcoming())
                    return new BookingResult(false, "Event date has passed.");

                decimal cost = quantity * evt.TicketPrice;
                if (!member.HasSufficientBalance(cost))
                    return new BookingResult(false, 
                        $"Insufficient balance. Need R{cost:N2}, have R{member.Balance:N2}");

                // TEACHING: Delegate to DataStore to perform booking
                _dataStore.BookTickets(memberId, eventId, quantity);

                return new BookingResult(true, 
                    $"Successfully booked {quantity} tickets for R{cost:N2}");
            }
            catch (InsufficientBalanceException ex)
            {
                return new BookingResult(false, ex.Message);
            }
            catch (InvalidBookingException ex)
            {
                return new BookingResult(false, ex.Message);
            }
            catch (Exception ex)
            {
                return new BookingResult(false, $"Unexpected error: {ex.Message}");
            }
        }

        /// <summary>
        /// Validates if a booking is possible before attempting.
        /// 
        /// TEACHING: Separate validation into its own method
        /// Allows UI to check before asking user to confirm
        /// </summary>
        public bool CanBook(int memberId, int eventId, int quantity)
        {
            try
            {
                Member member = _dataStore.GetMemberByID(memberId);
                if (member == null) return false;

                Event evt = _dataStore.GetEventByID(eventId);
                if (evt == null) return false;

                if (quantity <= 0) return false;
                if (!evt.IsUpcoming()) return false;

                return member.HasSufficientBalance(quantity * evt.TicketPrice);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets booking statistics for an event.
        /// </summary>
        public EventBookingStats GetEventStats(int eventId)
        {
            Event evt = _dataStore.GetEventByID(eventId);
            if (evt == null) return null;

            var transactions = _dataStore.GetEventTransactions(eventId);
            var bookings = transactions.FindAll(t => t.TransactionType == "Booking");
            var cancellations = transactions.FindAll(t => t.TransactionType == "Cancellation");

            int totalBooked = bookings.Sum(b => b.TicketQuantity);
            decimal totalRevenue = bookings.Sum(b => b.Amount);

            return new EventBookingStats
            {
                EventID = eventId,
                EventName = evt.Name,
                AvailableTickets = evt.AvailableTickets,
                TotalTickets = evt.TotalTickets,
                BookingsCount = bookings.Count,
                CancellationsCount = cancellations.Count,
                TicketsSold = totalBooked,
                TotalRevenue = totalRevenue
            };
        }

        /// <summary>
        /// Gets booking statistics for a member.
        /// </summary>
        public MemberBookingStats GetMemberStats(int memberId)
        {
            Member member = _dataStore.GetMemberByID(memberId);
            if (member == null) return null;

            var transactions = _dataStore.GetMemberTransactions(memberId);
            var bookings = transactions.FindAll(t => t.TransactionType == "Booking");
            var cancellations = transactions.FindAll(t => t.TransactionType == "Cancellation");

            decimal totalSpent = bookings.Sum(b => b.Amount);
            decimal totalRefunded = cancellations.Sum(c => c.Amount);

            return new MemberBookingStats
            {
                MemberID = memberId,
                MemberName = member.Name,
                CurrentBalance = member.Balance,
                TotalBookings = bookings.Count,
                TotalCancellations = cancellations.Count,
                TotalSpent = totalSpent,
                TotalRefunded = totalRefunded
            };
        }
    }

    /// <summary>
    /// Result object for booking operations.
    /// 
    /// TEACHING: Return objects instead of just bool
    /// Allows returning both success status AND message
    /// Makes error messages available in UI
    /// </summary>
    public class BookingResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public BookingResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }

    /// <summary>
    /// Statistics for an event.
    /// </summary>
    public class EventBookingStats
    {
        public int EventID { get; set; }
        public string EventName { get; set; }
        public int AvailableTickets { get; set; }
        public int TotalTickets { get; set; }
        public int BookingsCount { get; set; }
        public int CancellationsCount { get; set; }
        public int TicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    /// <summary>
    /// Statistics for a member.
    /// </summary>
    public class MemberBookingStats
    {
        public int MemberID { get; set; }
        public string MemberName { get; set; }
        public decimal CurrentBalance { get; set; }
        public int TotalBookings { get; set; }
        public int TotalCancellations { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal TotalRefunded { get; set; }
    }
}
