using System;

namespace Revision.Interfaces
{
    /// <summary>
    /// Interface for objects that can be booked.
    /// 
    /// INTERFACES TEACHING NOTES:
    /// =============================
    /// 
    /// WHAT IS AN INTERFACE?
    /// - Contract: Specifies what methods/properties a class MUST implement
    /// - Definition: Only method signatures, no implementation
    /// - No state (fields): Only behaviour (methods) and properties
    /// - Multiple inheritance: Class can implement multiple interfaces
    /// 
    /// WHY USE INTERFACES?
    /// - Define consistent behaviour across different classes
    /// - Enables polymorphism: Different implementations, same interface
    /// - Makes code flexible and testable
    /// - Allows loose coupling between classes
    /// 
    /// INTERFACE VS ABSTRACT CLASS:
    /// ┌──────────────────────────────┬──────────────────────────┐
    /// │ INTERFACE                    │ ABSTRACT CLASS           │
    /// ├──────────────────────────────┼──────────────────────────┤
    /// │ All members abstract          │ Can have concrete methods│
    /// │ No implementation             │ Can have implementation  │
    /// │ No state (no fields)          │ Can have fields          │
    /// │ Multiple inheritance OK       │ Single inheritance only  │
    /// │ public only (C# 8+ has more)  │ Can be private/protected │
    /// │ Represents capability         │ Represents relationship  │
    /// │ "Can do" (implements)         │ "Is a" (inherits from)   │
    /// └──────────────────────────────┴──────────────────────────┘
    /// 
    /// COMMON EXAM QUESTION:
    /// "Should you use an interface or abstract class?"
    /// Answer: Use abstract class for "IS-A" relationships (Person -> Member)
    ///         Use interface for "CAN-DO" capabilities (BookTickets capability)
    /// 
    /// INTERFACE NAMING CONVENTION:
    /// - Start with 'I' prefix (IBookable, IComparable, IEnumerable)
    /// - Describes capability (usually adjective-like)
    /// </summary>
    public interface IBookable
    {
        /// <summary>
        /// Gets the name/title of the bookable item.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the price per ticket.
        /// </summary>
        decimal TicketPrice { get; }

        /// <summary>
        /// Attempts to book tickets for this event.
        /// 
        /// INTERFACE METHOD TEACHING:
        /// - Only signature, no body { }
        /// - Implementing class must provide the implementation
        /// - Return type, parameters must match exactly
        /// - Can return void or any type
        /// </summary>
        /// <param name="quantity">Number of tickets to book.</param>
        /// <returns>True if booking successful; otherwise false.</returns>
        bool BookTickets(int quantity);

        /// <summary>
        /// Attempts to cancel/refund tickets.
        /// </summary>
        /// <param name="quantity">Number of tickets to cancel.</param>
        /// <returns>True if cancellation successful; otherwise false.</returns>
        bool CancelTickets(int quantity);

        /// <summary>
        /// Gets the current available ticket count.
        /// </summary>
        /// <returns>Number of tickets still available.</returns>
        int GetAvailableTickets();
    }
}
