using System;

namespace Revision.Models
{
    /// <summary>
    /// Represents a transaction in the booking system.
    /// Records details of every booking and cancellation.
    /// 
    /// TRANSACTION TEACHING:
    /// - Captures the "who, what, when, how much" of every booking
    /// - Immutable record (created once, never modified)
    /// - Used for audit trail and reporting
    /// - Demonstrates DateTime and decimal usage
    /// - Shows practical application of classes
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Gets the unique transaction ID.
        /// </summary>
        public int TransactionID { get; set; }

        /// <summary>
        /// Gets the member who made the transaction.
        /// </summary>
        public int MemberID { get; set; }

        /// <summary>
        /// Gets the member's name (for display).
        /// </summary>
        public string MemberName { get; set; }

        /// <summary>
        /// Gets the event ID involved in the transaction.
        /// </summary>
        public int EventID { get; set; }

        /// <summary>
        /// Gets the event name (for display).
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// Gets the number of tickets in the transaction.
        /// </summary>
        public int TicketQuantity { get; set; }

        /// <summary>
        /// Gets the transaction type (Booking or Cancellation).
        /// </summary>
        public string TransactionType { get; set; } // "Booking" or "Cancellation"

        /// <summary>
        /// Gets the total amount involved.
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Gets the date and time of the transaction.
        /// </summary>
        public DateTime TransactionDate { get; set; }

        /// <summary>
        /// Initialises a new instance of the Transaction class.
        /// </summary>
        public Transaction(int transactionID, int memberID, string memberName, int eventID, 
                          string eventName, int ticketQuantity, string transactionType, 
                          decimal amount, DateTime transactionDate)
        {
            TransactionID = transactionID;
            MemberID = memberID;
            MemberName = memberName;
            EventID = eventID;
            EventName = eventName;
            TicketQuantity = ticketQuantity;
            TransactionType = transactionType;
            Amount = amount;
            TransactionDate = transactionDate;
        }

        /// <summary>
        /// Returns a string representation of the transaction.
        /// </summary>
        public override string ToString()
        {
            return $"ID: {TransactionID} | {TransactionType} | {MemberName} | " +
                   $"{EventName} | {TicketQuantity} tickets | R{Amount:N2} | " +
                   $"{TransactionDate:dd/MM/yyyy HH:mm}";
        }
    }
}
