using System;

namespace Revision.Models
{
    /// <summary>
    /// Base class representing a person in the event ticketing system.
    /// 
    /// TEACHING NOTES - OOP CONCEPTS:
    /// 1. ABSTRACTION: Person encapsulates common attributes of any person
    /// 2. ENCAPSULATION: Fields are private; accessed via properties
    /// 3. INHERITANCE: Person is the parent class for Member and Administrator
    /// 4. METHODS: Define behaviour common to all persons
    /// 5. CONSTRUCTOR: Initialises object state when created
    /// 
    /// WHY THIS DESIGN?
    /// - Avoids code duplication between Member and Administrator
    /// - Makes changes in one place (maintains all subclasses)
    /// - Demonstrates inheritance hierarchy
    /// - Shows virtual methods for polymorphism
    /// 
    /// COMMON EXAM MISTAKES:
    /// ❌ Making fields public: public string Name;
    /// ✅ Using properties: public string Name { get; private set; }
    /// 
    /// ❌ Forgetting 'virtual' keyword before method you want to override
    /// ✅ Mark overridable methods as 'virtual'
    /// </summary>
    public class Person
    {
        // TEACHING: Private fields store data; not accessible from outside
        private string _name;
        private string _email;
        private DateTime _createdDate;

        /// <summary>
        /// Gets or sets the person's name.
        /// 
        /// PROPERTY TEACHING NOTES:
        /// - Encapsulation: Controls access to internal state
        /// - Get accessor returns the value
        /// - Set accessor allows modification (with or without validation)
        /// - Properties look like fields but behave like methods
        /// </summary>
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        /// <summary>
        /// Gets or sets the person's email address.
        /// </summary>
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        /// <summary>
        /// Gets the date and time when this person was created.
        /// Note: Only a getter (read-only) - cannot be changed after creation.
        /// 
        /// TEACHING: readonly property demonstrates immutability
        /// Once created, the creation date should never change
        /// </summary>
        public DateTime CreatedDate
        {
            get { return _createdDate; }
        }

        /// <summary>
        /// Gets or sets the person's unique ID.
        /// </summary>
        public int PersonID { get; set; }

        /// <summary>
        /// Initialises a new instance of the Person class.
        /// 
        /// CONSTRUCTOR TEACHING NOTES:
        /// - Called automatically when 'new Person()' is used
        /// - Initialises object state to valid values
        /// - This is why PersonID is required
        /// - _createdDate is set automatically (demonstrates automatic property setup)
        /// </summary>
        /// <param name="personID">Unique identifier for this person.</param>
        /// <param name="name">The person's full name.</param>
        /// <param name="email">The person's email address.</param>
        public Person(int personID, string name, string email)
        {
            PersonID = personID;
            _name = name;
            _email = email;
            _createdDate = DateTime.Now;
        }

        /// <summary>
        /// Returns a string representation of the Person.
        /// 
        /// TEACHING NOTES - ToString() OVERRIDE:
        /// - Every class inherits ToString() from object base class
        /// - Default: prints class name (not useful)
        /// - Override to return meaningful information
        /// - Used automatically when printing object (e.g., MessageBox.Show(person))
        /// - Makes debugging easier
        /// </summary>
        /// <returns>A formatted string containing person details.</returns>
        public override string ToString()
        {
            return $"ID: {PersonID} | Name: {Name} | Email: {Email}";
        }

        /// <summary>
        /// Returns information about this person for display purposes.
        /// This is a virtual method, meaning subclasses can override it
        /// to provide more specialised information.
        /// 
        /// VIRTUAL KEYWORD TEACHING:
        /// - Allows subclasses to override the method
        /// - Enables polymorphism: different behaviour for different types
        /// - Without 'virtual', the method cannot be overridden
        /// 
        /// COMMON EXAM MISTAKE:
        /// ❌ public string GetInfo() - Cannot be overridden
        /// ✅ public virtual string GetInfo() - Can be overridden
        /// </summary>
        /// <returns>A detailed description of this person.</returns>
        public virtual string GetInfo()
        {
            return $"Person: {Name}\nEmail: {Email}\nCreated: {CreatedDate:dd/MM/yyyy HH:mm}";
        }

        /// <summary>
        /// Validates the person's email address format.
        /// 
        /// VALIDATION TEACHING:
        /// - Demonstrates basic email format validation
        /// - Uses String.Contains() to check for '@' symbol
        /// - Real applications use Regex for proper validation
        /// - Shows why validation is important in business logic
        /// </summary>
        /// <returns>True if email appears valid; otherwise false.</returns>
        public virtual bool IsEmailValid()
        {
            // TEACHING COMMENT: Simple validation for teaching purposes
            // Real-world: use System.ComponentModel.DataAnnotations or Regex
            return !string.IsNullOrEmpty(Email) && Email.Contains("@");
        }
    }
}
