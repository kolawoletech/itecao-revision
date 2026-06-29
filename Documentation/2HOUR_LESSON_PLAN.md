═══════════════════════════════════════════════════════════════════════════════
  BEGINNER C# - 2 HOUR EXAM REVISION LESSON PLAN
  Eduvos Final Examination (3 July 2026)
═══════════════════════════════════════════════════════════════════════════════

TARGET AUDIENCE: Beginner C# Students preparing for final exam
DURATION: 120 minutes
TOOLS: Visual Studio, Event Ticketing System Project, Collections Playground

═══════════════════════════════════════════════════════════════════════════════
  PART 1: ICEBREAKER & OVERVIEW (5 minutes)
═══════════════════════════════════════════════════════════════════════════════

OBJECTIVES:
  - Settle nerves about exam
  - Show what we'll cover
  - Demonstrate the application

ACTIVITIES:
  1. Welcome & Reassurance (2 min)
     "You've learned a LOT. We'll revise the most important topics.
      The exam tests practical understanding, not trick questions."

  2. Show Event Ticketing Application (2 min)
     - Demo: Login → Browse Events → Book Tickets
     - Explain: "This app demonstrates almost every topic you'll be tested on"

  3. Explain Structure (1 min)
     "Next 2 hours: OOP → Collections → Delegates/Events → Forms → Practice"

═══════════════════════════════════════════════════════════════════════════════
  PART 2: OBJECT-ORIENTED PROGRAMMING DEEP DIVE (20 minutes)
═══════════════════════════════════════════════════════════════════════════════

TOPICS TO COVER:
  ✓ Classes and Objects
  ✓ Inheritance (Person → Member, Administrator)
  ✓ Virtual & Override
  ✓ Properties & Encapsulation
  ✓ Constructors & this/base

TIME BREAKDOWN:
  - Explain Classes (3 min)
  - Live Coding: Create Class (3 min)
  - Explain Inheritance (3 min)
  - Show Person/Member/Admin hierarchy (3 min)
  - Common Mistakes & Exam Questions (5 min)

LIVE CODING ACTIVITY:
  
  1. Show Person class structure in IDE
     Point out: Fields, Properties, Constructor
     
  2. Explain each part:
     "These private fields (_name, _email) store data
      These properties (Name, Email) control access
      This constructor initialises the object when created"

  3. Show Member extends Person
     "Member IS-A Person - inheritance relationship
      Look at the : base() call - that's calling parent constructor"

  4. Override GetInfo()
     "GetInfo is virtual in Person - can override
      Notice: base.GetInfo() calls parent implementation
      This avoids code duplication"

INTERACTIVE QUESTION:
  Q: "If Person constructor requires (id, name, email),
      what do you pass when creating Member?"
  A: "You use base() to pass to Person constructor,
      then set Member-specific properties"

COMMON EXAM QUESTIONS:
  1. "What's the difference between private, public, and protected?"
     ANS: Private - only class; Public - anywhere; Protected - class + subclasses

  2. "Why use properties instead of public fields?"
     ANS: Properties allow validation, logic, read-only access

  3. "What does 'virtual' mean?"
     ANS: Method can be overridden in subclasses

COMMON MISTAKES TO AVOID:
  ❌ Forgetting 'new' keyword when creating object
  ✅ Member m = new Member(1000, "John", "john@email.com", 5000);

  ❌ Forgetting 'virtual' keyword
  ✅ public virtual string GetInfo() { }

  ❌ Forgetting base.GetInfo() in override
  ✅ Always call parent when building on parent functionality

═══════════════════════════════════════════════════════════════════════════════
  PART 3: COLLECTIONS DEEP DIVE (30 minutes)
═══════════════════════════════════════════════════════════════════════════════

PRIORITY: ⭐⭐⭐ Students struggled most with this!

TOPICS:
  1. Arrays (5 min)
     - Declaration, initialisation, access
     - Advantages: Simple, fixed size, fast access
     - Disadvantages: Fixed size, hard to insert/remove

  2. List<T> (5 min)
     - Why List is preferred over Array
     - Methods: Add, Remove, Contains, Clear
     - Why generic (List<T>) is better than ArrayList

  3. Stack (5 min)
     - LIFO concept with real-world analogy (browser back button)
     - Push, Pop, Peek operations
     - Show visual diagram

  4. Queue (5 min)
     - FIFO concept (waiting in line)
     - Enqueue, Dequeue, Peek operations
     - Show visual diagram

  5. Dictionary (5 min)
     - Key-value pairs (phone book analogy)
     - Fast lookup by key
     - ContainsKey, Add, Remove

TIME BREAKDOWN:
  Theory & Diagrams: 15 min
  Collections Playground Demo: 10 min
  Student Practice: 5 min

TEACHING APPROACH:

  Step 1: Draw diagrams on board
  
  LIST:        STACK:            QUEUE:
  [ ][ ][ ]    Top→ [ ] ←Push    Front→ [ ][ ][ ] ←Back
  [ ][ ][ ]        [ ] ←Pop        Dequeue from front
  Random       [ ]                 Enqueue to back
  Access       LIFO                FIFO

  Step 2: Real-world analogies
  
  STACK:
  - Browser back button: Last page visited, go back to it
  - Undo feature: Last action performed, undo it
  - Plates in cafeteria: Take top plate
  
  QUEUE:
  - Waiting at bank: First person waited longest, serve them first
  - Printer queue: First document in, print first
  - Drive-through: First car in line gets served first

  Step 3: Collections Playground Demo
  
  Open CollectionsPlaygroundForm
  
  1. List Demo:
     - Add items: "Apple", "Banana", "Cherry"
     - Show Add, Remove, Contains, Clear buttons
     - Demonstrate: "Contains 'Apple'?" → true
     
  2. Stack Demo:
     - Push: "Page1", "Page2", "Page3"
     - Visual shows: Top is "Page3"
     - Pop: removes "Page3", shows "Page2"
     - Point out: "This is browser back button behavior!"
     
  3. Queue Demo:
     - Enqueue: "Customer1", "Customer2", "Customer3"
     - Visual shows: Front is "Customer1"
     - Dequeue: removes "Customer1", next is "Customer2"
     - Point out: "This is waiting in line!"
     
  4. Dictionary Demo:
     - Add pairs: ("John" → 25), ("Alice" → 30)
     - Lookup: "Find John's age" → 25
     - Fast lookup shown visually

PREDICT-THE-OUTPUT QUESTIONS:

  Q1: Stack<int> s = new Stack<int>();
      s.Push(1); s.Push(2); s.Push(3);
      Console.WriteLine(s.Pop());
      Console.WriteLine(s.Pop());
      
  A: 3
     2

  Q2: Queue<string> q = new Queue<string>();
      q.Enqueue("A"); q.Enqueue("B"); q.Enqueue("C");
      Console.WriteLine(q.Dequeue());
      Console.WriteLine(q.Peek());
      
  A: A
     B

  Q3: List<int> list = new List<int> {1, 2, 3};
      list.Remove(2);
      Console.WriteLine(list.Count);
      Console.WriteLine(list[1]);
      
  A: 2
     3

COMMON EXAM QUESTIONS:

  1. "Difference between List and Array?"
     ANS: List is dynamic, Array is fixed size.
          List easier to add/remove, Array faster access.

  2. "When would you use Stack instead of List?"
     ANS: When you need LIFO behavior (undo, back button).

  3. "When would you use Queue?"
     ANS: When you need FIFO behavior (waiting in line, printer queue).

  4. "Difference between Pop() and Peek()?"
     ANS: Pop removes and returns. Peek just returns.

  5. "What's the purpose of Dictionary?"
     ANS: Fast lookup of values by key (instead of searching).

═══════════════════════════════════════════════════════════════════════════════
  PART 4: DELEGATES & EVENTS DEEP DIVE (30 minutes)
═══════════════════════════════════════════════════════════════════════════════

PRIORITY: ⭐⭐⭐ Students struggled with this too!

TEACHING STRATEGY: Start with problem → Show solution

PROBLEM STATEMENT:
  "We want code to run when a booking happens, but we don't know what code yet.
   Different systems might want to log, email, SMS, or update database.
   How do we allow this flexibility?"

REAL-WORLD ANALOGY:

  RESTAURANT ORDERS:
  1. Customer places order (EVENT)
  2. Chef sees order → makes food (SUBSCRIBER 1)
  3. Cashier sees order → charges card (SUBSCRIBER 2)
  4. Waiter sees order → delivers food (SUBSCRIBER 3)
  
  Multiple actions, one trigger.
  Each person doesn't know about others.
  
  FIRE ALARM:
  1. Fire detected (EVENT)
  2. Sprinklers activate (SUBSCRIBER 1)
  3. Alarm sounds (SUBSCRIBER 2)
  4. Emergency services called (SUBSCRIBER 3)

PART 4A: DELEGATES (8 minutes)

WHAT IS A DELEGATE?
  - Method pointer (like C++ function pointers)
  - Type-safe way to pass methods around
  - Allows callback functions

DECLARATION:
  public delegate void BookingNotificationHandler(string message);
                 ↓               ↓
           return type      delegate type/name

"This says: I'm creating a type called BookingNotificationHandler
 that represents ANY method taking string and returning void"

USAGE:
  void SendEmail(string msg) { /* send email */ }
  void LogToFile(string msg) { /* log to file */ }
  
  BookingNotificationHandler notify = SendEmail;
  notify("Booking successful");  // Calls SendEmail
  
  notify = LogToFile;
  notify("Booking successful");  // Now calls LogToFile

MULTICAST DELEGATES:
  BookingNotificationHandler notify = SendEmail;
  notify += LogToFile;  // += adds method
  notify += SendSMS;    // Add another
  
  notify("Booking successful");  // Calls ALL three methods!

CODE ON BOARD:
  // Declare delegate type
  public delegate void MyDelegate(string msg);
  
  // Methods that match delegate signature
  static void Method1(string msg) { Console.WriteLine("Method1: " + msg); }
  static void Method2(string msg) { Console.WriteLine("Method2: " + msg); }
  
  // Usage
  MyDelegate d = Method1;      // Point to Method1
  d("Hello");                  // Calls Method1
  
  d += Method2;                // Add Method2
  d("Hello");                  // Calls BOTH

PART 4B: EVENTS (10 minutes)

WHAT'S AN EVENT?
  - Delegate with restrictions
  - Can only be raised from the class that declares it
  - Subscribers can only +=  and -=

ANALOGY: Delegate is like giving someone your phone number.
         Event is like having a published phone number.
         Anyone can call, but only specific people can change who answers.

DECLARATION:
  public event BookingNotificationHandler BookingSuccessful;
  
  (This is like: "I'm announcing an event that occurs
                  Subscribers can listen for it")

RAISING (PUBLISHING):
  BookingSuccessful?.Invoke("Booking completed!");
  
  (The ? is null-check: only invoke if subscribers exist)

SUBSCRIBING (FROM ANOTHER CLASS):
  dataStore.BookingSuccessful += LogBooking;
  
  private void LogBooking(BookingEventArgs e)
  {
      Console.WriteLine($"Booking logged: {e.EventName}");
  }

UNSUBSCRIBING:
  dataStore.BookingSuccessful -= LogBooking;

PART 4C: LIVE DEMO WITH APPLICATION (8 minutes)

SHOW IN CODE:
  1. BookingEventArgs class
     "This carries data about the event"
  
  2. BookingNotificationHandler delegate
     "This defines what methods can handle the event"
  
  3. DataStore.BookingSuccessful event
     "This is declared in DataStore"
     "When booking happens, this event is raised"
  
  4. MemberForm subscribes to event
     MemberForm_Load: _dataStore.BookingSuccessful += OnBookingSuccessful;
     
     "When booking happens, OnBookingSuccessful is called automatically"
  
  5. Live run through:
     - Member books event
     - Show code: _dataStore.BookTickets() raises event
     - Show: OnBookingSuccessful() runs
     - Show: lblLastTransaction updates

COMMON EXAM QUESTIONS:

  1. "What's the difference between delegates and events?"
     ANS: Event restricts who can raise/reassign.
          Delegate allows anyone to call and reassign.
          Use events for "something happened" notifications.

  2. "Why use delegates/events instead of direct method calls?"
     ANS: Loose coupling. Publisher doesn't know subscribers.
          Easy to add/remove subscribers.
          Better separation of concerns.

  3. "What's the difference between += and ="
     ANS: += adds to delegate chain (multicast).
          = replaces the entire chain.
          Always use += for events.

  4. "Why include EventArgs parameter?"
     ANS: Pass relevant data about event to subscribers.
          Allows subscribers to respond with event details.

PREDICT-THE-OUTPUT:

  Q1: delegate void MyDelegate(int x);
      
      void PrintDouble(int n) { Console.WriteLine(n * 2); }
      void PrintSquare(int n) { Console.WriteLine(n * n); }
      
      MyDelegate d = PrintDouble;
      d(5);
      d += PrintSquare;
      d(5);
      
  A: 10
     10
     25

═══════════════════════════════════════════════════════════════════════════════
  PART 5: WINDOWS FORMS REVIEW (15 minutes)
═══════════════════════════════════════════════════════════════════════════════

TOPICS:
  - Form lifecycle
  - Common controls
  - Event handlers
  - Naming conventions

FORM LIFECYCLE:
  1. Constructor → Form created, not visible
  2. Load event → About to display
  3. User interacts with controls
  4. Close/Closing events → Form closing
  5. Dispose → Resources freed

SHOW IN IDE:
  1. LoginForm structure
     - Designer.cs has InitializeComponent()
     - Creates all controls
     - Subscribes to events
  
  2. Controls in MemberForm
     - Label, TextBox, Button, ComboBox, DataGridView
     - Show what each property does
  
  3. Event handlers
     - btnLogin_Click: Gets data, validates, navigates
     - dgvTransactions mouse click
     - Point out: Small event handlers call reusable methods

WINDOWS FORMS BEST PRACTICES:
  ✓ Use proper control naming (btnSubmit, txtName, lblTitle)
  ✓ Keep event handlers small
  ✓ Call reusable methods from event handlers
  ✓ Validate input before using
  ✓ Use MessageBox for user feedback
  ✓ Update UI in thread-safe way

═══════════════════════════════════════════════════════════════════════════════
  PART 6: EXCEPTION HANDLING (10 minutes)
═══════════════════════════════════════════════════════════════════════════════

LIVE CODING:

  try
  {
      int age = int.Parse("invalid");  // Throws FormatException
  }
  catch(FormatException ex)
  {
      Console.WriteLine("Invalid format!");
  }
  catch(Exception ex)  // Catch-all
  {
      Console.WriteLine("Other error: " + ex.Message);
  }
  finally
  {
      Console.WriteLine("Cleanup");  // Always runs
  }

CUSTOM EXCEPTIONS:
  Show InsufficientBalanceException
  - Throw when member doesn't have balance
  - Catch in service layer
  - Show error to user

BEST PRACTICES:
  ✓ Catch specific exceptions first
  ✓ Log exception information
  ✓ Provide user-friendly message
  ✓ Use finally for cleanup
  ✓ Don't hide exceptions (empty catch)

═══════════════════════════════════════════════════════════════════════════════
  PART 7: LIVE CODING EXERCISE (20 minutes)
═══════════════════════════════════════════════════════════════════════════════

EXERCISE: Create and test a simple booking system

WALKTHROUGH:
  1. Create Member class with balance (2 min)
     - Properties: Name, Balance
     - Method: CanAfford(amount)

  2. Create Event class (2 min)
     - Properties: Name, Price, AvailableTickets
     - Method: BookTickets(quantity)

  3. Implement booking logic (5 min)
     - Check if member can afford
     - Check if tickets available
     - Deduct balance
     - Reduce available tickets
     - Throw exceptions if invalid

  4. Test with console app (3 min)
     - Create member with R5000 balance
     - Create event with R150 per ticket
     - Book 10 tickets (R1500 total)
     - Show balance updated
     - Try to book more than available → exception
     - Try to book without funds → exception

  5. Questions & discuss (8 min)
     - Why separate business logic from UI?
     - Why use exceptions?
     - What if we want to notify user of booking?
       → That's where events come in!

═══════════════════════════════════════════════════════════════════════════════
  PART 8: EXAM-STYLE PRACTICE QUESTIONS (15 minutes)
═══════════════════════════════════════════════════════════════════════════════

ACTIVITY 1: Multiple Choice Questions (8 min)
  
  See separate EXAM_PRACTICE_QUESTIONS.md file
  
  Have students answer individually
  Discuss answers as group
  Clarify misconceptions

ACTIVITY 2: Predict-the-Output Questions (5 min)
  
  Project code on screen
  Students write output on paper
  Review answers together
  Common mistakes: forgetting virtual/override, delegate ordering

ACTIVITY 3: Debugging Exercise (2 min)
  
  Show buggy code
  Ask: "What's wrong here?"
  Fix together
  Reinforce common mistakes

═══════════════════════════════════════════════════════════════════════════════
  PART 9: FINAL Q&A (15 minutes)
═══════════════════════════════════════════════════════════════════════════════

OPEN DISCUSSION:
  - What topics are still confusing?
  - Common mistakes to avoid?
  - Last-minute tips?

KEY MESSAGES TO REINFORCE:
  1. "The exam tests understanding, not tricks"
  2. "Read questions carefully"
  3. "If you get stuck, move on and come back"
  4. "Show your working for partial marks"
  5. "Take a breath - you're ready!"

HAND OUT:
  - Exam cheat sheet
  - Formula sheet (if applicable)
  - Exam tips document

FINAL ENCOURAGEMENT:
  "You've worked hard. You understand the concepts.
   Trust yourself. You've got this!"

═══════════════════════════════════════════════════════════════════════════════
  END OF LESSON PLAN
═══════════════════════════════════════════════════════════════════════════════
