═══════════════════════════════════════════════════════════════════════════════
  ⚡ QUICK START GUIDE
  Get up and running in 5 minutes
═══════════════════════════════════════════════════════════════════════════════

## STEP 1: OPEN THE PROJECT (1 minute)

Using **Visual Studio**:
1. Click File → Open → Folder
2. Browse to: C:\Users\kolaw\Documents\Eduvos\Courses\Beginner C#\Revision
3. Click Select Folder

Using **VS Code**:
1. Click File → Open Folder  
2. Select the Revision folder
3. Trust the workspace

## STEP 2: BUILD THE PROJECT (2 minutes)

Visual Studio:
- Press Ctrl+Shift+B (Build Solution)
- Wait for "Build successful" message

VS Code:
- Press Ctrl+Shift+B
- Select "build" task

## STEP 3: RUN THE APPLICATION (1 minute)

Visual Studio:
- Press F5 (Start Debugging)
- Application starts with LoginForm

VS Code:
- Press Ctrl+F5 (Run without debugging)
- Application window appears

## STEP 4: LOGIN & EXPLORE (1 minute)

LoginForm appears:

**For Member Experience:**
- Role: Select "Member"
- User: Select "Alice Brown" (or any member)
- Click "Login"

**For Admin Experience:**
- Role: Select "Administrator"  
- User: Select "John Smith"
- Click "Login"

───────────────────────────────────────────────────────────────────────────────
## DEFAULT TEST ACCOUNTS

**Members** (all with sample balance):
- Alice Brown (alice@email.com) - R5000 balance
- Bob Davis (bob@email.com) - R3000 balance
- Carol White (carol@email.com) - R10000 balance

**Administrators** (for event management):
- John Smith (john@ticketing.co.za) - Full admin access
- Sarah Johnson (sarah@ticketing.co.za) - Limited access

───────────────────────────────────────────────────────────────────────────────
## TOUR THE APPLICATION

### As a Member:
1. See balance at top (R5000 for Alice)
2. Browse available events on left
3. Select quantity, click "Book Tickets"
4. See balance update
5. View transactions in table below
6. Click "Event Details" to see full event info
7. Cancel a booking to see refund

### As an Administrator:
1. See admin stats at top
2. Create new event with details
3. Enter event name, description, date, price, ticket count
4. Click "Create Event"
5. See event appear in table below
6. View all events and their details

───────────────────────────────────────────────────────────────────────────────
## EXPLORE THE COLLECTIONS PLAYGROUND

This is the KEY teaching tool!

**From Member or Admin form:**
1. Look for menu option OR
2. You can modify to add Collections Playground from main menu

**In Collections Playground:**
- Four sections: List, Stack, Queue, Dictionary
- Each section has buttons to experiment
- Type text/numbers in input boxes
- Watch visual updates in real-time

**What to try:**
- Add items to List
- Push/Pop items from Stack (see LIFO behavior)
- Enqueue/Dequeue from Queue (see FIFO behavior)
- Add key-value pairs to Dictionary
- Lookup values by key

───────────────────────────────────────────────────────────────────────────────
## REVIEW THE DOCUMENTATION

**Before teaching:**
1. Read: Documentation/README.md (complete overview)
2. Read: Documentation/EXAM_CHEAT_SHEET.txt (what to teach)
3. Read: Documentation/2HOUR_LESSON_PLAN.md (how to teach)

**For practice questions:**
1. Open: Documentation/EXAM_PRACTICE_QUESTIONS.md
2. 25 multiple choice questions with answers
3. 10 predict-the-output questions
4. 2 debugging exercises
5. 2 coding exercises with full solutions

**For quick reference:**
- Students get: EXAM_CHEAT_SHEET.txt
- Print one page per student
- Use during study and exam prep

───────────────────────────────────────────────────────────────────────────────
## CODE WALKTHROUGH

All important code has XML documentation and teaching comments:

**To read teaching notes:**
1. Open Visual Studio
2. Navigate to Models/Person.cs
3. Notice XML comments above class (blue text)
4. Read TEACHING NOTES sections
5. See ❌ vs ✅ examples

**Key files to review:**
- Models/Person.cs → OOP concepts
- Models/Event.cs → Interfaces (IBookable)
- Data/DataStore.cs → Collections and Events
- Delegates/DelegatesTeaching.cs → Delegate explanation
- Forms/MemberForm.cs → Windows Forms and Events

───────────────────────────────────────────────────────────────────────────────
## FOR FIRST-TIME USE

### Option 1: Just Run It
1. Build and run
2. Explore as member and admin
3. Try Collections Playground
4. See concepts in action

### Option 2: Structured Learning
1. Start with README.md
2. Read EXAM_CHEAT_SHEET.txt
3. Run application and explore
4. Read through key classes in IDE
5. Follow 2HOUR_LESSON_PLAN.md
6. Practice with exam questions

### Option 3: Teaching Preparation
1. Review 2HOUR_LESSON_PLAN.md
2. Run application, ensure it works
3. Practice Collections Playground
4. Review example code
5. Prepare student materials
6. Have EXAM_CHEAT_SHEET.txt ready to print

───────────────────────────────────────────────────────────────────────────────
## TROUBLESHOOTING

**Problem: "Project won't open"**
→ Make sure .NET 10.0 is installed
→ Check Visual Studio version is recent

**Problem: "Application won't start"**
→ Clean and rebuild: Ctrl+Alt+Del then Build → Clean
→ Try running as Administrator

**Problem: "Forms look broken/strange"**
→ Windows Forms controls not installed
→ Run: dotnet add package System.Windows.Forms

**Problem: "Data doesn't save between sessions"**
→ This is correct! It's in-memory storage
→ Data resets each time you run (by design)

**Problem: "Collections Playground not accessible"**
→ You can run it standalone for demonstration
→ It's in Forms/CollectionsPlaygroundForm.cs

───────────────────────────────────────────────────────────────────────────────
## QUICK TIPS FOR TEACHING

1. **Collections Playground is your star**
   - Let students experiment
   - Ask "What will happen if...?"
   - Shows visual behavior of LIFO/FIFO

2. **Events are best shown live**
   - Book a ticket as member
   - Show how event fires
   - Show how label updates
   - Real-world example of pub-sub

3. **Use code comments for teaching**
   - XML docs have ❌ vs ✅
   - Hover over methods in IDE
   - Show students the teaching notes

4. **Practice questions have answers**
   - Work through one together
   - Then have students try alone
   - Review answers as group
   - Discuss common mistakes

5. **Cheat sheet is study material**
   - Print for each student
   - One page, everything they need
   - Can use during exam prep
   - Refer to during teaching

───────────────────────────────────────────────────────────────────────────────
## DOCUMENT MAP

```
Documentation/ folder contains:

README.md
  ↓ Start here - comprehensive project guide

QUICK_START.md
  ↓ This file - get running in 5 minutes

PROJECT_DELIVERY_SUMMARY.md
  ↓ What's included and why

EXAM_CHEAT_SHEET.txt
  ↓ Give to students for studying

2HOUR_LESSON_PLAN.md
  ↓ Follow this timeline for teaching

EXAM_PRACTICE_QUESTIONS.md
  ↓ Students practice these questions
```

───────────────────────────────────────────────────────────────────────────────
## NEXT 10 MINUTES AFTER QUICK START

1. ✅ Build and run application (working!)
2. ✅ Login as Alice Brown (see member portal)
3. ✅ Browse events and book a ticket
4. ✅ Observe balance update
5. ✅ Logout and login as admin
6. ✅ See admin portal
7. ✅ Understand the architecture
8. ✅ Read a class (Person.cs) with teaching comments
9. ✅ Review Documentation/README.md
10. ✅ Skim EXAM_CHEAT_SHEET.txt

After this, you're ready to teach!

═══════════════════════════════════════════════════════════════════════════════
  Questions? See Documentation/README.md for detailed guidance
═══════════════════════════════════════════════════════════════════════════════
