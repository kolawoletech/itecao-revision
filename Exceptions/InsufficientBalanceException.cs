using System;

namespace Revision.Exceptions
{
    /// <summary>
    /// Custom exception thrown when a member attempts to book tickets
    /// but has insufficient balance to complete the transaction.
    /// 
    /// TEACHING NOTES:
    /// - Custom exceptions inherit from Exception
    /// - Used for specific business logic scenarios
    /// - Makes error handling more meaningful and readable
    /// - Allows differentiation between different error types
    /// </summary>
    public class InsufficientBalanceException : Exception
    {
        /// <summary>
        /// Initialises a new instance of the InsufficientBalanceException
        /// with a default error message.
        /// </summary>
        public InsufficientBalanceException()
            : base("Insufficient balance to complete this booking.")
        {
        }

        /// <summary>
        /// Initialises a new instance of the InsufficientBalanceException
        /// with a custom error message.
        /// </summary>
        /// <param name="message">The error message describing the exception.</param>
        public InsufficientBalanceException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initialises a new instance of the InsufficientBalanceException
        /// with a custom message and inner exception.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="innerException">The inner exception that caused this exception.</param>
        public InsufficientBalanceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
