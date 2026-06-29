using System;
using Revision.Delegates;

namespace Revision.Delegates
{
    /// <summary>
    /// DELEGATES & EVENTS TEACHING SECTION
    /// ====================================
    /// 
    /// PART 1: WHAT PROBLEM DO DELEGATES SOLVE?
    /// ==========================================
    /// 
    /// SCENARIO: You want code to run when something happens, but you don't know
    /// WHAT code in advance. The person using your code will decide.
    /// 
    /// REAL-WORLD ANALOGY - Restaurant Orders:
    /// - Customer places order (event raised)
    /// - Multiple people may respond: Chef (prepares food), Cashier (charges card)
    /// - Each person has their own method
    /// - All methods called when order is placed
    /// 
    /// Another analogy - Fire Alarm:
    /// - When fire alarm goes off (event), different things happen
    /// - Fire department called, building evacuated, sprinklers activated
    /// - All triggered by the same event
    /// - No hardcoded dependencies between alarm and responders
    /// 
    /// DELEGATES = METHOD POINTERS
    /// - Delegate is a type-safe function pointer
    /// - Allows passing methods as parameters
    /// - Can invoke delegates like methods: myDelegate(parameter)
    /// 
    /// ====================================
    /// PART 2: DELEGATES (Basic Syntax)
    /// ====================================
    /// 
    /// SYNTAX:
    /// public delegate returnType DelegateName(parameter types);
    ///
    /// EXAMPLE:
    /// public delegate void BookingHandler(string message);
    ///                ↓              ↓         ↓
    ///           return type    delegate name  parameters
    /// 
    /// WHAT DOES THIS MEAN?
    /// "BookingHandler is a type that represents any method
    ///  that takes a string and returns void"
    /// 
    /// USAGE:
    /// BookingHandler myDelegate = ConsoleLog;  // Point to ConsoleLog method
    /// myDelegate("Booking successful");        // Call through delegate
    /// 
    /// COMMON EXAM MISTAKE:
    /// ❌ BookingHandler myDelegate = ConsoleLog();    // Wrong: calls method
    /// ✅ BookingHandler myDelegate = ConsoleLog;      // Correct: assigns method
    /// 
    /// MEMORY FLOW:
    /// 1. Delegate defined: BookingHandler type exists
    /// 2. Delegate assigned: myDelegate points to method in memory
    /// 3. Delegate invoked: myDelegate() calls the method it points to
    /// </summary>
    public delegate void BookingNotificationHandler(BookingEventArgs e);

    /// <summary>
    /// Custom event for account updates.
    /// </summary>
    public delegate void AccountUpdateHandler(string message);

    /// <summary>
    /// MULTICAST DELEGATES TEACHING:
    /// =============================
    /// 
    /// Delegates can point to MULTIPLE methods.
    /// When invoked, ALL methods are called in order.
    /// 
    /// EXAMPLE:
    /// BookingNotificationHandler notify = SendEmail;
    /// notify += SendSMS;          // Add another method (+=)
    /// notify += LogToDatabase;    // Add another method
    /// 
    /// notify(args);  // Calls SendEmail, SendSMS, LogToDatabase in sequence
    /// 
    /// OPERATORS:
    /// += adds method to delegate chain
    /// -= removes method from delegate chain
    /// 
    /// This is how Events work internally!
    /// Events use delegates under the hood.
    /// 
    /// COMMON MISTAKE:
    /// ❌ notify = SendSMS;  // Replaces SendEmail (wrong!)
    /// ✅ notify += SendSMS; // Adds to the chain (correct!)
    /// </summary>

    /// <summary>
    /// DELEGATES IN TEACHING SUMMARY:
    /// 
    /// Core Concepts:
    /// 1. Delegates are type-safe method pointers
    /// 2. Declare with: public delegate returnType Name(parameters);
    /// 3. Assign methods: myDelegate = MyMethod;
    /// 4. Invoke: myDelegate(args);
    /// 5. Chain multiple: myDelegate += AnotherMethod;
    /// 
    /// Why Delegates Matter:
    /// - Enable loose coupling (publisher doesn't know about subscribers)
    /// - Allow callbacks (execute method when something happens)
    /// - Foundation for Events (C#'s standardised delegates)
    /// - Used by ALL frameworks (Windows Forms, ASP.NET, etc.)
    /// 
    /// Delegates vs Events:
    /// - Delegate: The type (like int, string)
    /// - Event: Instance of delegate with restrictions (like variable)
    /// - Event is safer: Can only invoke from declaring class
    /// - Delegate can be invoked or reassigned from anywhere
    /// 
    /// PREDICT-THE-OUTPUT EXAM QUESTION:
    /// 
    /// void ShowMessage(string msg) => Console.WriteLine(msg);
    /// void DisplayMessage(string msg) => Console.WriteLine("Message: " + msg);
    /// 
    /// BookingHandler handler = ShowMessage;
    /// handler += DisplayMessage;
    /// handler("Hello");
    /// 
    /// Output:
    /// Hello
    /// Message: Hello
    /// 
    /// (Both methods called because handler is multicast)
    /// </summary>
}
