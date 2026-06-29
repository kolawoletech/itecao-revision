using System;
using System.Collections.Generic;
using System.Linq;
using Revision.Models;
using Revision.Delegates;
using Revision.Exceptions;

namespace Revision.Data
{
    /// <summary>
    /// Central data store for the event ticketing system.
    /// Manages all in-memory data for Members, Events, and Transactions.
    /// 
    /// DATASTORE TEACHING NOTES:
    /// =========================
    /// 
    /// DESIGN PATTERN: Repository Pattern
    /// - Separates data access from business logic
    /// - All data storage/retrieval goes through this class
    /// - If you change storage method (file, database), only update here
    /// - UI classes don't directly access data
    /// 
    /// ARCHITECTURE:
    /// UI (Forms) → Services → DataStore → Collections (List, Queue, etc.)
    ///
    /// WHY THIS SEPARATION?
    /// ✅ Testable: Can mock DataStore for unit tests
    /// ✅ Maintainable: Data logic in one place
    /// ✅ Scalable: Easy to switch from List to Database later
    /// ✅ Understandable: Clear responsibility
    /// 
    /// COMMON MISTAKE:
    /// ❌ Business logic in Button Click events
    /// ❌ Direct List access from multiple forms
    /// ✅ All data access through DataStore
    /// ✅ DataStore used by Services or Forms
    /// 
    /// COLLECTIONS USED:
    /// - List<T>: Members, Events, Transactions (order matters)
    /// - Dictionary<TKey, TValue>: Fast lookup by ID
    /// </summary>
    public class DataStore
    {
        // Collections Teaching
        // ====================
        // List<T>: Generic list (better than ArrayList)
        // - Type-safe: Can only add Members to List<Member>
        // - IntelliSense support
        // - Better performance
        // - Recommended by Microsoft for teaching and production

        private List<Member> _members;
        private List<Event> _events;
        private List<Administrator> _administrators;
        private List<Transaction> _transactions;

        // Dictionary for fast lookup
        // Key: Member/Event ID (int)
        // Value: The object (Member/Event)
        private Dictionary<int, Member> _membersByID;
        private Dictionary<int, Event> _eventsByID;

        // Counters for ID generation
        private int _nextMemberID = 1000;
        private int _nextEventID = 5000;
        private int _nextAdminID = 100;
        private int _nextTransactionID = 10000;

        /// <summary>
        /// EVENTS AND DELEGATES TEACHING:
        /// ==============================
        /// 
        /// These events are raised when important things happen in DataStore.
        /// Subscribers can listen and respond (e.g., update UI).
        /// 
        /// EVENT DECLARATION SYNTAX:
        /// public event DelegateType EventName;
        /// 
        /// PUBLISHING/RAISING:
        /// EventName?.Invoke(args);  // Safely invoke event
        /// 
        /// SUBSCRIBING (from another class):
        /// store.BookingSuccessful += MyMethod;
        /// 
        /// When DataStore raises BookingSuccessful event,
        /// MyMethod is automatically called.
        /// </summary>

        /// <summary>
        /// Event raised when a booking is successfully completed.
        /// Subscribers: Update member balance, add transaction record, log booking.
        /// </summary>
        public event BookingNotificationHandler BookingSuccessful;

        /// <summary>
        /// Event raised when a booking is cancelled.
        /// Subscribers: Refund member, update transaction, log cancellation.
        /// </summary>
        public event BookingNotificationHandler BookingCancelled;

        /// <summary>
        /// Event raised when account information is updated.
        /// </summary>
        public event AccountUpdateHandler AccountUpdated;

        /// <summary>
        /// Initialises a new instance of the DataStore with sample data.
        /// </summary>
        public DataStore()
        {
            _members = new List<Member>();
            _events = new List<Event>();
            _administrators = new List<Administrator>();
            _transactions = new List<Transaction>();

            _membersByID = new Dictionary<int, Member>();
            _eventsByID = new Dictionary<int, Event>();

            InitializeSampleData();
        }

        /// <summary>
        /// Initialises sample data for testing and demonstration.
        /// </summary>
        private void InitializeSampleData()
        {
            // TEACHING: Hard-coded sample data for demonstration
            // In production, data would come from database or file

            // Add administrators
            Administrator admin1 = new Administrator(100, "John Smith", "john@ticketing.co.za", 
                                                     Administrator.AccessLevel.Administrator);
            Administrator admin2 = new Administrator(101, "Sarah Johnson", "sarah@ticketing.co.za", 
                                                     Administrator.AccessLevel.Operator);
            _administrators.Add(admin1);
            _administrators.Add(admin2);
            _nextAdminID = 102;

            // Add members with initial balance
            Member member1 = new Member(1000, "Alice Brown", "alice@email.com", 5000);
            Member member2 = new Member(1001, "Bob Davis", "bob@email.com", 3000);
            Member member3 = new Member(1002, "Carol White", "carol@email.com", 10000);
            
            _members.Add(member1);
            _members.Add(member2);
            _members.Add(member3);

            _membersByID.Add(1000, member1);
            _membersByID.Add(1001, member2);
            _membersByID.Add(1002, member3);
            _nextMemberID = 1003;

            // Add sample events
            Event event1 = new Event(5000, "Tech Conference 2026", 
                                     "Annual technology conference with industry leaders",
                                     new DateTime(2026, 07, 15, 09, 00, 00),
                                     150.00m, 200, 100);

            Event event2 = new Event(5001, "Concert: The Harmonics",
                                     "Live music performance - rock and pop",
                                     new DateTime(2026, 08, 20, 19, 00, 00),
                                     75.50m, 500, 100);

            Event event3 = new Event(5002, "Workshop: Advanced C#",
                                     "Deep dive into C# programming concepts",
                                     new DateTime(2026, 07, 22, 14, 00, 00),
                                     45.00m, 100, 101);

            _events.Add(event1);
            _events.Add(event2);
            _events.Add(event3);

            _eventsByID.Add(5000, event1);
            _eventsByID.Add(5001, event2);
            _eventsByID.Add(5002, event3);
            _nextEventID = 5003;
        }

        // ==========================================
        // MEMBER OPERATIONS
        // ==========================================

        /// <summary>
        /// Adds a new member to the system.
        /// </summary>
        public Member AddMember(string name, string email, decimal initialBalance)
        {
            // TEACHING: Validation before adding
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Name and email cannot be empty.");

            if (initialBalance < 0)
                throw new ArgumentException("Initial balance cannot be negative.");

            // TEACHING: Check for duplicate email
            if (_members.Any(m => m.Email == email))
                throw new InvalidOperationException("A member with this email already exists.");

            // TEACHING: Create new member with auto-incremented ID
            Member member = new Member(_nextMemberID++, name, email, initialBalance);
            _members.Add(member);
            _membersByID.Add(member.PersonID, member);

            return member;
        }

        /// <summary>
        /// Gets all members.
        /// 
        /// TEACHING: Returns a copy to prevent external modification
        /// If we returned _members directly, anyone could modify it
        /// </summary>
        /// <returns>List of all members.</returns>
        public List<Member> GetAllMembers()
        {
            return new List<Member>(_members);  // Return copy, not reference
        }

        /// <summary>
        /// Gets a member by ID.
        /// 
        /// TEACHING: Dictionary lookup is O(1) - very fast!
        /// Better than: _members.FirstOrDefault(m => m.PersonID == id)
        /// Which is O(n) - has to check each member
        /// </summary>
        /// <param name="memberId">The member ID to find.</param>
        /// <returns>Member if found; null otherwise.</returns>
        public Member GetMemberByID(int memberId)
        {
            if (_membersByID.ContainsKey(memberId))
                return _membersByID[memberId];
            return null;
        }

        /// <summary>
        /// Updates a member's balance.
        /// </summary>
        public void UpdateMemberBalance(int memberId, decimal amount)
        {
            Member member = GetMemberByID(memberId);
            if (member == null)
                throw new ArgumentException("Member not found.");

            member.UpdateBalance(amount);

            // TEACHING: Raise event - notify subscribers of update
            AccountUpdated?.Invoke($"Member {member.Name} balance updated to R{member.Balance:N2}");
        }

        // ==========================================
        // EVENT OPERATIONS
        // ==========================================

        /// <summary>
        /// Adds a new event to the system.
        /// </summary>
        public Event AddEvent(string name, string description, DateTime eventDate, 
                             decimal ticketPrice, int totalTickets, int administratorID)
        {
            // TEACHING: Validation
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Event name cannot be empty.");

            if (ticketPrice < 0)
                throw new ArgumentException("Ticket price cannot be negative.");

            if (totalTickets <= 0)
                throw new ArgumentException("Total tickets must be greater than zero.");

            if (eventDate <= DateTime.Now)
                throw new ArgumentException("Event date must be in the future.");

            // TEACHING: Check for duplicate event names
            if (_events.Any(e => e.Name == name))
                throw new InvalidOperationException("An event with this name already exists.");

            Event evt = new Event(_nextEventID++, name, description, eventDate, 
                                ticketPrice, totalTickets, administratorID);
            _events.Add(evt);
            _eventsByID.Add(evt.EventID, evt);

            return evt;
        }

        /// <summary>
        /// Gets all events.
        /// </summary>
        public List<Event> GetAllEvents()
        {
            return new List<Event>(_events);
        }

        /// <summary>
        /// Gets an event by ID.
        /// </summary>
        public Event GetEventByID(int eventId)
        {
            if (_eventsByID.ContainsKey(eventId))
                return _eventsByID[eventId];
            return null;
        }

        /// <summary>
        /// Gets upcoming events (after now).
        /// 
        /// TEACHING: LINQ with Lambda
        /// Where() filters the list
        /// .EventDate > DateTime.Now is the condition
        /// Elegant and readable way to filter collections
        /// </summary>
        /// <returns>List of upcoming events.</returns>
        public List<Event> GetUpcomingEvents()
        {
            return _events.Where(e => e.IsUpcoming()).ToList();
        }

        // ==========================================
        // BOOKING OPERATIONS
        // ==========================================

        /// <summary>
        /// Books tickets for an event.
        /// 
        /// TEACHING: Exception Handling
        /// Demonstrates try-catch with custom exceptions
        /// Throws InsufficientBalanceException if member can't afford
        /// </summary>
        /// <param name="memberId">Member making the booking.</param>
        /// <param name="eventId">Event to book.</param>
        /// <param name="quantity">Number of tickets.</param>
        /// <exception cref="InsufficientBalanceException">Member doesn't have enough balance.</exception>
        /// <exception cref="InvalidBookingException">Booking is invalid.</exception>
        public void BookTickets(int memberId, int eventId, int quantity)
        {
            // Get member and event
            Member member = GetMemberByID(memberId);
            if (member == null)
                throw new ArgumentException("Member not found.");

            Event evt = GetEventByID(eventId);
            if (evt == null)
                throw new ArgumentException("Event not found.");

            // TEACHING: Validation
            if (quantity <= 0)
                throw new InvalidBookingException("Quantity must be greater than zero.");

            // Calculate total cost
            decimal totalCost = quantity * evt.TicketPrice;

            // TEACHING: Check balance BEFORE booking
            if (!member.HasSufficientBalance(totalCost))
            {
                throw new InsufficientBalanceException(
                    $"Member balance R{member.Balance:N2} insufficient for R{totalCost:N2} booking.");
            }

            // TEACHING: Attempt to book through event
            if (!evt.BookTickets(quantity))
            {
                throw new InvalidBookingException("Cannot book requested number of tickets.");
            }

            // TEACHING: Deduct from member balance
            member.UpdateBalance(-totalCost);

            // TEACHING: Record transaction
            Transaction transaction = new Transaction(
                _nextTransactionID++,
                memberId,
                member.Name,
                eventId,
                evt.Name,
                quantity,
                "Booking",
                totalCost,
                DateTime.Now
            );
            _transactions.Add(transaction);

            // TEACHING: Raise event - notify subscribers
            BookingEventArgs args = new BookingEventArgs(
                memberId, evt.Name, quantity, totalCost, DateTime.Now
            );
            BookingSuccessful?.Invoke(args);
        }

        /// <summary>
        /// Cancels a booking and refunds the member.
        /// </summary>
        public void CancelBooking(int memberId, int eventId, int quantity)
        {
            Member member = GetMemberByID(memberId);
            if (member == null)
                throw new ArgumentException("Member not found.");

            Event evt = GetEventByID(eventId);
            if (evt == null)
                throw new ArgumentException("Event not found.");

            if (quantity <= 0)
                throw new InvalidBookingException("Quantity must be greater than zero.");

            // Check if member has booked this event (simple check)
            var memberBookings = _transactions.Where(t => 
                t.MemberID == memberId && 
                t.EventID == eventId && 
                t.TransactionType == "Booking"
            ).ToList();

            if (memberBookings.Count == 0)
                throw new InvalidBookingException("Member has no bookings for this event.");

            // Calculate refund
            decimal refundAmount = quantity * evt.TicketPrice;

            // Return tickets to event
            if (!evt.CancelTickets(quantity))
                throw new InvalidBookingException("Cannot cancel requested number of tickets.");

            // Refund member
            member.UpdateBalance(refundAmount);

            // Record transaction
            Transaction transaction = new Transaction(
                _nextTransactionID++,
                memberId,
                member.Name,
                eventId,
                evt.Name,
                quantity,
                "Cancellation",
                refundAmount,
                DateTime.Now
            );
            _transactions.Add(transaction);

            // Raise event
            // TEACHING: The BookingCancelled handler uses BookingEventArgs, so we
            // pass the refund as AmountPaid and the cancelled quantity as TicketsBooked.
            BookingEventArgs args = new BookingEventArgs(
                memberId, evt.Name, quantity, refundAmount, DateTime.Now
            );
            BookingCancelled?.Invoke(args);
        }

        // ==========================================
        // TRANSACTION OPERATIONS
        // ==========================================

        /// <summary>
        /// Gets all transactions.
        /// </summary>
        public List<Transaction> GetAllTransactions()
        {
            return new List<Transaction>(_transactions);
        }

        /// <summary>
        /// Gets transactions for a specific member.
        /// </summary>
        public List<Transaction> GetMemberTransactions(int memberId)
        {
            return _transactions.Where(t => t.MemberID == memberId).ToList();
        }

        /// <summary>
        /// Gets transactions for a specific event.
        /// </summary>
        public List<Transaction> GetEventTransactions(int eventId)
        {
            return _transactions.Where(t => t.EventID == eventId).ToList();
        }

        // ==========================================
        // ADMINISTRATOR OPERATIONS
        // ==========================================

        /// <summary>
        /// Gets all administrators.
        /// </summary>
        public List<Administrator> GetAllAdministrators()
        {
            return new List<Administrator>(_administrators);
        }

        /// <summary>
        /// Gets an administrator by ID.
        /// </summary>
        public Administrator GetAdministratorByID(int adminId)
        {
            return _administrators.FirstOrDefault(a => a.PersonID == adminId);
        }
    }
}
