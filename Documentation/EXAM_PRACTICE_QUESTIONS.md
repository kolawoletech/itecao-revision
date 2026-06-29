═══════════════════════════════════════════════════════════════════════════════
  BEGINNER C# - EXAM PRACTICE QUESTIONS
  Full solutions with explanations
═══════════════════════════════════════════════════════════════════════════════

┌─────────────────────────────────────────────────────────────────────────────┐
│  SECTION 1: MULTIPLE CHOICE QUESTIONS                                       │
│  (5 questions per topic)                                                    │
└─────────────────────────────────────────────────────────────────────────────┘

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 1: OBJECT-ORIENTED PROGRAMMING
═══════════════════════════════════════════════════════════════════════════════

Q1: What is the primary purpose of encapsulation in OOP?
  A) To make code faster
  B) To hide internal implementation and control access
  C) To allow multiple inheritance
  D) To reduce memory usage

ANSWER: B
EXPLANATION:
  Encapsulation is about hiding internal details and providing controlled access
  through properties/methods. This prevents misuse and allows validation.
  Private fields with public properties is encapsulation.

---

Q2: What does the 'virtual' keyword enable?
  A) Method security
  B) Memory optimization
  C) Method overriding in subclasses
  D) Multithreading

ANSWER: C
EXPLANATION:
  virtual marks a method as overridable. Without it, subclasses cannot override.
  Only virtual methods can be overridden using the override keyword.

---

Q3: What does 'base' keyword do?
  A) Refers to the parent class
  B) Refers to the current class
  C) Refers to static members
  D) Refers to global variables

ANSWER: A
EXPLANATION:
  base is used to call parent class methods/constructors.
  Example: base.GetInfo() or base(id, name) in constructor.

---

Q4: Which is NOT a pillar of OOP?
  A) Inheritance
  B) Polymorphism
  C) Encapsulation
  D) Documentation

ANSWER: D
EXPLANATION:
  The four pillars are: Inheritance, Polymorphism, Encapsulation, Abstraction.
  Documentation is important but not an OOP pillar.

---

Q5: What happens if you forget the 'override' keyword when overriding a method?
  A) Compilation error
  B) Runtime error
  C) New method hides parent method (no polymorphism)
  D) Program runs normally

ANSWER: C
EXPLANATION:
  Without override, you create a new method that hides the parent method.
  Polymorphism doesn't work - parent type won't use the subclass method.

  ❌ Wrong:
  public string GetInfo() { }
  
  ✅ Correct:
  public override string GetInfo() { }

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 2: INTERFACES
═══════════════════════════════════════════════════════════════════════════════

Q1: What is an interface?
  A) A class with all abstract methods
  B) A contract that defines what methods must exist
  C) A type of exception
  D) A Windows Form component

ANSWER: B
EXPLANATION:
  Interface is a contract. Classes implementing it must provide all methods.
  Interface only defines signatures, not implementation.

---

Q2: Which is valid interface implementation?
  A) public class Event : IBookable
  B) public class Event extends IBookable
  C) public class Event inherits IBookable
  D) All of the above

ANSWER: A
EXPLANATION:
  C# uses : for both inheritance and interface implementation.
  'extends' is Java, 'inherits' is VB.NET.
  C# uses : for both.

---

Q3: Can an interface have implementation (method body)?
  A) Yes, always
  B) No, never
  C) Only in C# 8+
  D) Only for abstract methods

ANSWER: C
EXPLANATION:
  Traditional interfaces (C# 7 and earlier) cannot have implementation.
  C# 8+ introduced default implementations in interfaces.
  For exam purposes (if Beginner), assume NO implementation.

---

Q4: Can a class implement multiple interfaces?
  A) No, only one interface
  B) Yes, multiple interfaces
  C) Yes, but only two
  D) No, must use inheritance instead

ANSWER: B
EXPLANATION:
  public class Event : IBookable, IComparable, ISerializable
  Multiple interfaces are separated by commas.
  This is why interfaces are powerful - multiple inheritance capability.

---

Q5: What's the purpose of interface polymorphism?
  A) Make code run faster
  B) Treat different types the same way through common interface
  C) Reduce file size
  D) Prevent errors

ANSWER: B
EXPLANATION:
  IBookable booking = new Event();
  booking.BookTickets(5);
  
  Even if there's Concert class also implementing IBookable,
  you can use it the same way. This is interface polymorphism.

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 3: COLLECTIONS
═══════════════════════════════════════════════════════════════════════════════

Q1: What's the main advantage of List<T> over Array?
  A) Faster access
  B) Uses less memory
  C) Dynamic size - can grow/shrink
  D) Better performance

ANSWER: C
EXPLANATION:
  Arrays have fixed size set at creation.
  Lists grow dynamically with Add() and shrink with Remove().
  This flexibility is List's main advantage.

---

Q2: What does Stack.Pop() do?
  A) Returns top element without removing
  B) Removes and returns top element
  C) Adds element to top
  D) Clears all elements

ANSWER: B
EXPLANATION:
  Pop = Remove and return. This is different from Peek (just returns).
  Think: Pop a balloon - it's gone after!
  Peek: Just look, don't touch.

---

Q3: What order does Queue process items?
  A) LIFO - Last In First Out
  B) FIFO - First In First Out
  C) Random order
  D) Alphabetical order

ANSWER: B
EXPLANATION:
  Queue is FIFO like waiting in line.
  First person to join is first to be served.
  First item enqueued is first dequeued.

---

Q4: What's the advantage of Dictionary over List for lookup?
  A) Uses less memory
  B) Preserves order better
  C) O(1) lookup vs O(n) for List
  D) Can store any data type

ANSWER: C
EXPLANATION:
  Dictionary lookup by key is O(1) - constant time.
  List.Contains() is O(n) - must check each item.
  For large collections, Dictionary is much faster for lookups.

---

Q5: Which is correct Dictionary usage?
  A) Dictionary<string, string> dict = new Dictionary<int, int>();
  B) Dictionary<int, string> dict = new Dictionary<int, string>();
  C) Dictionary dict = new Dictionary<int>();
  D) Dictionary<int> dict = new Dictionary();

ANSWER: B
EXPLANATION:
  Must match types on both sides.
  Dictionary<KeyType, ValueType>
  int for IDs, string for names is common pattern.

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 4: DELEGATES & EVENTS
═══════════════════════════════════════════════════════════════════════════════

Q1: What is a delegate?
  A) A person who represents a class
  B) A type-safe method pointer
  C) A type of event
  D) A Windows Forms control

ANSWER: B
EXPLANATION:
  Delegate is like a function pointer in C++.
  It represents a method signature.
  Allows passing methods as parameters.

---

Q2: How do you subscribe to an event?
  A) event += MyMethod;
  B) event = MyMethod;
  C) event.Subscribe(MyMethod);
  D) event(MyMethod);

ANSWER: A
EXPLANATION:
  Use += to add subscription (multicast).
  Use -= to remove subscription.
  = would replace instead of add (wrong).

---

Q3: What's the difference between delegates and events?
  A) No difference, same thing
  B) Event restricts who can raise it, delegate doesn't
  C) Delegate is old, event is new
  D) Delegates are for collections, events for forms

ANSWER: B
EXPLANATION:
  Delegate: Anyone can call, reassign (public method pointer)
  Event: Only declaring class can raise, restricted access
  Use events for "something happened" notifications.

---

Q4: What does '+=' do with delegates?
  A) Replaces the delegate
  B) Adds a method to the delegate chain (multicast)
  C) Removes a method
  D) Updates the delegate value

ANSWER: B
EXPLANATION:
  MyDelegate d = Method1;
  d += Method2;  // Now both Method1 and Method2 are called
  d("test");     // Calls both!

---

Q5: What is EventArgs used for?
  A) To store event type information
  B) To pass data about the event to subscribers
  C) To configure event behavior
  D) To secure events

ANSWER: B
EXPLANATION:
  EventArgs carries information about what happened.
  Example: BookingEventArgs contains MemberId, EventName, Amount, etc.
  Subscribers receive this data via EventArgs parameter.

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 5: STRINGS & EXCEPTION HANDLING
═══════════════════════════════════════════════════════════════════════════════

Q1: What does string.Contains("text") return?
  A) The index of the text
  B) A substring
  C) Boolean (true/false)
  D) The length

ANSWER: C
EXPLANATION:
  Contains returns bool - true if found, false if not.
  Use IndexOf() if you need the position.

---

Q2: What happens if you don't catch an exception?
  A) Program continues normally
  B) Program throws unhandled exception and crashes
  C) Exception is ignored
  D) Compiler fixes it automatically

ANSWER: B
EXPLANATION:
  Unhandled exception = program crash.
  Always use try-catch for operations that might throw exceptions.

---

Q3: What does 'finally' block do?
  A) Runs only if exception occurs
  B) Runs only if no exception
  C) Runs regardless (exception or not)
  D) Marks the end of try-catch

ANSWER: C
EXPLANATION:
  finally always executes, whether exception occurred or not.
  Perfect for cleanup: closing files, disposing resources.

---

Q4: Which custom exception would you throw for booking problem?
  A) ArgumentException
  B) InvalidBookingException (custom)
  C) FormatException
  D) NullReferenceException

ANSWER: B
EXPLANATION:
  Use custom exceptions for business logic errors.
  InvalidBookingException is specific to booking problems.
  Makes error handling meaningful.

---

Q5: What's wrong with this code?
  try
  {
      int x = int.Parse("abc");
  }
  catch { }
  
  A) Nothing, it's correct
  B) Missing exception type
  C) Empty catch hides errors (bad practice)
  D) Syntax error

ANSWER: C
EXPLANATION:
  Empty catch blocks are BAD PRACTICE.
  Always specify exception type and handle it properly:
  catch(FormatException ex) { Console.WriteLine(ex.Message); }

┌─────────────────────────────────────────────────────────────────────────────┐
│  SECTION 2: PREDICT-THE-OUTPUT QUESTIONS                                    │
│  (2 questions per topic)                                                    │
└─────────────────────────────────────────────────────────────────────────────┘

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 1: OOP & INHERITANCE
═══════════════════════════════════════════════════════════════════════════════

Q1: Predict the output:
```
public class Animal
{
    public virtual string Speak()
    {
        return "Some sound";
    }
}

public class Dog : Animal
{
    public override string Speak()
    {
        return "Woof!";
    }
}

Animal animal = new Dog();
Console.WriteLine(animal.Speak());
```

OUTPUT:
  Woof!

EXPLANATION:
  Animal animal = new Dog();
  animal variable is type Animal, but holds Dog object.
  When calling Speak(), it uses DOG's version (override).
  This is polymorphism in action.

---

Q2: Predict the output:
```
public class Person
{
    public string GetInfo()
    {
        return "Person";
    }
}

public class Employee : Person
{
    public string GetInfo()  // Missing override!
    {
        return "Employee";
    }
}

Person p = new Employee();
Console.WriteLine(p.GetInfo());
```

OUTPUT:
  Person

EXPLANATION:
  Employee forgot 'override' keyword.
  So GetInfo() is a new method in Employee, not overriding Person's.
  p is type Person, so it calls Person's GetInfo().
  This is why 'override' is required!

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 2: COLLECTIONS
═══════════════════════════════════════════════════════════════════════════════

Q1: Predict the output:
```
Stack<int> stack = new Stack<int>();
stack.Push(10);
stack.Push(20);
stack.Push(30);

Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Pop());
Console.WriteLine(stack.Count);
```

OUTPUT:
  30
  20
  1

EXPLANATION:
  Stack is LIFO.
  Push: 10 (bottom), 20, 30 (top)
  Pop returns and removes top: 30, then 20
  Count is 1 (only 10 left)

---

Q2: Predict the output:
```
Queue<string> queue = new Queue<string>();
queue.Enqueue("First");
queue.Enqueue("Second");
queue.Enqueue("Third");

Console.WriteLine(queue.Dequeue());
Console.WriteLine(queue.Peek());
Console.WriteLine(queue.Count);
```

OUTPUT:
  First
  Second
  2

EXPLANATION:
  Queue is FIFO.
  Enqueue (add to back): First, Second, Third
  Dequeue (remove from front): First
  Peek (see front): Second
  Count: 2 remaining

═══════════════════════════════════════════════════════════════════════════════
  TOPIC 3: DELEGATES & EVENTS
═══════════════════════════════════════════════════════════════════════════════

Q1: Predict the output:
```
public delegate void MyDelegate(int x);

void PrintDouble(int n) { Console.WriteLine(n * 2); }
void PrintSquare(int n) { Console.WriteLine(n * n); }

MyDelegate d = PrintDouble;
d(5);
d += PrintSquare;
d(5);
```

OUTPUT:
  10
  10
  25

EXPLANATION:
  d = PrintDouble; d(5) prints 10
  d += PrintSquare; adds another method
  d(5) now calls BOTH: first PrintDouble (10), then PrintSquare (25)

---

Q2: Predict the output:
```
public delegate void MyDelegate(int x);

void Method1(int n) { Console.WriteLine("M1:" + n); }
void Method2(int n) { Console.WriteLine("M2:" + n); }

MyDelegate d = Method1;
d -= Method2;  // Remove method that was never added
d(5);
```

OUTPUT:
  M1:5

EXPLANATION:
  d = Method1, so d only points to Method1
  d -= Method2 tries to remove Method2 (not in chain)
  No effect - Method2 wasn't there
  d(5) calls Method1

┌─────────────────────────────────────────────────────────────────────────────┐
│  SECTION 3: DEBUGGING QUESTIONS                                             │
│  (2 questions)                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

Q1: Find the bug:
```
public class Account
{
    public decimal Balance;  // ← BUG HERE
}

Account acc = new Account();
acc.Balance = -1000;  // Allowed! Should not be negative!
```

PROBLEM:
  Direct public field allows invalid state.
  Balance can be set to negative value.

SOLUTION:
```
public class Account
{
    private decimal _balance;
    
    public decimal Balance
    {
        get { return _balance; }
        set { _balance = value; }
    }
    
    // Or add validation:
    public decimal Balance
    {
        get { return _balance; }
        set { 
            if (value < 0)
                throw new ArgumentException("Balance cannot be negative");
            _balance = value; 
        }
    }
}
```

WHY:
  This is encapsulation. Control access to prevent invalid states.

---

Q2: Find the bug:
```
try
{
    int x = int.Parse("not a number");
    int y = 10 / 0;
}
catch(FormatException ex)
{
    Console.WriteLine("Format error");
}
catch(DivideByZeroException ex)
{
    Console.WriteLine("Division by zero");
}
```

PROBLEM:
  Code has bug but the caught exception is different.
  If int.Parse throws FormatException, caught correctly.
  But if we somehow reach the division, that's not caught!

BETTER SOLUTION:
```
try
{
    int x = int.Parse("not a number");
    int y = 10 / 0;
}
catch(FormatException ex)
{
    Console.WriteLine("Format error: " + ex.Message);
}
catch(DivideByZeroException ex)
{
    Console.WriteLine("Division by zero: " + ex.Message);
}
catch(Exception ex)  // Catch-all for unexpected exceptions
{
    Console.WriteLine("Unexpected error: " + ex.Message);
}
finally
{
    Console.WriteLine("Cleanup code");
}
```

WHY:
  Always have catch-all for unexpected exceptions.
  Helps with debugging if unexpected error occurs.

┌─────────────────────────────────────────────────────────────────────────────┐
│  SECTION 4: CODING EXERCISES                                                │
│  (2 exercises with solutions)                                               │
└─────────────────────────────────────────────────────────────────────────────┘

═══════════════════════════════════════════════════════════════════════════════
  EXERCISE 1: SIMPLE INHERITANCE & VALIDATION
═══════════════════════════════════════════════════════════════════════════════

PROBLEM:
  Create a Person class with Name and Email.
  Create a Member class extending Person with Balance.
  Implement HasSufficientFunds(decimal amount) method.
  Add email validation.

SOLUTION:
```
public class Person
{
    private string _name;
    private string _email;
    
    public string Name { get; set; }
    public string Email { get; set; }
    
    public Person(string name, string email)
    {
        _name = name;
        _email = email;
    }
    
    public virtual bool IsEmailValid()
    {
        return !string.IsNullOrEmpty(_email) && _email.Contains("@");
    }
}

public class Member : Person
{
    private decimal _balance;
    
    public decimal Balance { get; set; }
    
    public Member(string name, string email, decimal balance)
        : base(name, email)  // Call parent constructor
    {
        _balance = balance;
    }
    
    public bool HasSufficientFunds(decimal amount)
    {
        return _balance >= amount;
    }
}

// USAGE:
Member member = new Member("Alice", "alice@email.com", 5000);
if (member.HasSufficientFunds(500))
{
    Console.WriteLine("Can afford booking");
}
```

KEY CONCEPTS TESTED:
  - Inheritance (Member extends Person)
  - base() constructor call
  - Property access
  - Method implementation
  - Encapsulation (private fields, public properties)

═══════════════════════════════════════════════════════════════════════════════
  EXERCISE 2: COLLECTIONS & BUSINESS LOGIC
═══════════════════════════════════════════════════════════════════════════════

PROBLEM:
  Create a simple ticket booking system:
  - List of available events
  - Dictionary of member balances
  - Validate and process booking
  - Throw custom exception if insufficient balance

SOLUTION:
```
public class TicketSystem
{
    private List<string> _events = new List<string>();
    private Dictionary<string, decimal> _memberBalances = new Dictionary<string, decimal>();
    
    public TicketSystem()
    {
        _events.Add("Concert - R150");
        _events.Add("Conference - R200");
        
        _memberBalances.Add("John", 5000);
        _memberBalances.Add("Sarah", 100);
    }
    
    public void BookTicket(string memberName, int eventIndex, int quantity)
    {
        // Validate inputs
        if (eventIndex < 0 || eventIndex >= _events.Count)
            throw new ArgumentException("Invalid event");
        
        // Extract price from event string
        string eventStr = _events[eventIndex];
        string priceStr = eventStr.Split('-')[1].Trim().Replace("R", "").Trim();
        decimal price = decimal.Parse(priceStr);
        
        decimal totalCost = price * quantity;
        
        // Check balance
        if (!_memberBalances.ContainsKey(memberName))
            throw new ArgumentException("Member not found");
        
        decimal balance = _memberBalances[memberName];
        
        if (balance < totalCost)
            throw new InvalidOperationException(
                $"Insufficient balance. Have R{balance}, need R{totalCost}");
        
        // Process booking
        _memberBalances[memberName] -= totalCost;
        Console.WriteLine($"Booked {quantity} tickets for {eventStr}");
        Console.WriteLine($"New balance: R{_memberBalances[memberName]}");
    }
}

// USAGE:
TicketSystem system = new TicketSystem();
try
{
    system.BookTicket("John", 0, 10);  // Concert for John
}
catch(InvalidOperationException ex)
{
    Console.WriteLine("Error: " + ex.Message);
}
```

KEY CONCEPTS TESTED:
  - List operations
  - Dictionary operations (lookup by key, update value)
  - Exception handling
  - String manipulation
  - Decimal parsing
  - Validation logic
  - Business logic implementation

═══════════════════════════════════════════════════════════════════════════════
  END OF PRACTICE QUESTIONS
═══════════════════════════════════════════════════════════════════════════════

ANSWER KEY SUMMARY:
  MCQs: All questions answered above with full explanations
  Predict-Output: Tested polymorphism, collections, delegates
  Debugging: Common mistakes highlighted
  Exercises: Full solution code provided

STUDY TIPS:
  1. Focus on why, not just what
  2. Understand common mistakes
  3. Practice writing code yourself
  4. Trace through code mentally (predict-output questions)
  5. Test your code to confirm understanding
