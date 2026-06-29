using System;
using System.Text;

namespace Revision.Models
{
    /// <summary>
    /// Represents a Member in the event ticketing system.
    /// Inherits from Person and adds member-specific functionality.
    /// 
    /// INHERITANCE TEACHING NOTES:
    /// - Member extends Person: Member IS-A Person
    /// - Inherits all properties and methods from Person
    /// - Can override virtual methods from Person
    /// - Can add new properties (Balance) unique to Member
    /// - Demonstrates practical inheritance usage
    /// 
    /// WHY INHERITANCE?
    /// - Code reuse: Don't duplicate Name, Email, PersonID
    /// - Consistency: All persons have common properties
    /// - Polymorphism: Treat Member as Person when needed
    /// - Extensibility: Easy to add Member-specific features
    /// 
    /// CLASS HIERARCHY:
    ///     Person (base class)
    ///        ↓
    ///     Member (derived class)
    /// </summary>
    public class Member : Person
    {
        /// <summary>
        /// The account balance for this member (in currency units).
        /// 
        /// TEACHING: readonly field
        /// - Can only be set in constructor or field initialiser
        /// - Prevents accidental assignment after creation
        /// - Balance is only modified through specific methods (e.g., UpdateBalance)
        /// </summary>
        private decimal _balance;

        /// <summary>
        /// Gets or sets the member's account balance.
        /// </summary>
        public decimal Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }

        /// <summary>
        /// Gets the membership status (always active for members).
        /// 
        /// TEACHING: const keyword
        /// - Compile-time constant (value must be known at compile time)
        /// - Cannot be changed during runtime
        /// - Useful for fixed configuration values
        /// 
        /// const VS readonly:
        /// - const: Value known at compile time, embedded in IL code
        /// - readonly: Value known at runtime, can be set once
        /// </summary>
        public const string MEMBERSHIP_STATUS = "Active";

        /// <summary>
        /// Initialises a new instance of the Member class.
        /// 
        /// CONSTRUCTOR TEACHING NOTES - base KEYWORD:
        /// - base(personID, name, email) calls the parent class (Person) constructor
        /// - Ensures parent class is properly initialised
        /// - Don't duplicate parent initialisation code
        /// - Always call base constructor before adding member-specific logic
        /// 
        /// WHY base IS IMPORTANT:
        /// ❌ Wrong: Trying to initialise Name directly
        /// ✅ Correct: Using base() to initialise parent properties
        /// </summary>
        /// <param name="personID">Unique identifier.</param>
        /// <param name="name">Member's name.</param>
        /// <param name="email">Member's email.</param>
        /// <param name="initialBalance">Starting account balance.</param>
        public Member(int personID, string name, string email, decimal initialBalance)
            : base(personID, name, email) // Call parent constructor using base keyword
        {
            _balance = initialBalance;
        }

        /// <summary>
        /// Updates the member's balance by a specified amount.
        /// 
        /// TEACHING NOTES:
        /// - Public method provides controlled modification
        /// - Encapsulation: Direct Balance modification could be misused
        /// - This method can include validation or logging
        /// - Demonstrates why properties + methods are better than public fields
        /// </summary>
        /// <param name="amount">Amount to add (positive) or subtract (negative).</param>
        /// <exception cref="InvalidOperationException">Thrown if balance would become negative.</exception>
        public void UpdateBalance(decimal amount)
        {
            // TEACHING: Validation ensures business rules are maintained
            if (_balance + amount < 0)
            {
                throw new InvalidOperationException("Balance cannot go below zero.");
            }
            _balance += amount;
        }

        /// <summary>
        /// Determines if the member has sufficient balance for a booking.
        /// 
        /// VALIDATION TEACHING:
        /// - Separates validation logic from actual booking
        /// - Reusable: Can be called before booking attempt
        /// - Makes code more readable and testable
        /// </summary>
        /// <param name="requiredAmount">The amount needed.</param>
        /// <returns>True if member has sufficient balance; otherwise false.</returns>
        public bool HasSufficientBalance(decimal requiredAmount)
        {
            return _balance >= requiredAmount;
        }

        /// <summary>
        /// Override of GetInfo() from Person base class.
        /// 
        /// POLYMORPHISM TEACHING NOTES - override KEYWORD:
        /// - Overrides the virtual GetInfo() method from Person
        /// - Provides Member-specific information
        /// - Notice: Same signature, different implementation
        /// - This is runtime polymorphism in action
        /// 
        /// CALLING PARENT METHOD with base KEYWORD:
        /// - base.GetInfo() calls the parent implementation
        /// - Avoids code duplication
        /// - Builds on parent functionality
        /// 
        /// WHEN TO OVERRIDE:
        /// - When subclass needs different behaviour
        /// - Always call base method if adding to it
        /// - Don't completely replace logic unless necessary
        /// </summary>
        /// <returns>Member information including balance.</returns>
        public override string GetInfo()
        {
            // TEACHING: Using base.GetInfo() to get parent information
            string parentInfo = base.GetInfo();
            
            // Then add Member-specific information
            return $"{parentInfo}\n\nMember Account:\nBalance: R{Balance:N2}\nStatus: {MEMBERSHIP_STATUS}";
        }

        /// <summary>
        /// Returns a string representation of the Member for display.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()} | Balance: R{Balance:N2}";
        }
    }
}
