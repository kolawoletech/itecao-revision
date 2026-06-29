using System;

namespace Revision.Models
{
    /// <summary>
    /// Represents an Administrator in the event ticketing system.
    /// Inherits from Person and adds administrator-specific functionality.
    /// 
    /// INHERITANCE TEACHING NOTES:
    /// - Administrator extends Person: Administrator IS-A Person
    /// - Inherits all properties and methods from Person (PersonID, Name, Email, etc.)
    /// - Can override virtual methods (like GetInfo())
    /// - Adds admin-specific properties (AccessLevel, Permissions)
    /// 
    /// MULTIPLE DERIVED CLASSES FROM ONE BASE:
    /// Shows how a single base class (Person) can be extended in different ways:
    ///
    ///         Person (base)
    ///        /     \
    ///     Member   Administrator
    ///
    /// This is practical OOP: Common attributes in base, specialized in derived classes.
    /// </summary>
    public class Administrator : Person
    {
        /// <summary>
        /// Enumeration for administrator access levels.
        /// 
        /// ENUM TEACHING NOTES:
        /// - Enumeration: Named constants grouped together
        /// - Prevents typos (can't type wrong access level)
        /// - Makes code more readable than strings
        /// - Type-safe: compiler checks valid values
        /// - Commonly used for status, levels, categories
        /// </summary>
        public enum AccessLevel
        {
            /// <summary>Limited administrative access.</summary>
            Operator = 1,

            /// <summary>Full administrative access.</summary>
            Administrator = 2
        }

        /// <summary>
        /// Gets or sets the administrator's access level.
        /// </summary>
        public AccessLevel PermissionLevel { get; set; }

        /// <summary>
        /// Gets the number of events this administrator has created.
        /// </summary>
        private int _eventsCreated;

        /// <summary>
        /// Gets the count of events created by this administrator.
        /// </summary>
        public int EventsCreated
        {
            get { return _eventsCreated; }
            set { _eventsCreated = value; }
        }

        /// <summary>
        /// Initialises a new instance of the Administrator class.
        /// 
        /// CONSTRUCTOR TEACHING:
        /// - Uses base() to call Person constructor
        /// - Initialises Administrator-specific properties
        /// - Ensures parent class is properly set up before child logic
        /// </summary>
        /// <param name="personID">Unique identifier.</param>
        /// <param name="name">Administrator's name.</param>
        /// <param name="email">Administrator's email.</param>
        /// <param name="permissionLevel">Level of administrative access.</param>
        public Administrator(int personID, string name, string email, AccessLevel permissionLevel)
            : base(personID, name, email)
        {
            PermissionLevel = permissionLevel;
            _eventsCreated = 0;
        }

        /// <summary>
        /// Increments the count of events created by this administrator.
        /// </summary>
        public void IncrementEventsCreated()
        {
            _eventsCreated++;
        }

        /// <summary>
        /// Determines if this administrator has permission to perform a specific action.
        /// 
        /// TEACHING NOTES - Role-based Access Control:
        /// - Different permission levels have different capabilities
        /// - Demonstrates if-else logic based on enum values
        /// - Real applications use more sophisticated permission systems
        /// </summary>
        /// <param name="action">The action to check.</param>
        /// <returns>True if admin has permission; otherwise false.</returns>
        public bool HasPermission(string action)
        {
            // Admins can always perform all actions
            if (PermissionLevel == AccessLevel.Administrator)
                return true;

            // Operators have limited permissions
            if (PermissionLevel == AccessLevel.Operator)
            {
                // TEACHING: Operators can view but not delete
                return action != "DeleteEvent";
            }

            return false;
        }

        /// <summary>
        /// Overrides GetInfo() to show administrator-specific details.
        /// </summary>
        public override string GetInfo()
        {
            string parentInfo = base.GetInfo();
            return $"{parentInfo}\n\nAdministrator Details:\nAccess Level: {PermissionLevel}\nEvents Created: {EventsCreated}";
        }

        /// <summary>
        /// Returns a string representation of the Administrator.
        /// </summary>
        public override string ToString()
        {
            return $"{base.ToString()} | Access: {PermissionLevel} | Events Created: {EventsCreated}";
        }
    }
}
