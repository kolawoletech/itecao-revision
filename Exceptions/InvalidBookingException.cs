using System;

namespace Revision.Exceptions
{
    /// <summary>
    /// Custom exception thrown when a booking request is invalid.
    /// This can occur when:
    /// - Negative quantity requested
    /// - More tickets requested than available
    /// - Invalid event selected
    /// 
    /// TEACHING NOTES:
    /// - Demonstrates when custom exceptions are appropriate
    /// - Improves readability of catch blocks
    /// - Enables specific error responses in UI
    /// </summary>
    public class InvalidBookingException : Exception
    {
        /// <summary>
        /// Initialises a new instance of the InvalidBookingException
        /// with a default error message.
        /// </summary>
        public InvalidBookingException()
            : base("The booking request is invalid.")
        {
        }

        /// <summary>
        /// Initialises a new instance of the InvalidBookingException
        /// with a custom error message.
        /// </summary>
        /// <param name="message">The error message describing what makes the booking invalid.</param>
        public InvalidBookingException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Initialises a new instance of the InvalidBookingException
        /// with a custom message and inner exception.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="innerException">The inner exception that caused this exception.</param>
        public InvalidBookingException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
