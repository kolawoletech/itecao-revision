using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Revision.Forms
{
    /// <summary>
    /// Collections Playground - Interactive form to teach Collections concepts.
    /// 
    /// COLLECTIONS TEACHING:
    /// ====================
    /// 
    /// PURPOSE:
    /// This form teaches the difference between:
    /// - List<T>: Ordered, random access (O(1) by index)
    /// - Stack<T>: LIFO (Last In, First Out)
    /// - Queue<T>: FIFO (First In, First Out)
    /// - Dictionary<K,V>: Key-Value pairs, fast lookup
    /// 
    /// REAL-WORLD ANALOGIES:
    /// 
    /// STACK (LIFO):
    /// - Browser back button (last page visited goes on top)
    /// - Undo button (last action undone first)
    /// - Plates in cafeteria (take top plate)
    /// Operations: Push (add), Pop (remove and return top)
    /// 
    /// QUEUE (FIFO):
    /// - Hospital waiting room (first in line seen first)
    /// - Printer queue (first document printed first)
    /// - Bank teller (first customer served first)
    /// Operations: Enqueue (add), Dequeue (remove and return front)
    /// 
    /// LIST:
    /// - Shopping list (can add/remove anywhere)
    /// - Student roster (can insert/remove specific position)
    /// - Playlist (ordered, but can shuffle)
    /// Operations: Add, Remove, RemoveAt, Contains, etc.
    /// 
    /// DICTIONARY:
    /// - Phone book (name → phone number)
    /// - Spreadsheet (student ID → grade)
    /// - URL router (path → handler)
    /// Operations: Add key-value, lookup by key, remove
    /// </summary>
    public partial class CollectionsPlaygroundForm : Form
    {
        // COLLECTIONS DECLARATIONS
        private List<string> _list;
        private Stack<string> _stack;
        private Queue<string> _queue;
        private Dictionary<string, int> _dictionary;

        public CollectionsPlaygroundForm()
        {
            InitializeComponent();
            InitializeCollections();
        }

        /// <summary>
        /// Initialises all collections for teaching.
        /// </summary>
        private void InitializeCollections()
        {
            _list = new List<string>();
            _stack = new Stack<string>();
            _queue = new Queue<string>();
            _dictionary = new Dictionary<string, int>();
        }

        private void CollectionsPlaygroundForm_Load(object sender, EventArgs e)
        {
            this.Text = "Collections Playground - Beginner C# Teaching Tool";
            this.StartPosition = FormStartPosition.CenterScreen;
            RefreshAllDisplays();
        }

        /// <summary>
        /// Refreshes all display labels with current collection state.
        /// </summary>
        private void RefreshAllDisplays()
        {
            RefreshListDisplay();
            RefreshStackDisplay();
            RefreshQueueDisplay();
            RefreshDictionaryDisplay();
        }

        // ===========================
        // LIST OPERATIONS
        // ===========================

        /// <summary>
        /// TEACHING - List<T>:
        /// Generic collection for ordered data
        /// Can access by index: list[0], list[1], etc.
        /// Can insert/remove at any position
        /// Can check if contains value
        /// Count tells how many items
        /// </summary>
        private void btnListAdd_Click(object sender, EventArgs e)
        {
            string item = txtListItem.Text.Trim();
            if (string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter an item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _list.Add(item);
            txtListItem.Clear();
            RefreshListDisplay();
            MessageBox.Show($"Added '{item}' to List", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnListRemove_Click(object sender, EventArgs e)
        {
            string item = txtListItem.Text.Trim();
            if (string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter an item to remove.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_list.Remove(item))
            {
                RefreshListDisplay();
                MessageBox.Show($"Removed '{item}' from List", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"'{item}' not found in List", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnListContains_Click(object sender, EventArgs e)
        {
            string item = txtListItem.Text.Trim();
            if (string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter an item to search.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool found = _list.Contains(item);
            string result = found ? $"'{item}' IS in the List" : $"'{item}' is NOT in the List";
            MessageBox.Show(result, "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnListClear_Click(object sender, EventArgs e)
        {
            _list.Clear();
            RefreshListDisplay();
            MessageBox.Show("List cleared", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshListDisplay()
        {
            lblListCount.Text = $"Count: {_list.Count}";
            lstListDisplay.Items.Clear();
            foreach (var item in _list)
            {
                lstListDisplay.Items.Add(item);
            }
        }

        // ===========================
        // STACK OPERATIONS (LIFO)
        // ===========================

        /// <summary>
        /// STACK TEACHING:
        /// LIFO = Last In, First Out
        /// Think: Stack of plates
        /// Push: Add to top
        /// Pop: Remove from top
        /// Peek: See top without removing
        /// 
        /// COMMON EXAM QUESTION:
        /// What's the difference between Pop() and Peek()?
        /// Pop removes and returns. Peek just returns.
        /// </summary>
        private void btnStackPush_Click(object sender, EventArgs e)
        {
            string item = txtStackItem.Text.Trim();
            if (string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter an item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _stack.Push(item);  // TEACHING: Push adds to top of stack
            txtStackItem.Clear();
            RefreshStackDisplay();
            MessageBox.Show($"Pushed '{item}' onto Stack", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStackPop_Click(object sender, EventArgs e)
        {
            if (_stack.Count == 0)
            {
                MessageBox.Show("Stack is empty. Cannot pop.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string item = _stack.Pop();  // TEACHING: Pop removes and returns top
            RefreshStackDisplay();
            MessageBox.Show($"Popped '{item}' from Stack", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStackPeek_Click(object sender, EventArgs e)
        {
            if (_stack.Count == 0)
            {
                MessageBox.Show("Stack is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string item = _stack.Peek();  // TEACHING: Peek returns top without removing
            MessageBox.Show($"Top of Stack: '{item}'\n\n(Note: Item not removed)", "Peek Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnStackClear_Click(object sender, EventArgs e)
        {
            _stack.Clear();
            RefreshStackDisplay();
            MessageBox.Show("Stack cleared", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshStackDisplay()
        {
            lblStackCount.Text = $"Count: {_stack.Count}";
            lstStackDisplay.Items.Clear();
            lstStackDisplay.Items.Add($"--- TOP OF STACK ---");
            foreach (var item in _stack)
            {
                lstStackDisplay.Items.Add($"  {item}");
            }
            lstStackDisplay.Items.Add($"--- BOTTOM ---");
        }

        // ===========================
        // QUEUE OPERATIONS (FIFO)
        // ===========================

        /// <summary>
        /// QUEUE TEACHING:
        /// FIFO = First In, First Out
        /// Think: Queue at bank/shop
        /// Enqueue: Join queue (back)
        /// Dequeue: First person served (front)
        /// Peek: See who's first without serving
        /// </summary>
        private void btnQueueEnqueue_Click(object sender, EventArgs e)
        {
            string item = txtQueueItem.Text.Trim();
            if (string.IsNullOrEmpty(item))
            {
                MessageBox.Show("Please enter an item.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _queue.Enqueue(item);  // TEACHING: Enqueue adds to back
            txtQueueItem.Clear();
            RefreshQueueDisplay();
            MessageBox.Show($"Enqueued '{item}' (joined queue)", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnQueueDequeue_Click(object sender, EventArgs e)
        {
            if (_queue.Count == 0)
            {
                MessageBox.Show("Queue is empty. Cannot dequeue.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string item = _queue.Dequeue();  // TEACHING: Dequeue removes and returns front
            RefreshQueueDisplay();
            MessageBox.Show($"Dequeued '{item}' (person served)", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnQueuePeek_Click(object sender, EventArgs e)
        {
            if (_queue.Count == 0)
            {
                MessageBox.Show("Queue is empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string item = _queue.Peek();  // TEACHING: Peek returns front without removing
            MessageBox.Show($"Next in Queue: '{item}'\n\n(Note: Person not served)", "Peek Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnQueueClear_Click(object sender, EventArgs e)
        {
            _queue.Clear();
            RefreshQueueDisplay();
            MessageBox.Show("Queue cleared", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshQueueDisplay()
        {
            lblQueueCount.Text = $"Count: {_queue.Count}";
            lstQueueDisplay.Items.Clear();
            lstQueueDisplay.Items.Add($"→ FRONT (next to serve) →");
            foreach (var item in _queue)
            {
                lstQueueDisplay.Items.Add($"  {item}");
            }
            lstQueueDisplay.Items.Add($"← BACK (just joined) ←");
        }

        // ===========================
        // DICTIONARY OPERATIONS
        // ===========================

        /// <summary>
        /// DICTIONARY TEACHING:
        /// Key-Value pairs: Each key maps to one value
        /// Fast lookup by key: O(1) average
        /// Must have unique keys
        /// ContainsKey checks existence
        /// 
        /// ANALOGY: Phone book
        /// Key: Person's name
        /// Value: Phone number
        /// Lookup: "Find John's phone number" → Key "John" → Value "555-1234"
        /// </summary>
        private void btnDictAdd_Click(object sender, EventArgs e)
        {
            string key = txtDictKey.Text.Trim();
            string valueStr = txtDictValue.Text.Trim();

            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(valueStr))
            {
                MessageBox.Show("Please enter both key and value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(valueStr, out int value))
            {
                MessageBox.Show("Value must be a number.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dictionary.ContainsKey(key))
            {
                MessageBox.Show($"Key '{key}' already exists.", "Duplicate Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _dictionary.Add(key, value);  // TEACHING: Add key-value pair
            txtDictKey.Clear();
            txtDictValue.Clear();
            RefreshDictionaryDisplay();
            MessageBox.Show($"Added: {key} → {value}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDictRemove_Click(object sender, EventArgs e)
        {
            string key = txtDictKey.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter a key to remove.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dictionary.Remove(key))  // TEACHING: Remove by key
            {
                RefreshDictionaryDisplay();
                MessageBox.Show($"Removed key '{key}'", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Key '{key}' not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDictLookup_Click(object sender, EventArgs e)
        {
            string key = txtDictKey.Text.Trim();
            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Please enter a key to search.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dictionary.ContainsKey(key))  // TEACHING: Check existence
            {
                int value = _dictionary[key];  // TEACHING: Get value by key
                MessageBox.Show($"Found: {key} → {value}", "Lookup Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Key '{key}' not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDictClear_Click(object sender, EventArgs e)
        {
            _dictionary.Clear();
            RefreshDictionaryDisplay();
            MessageBox.Show("Dictionary cleared", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RefreshDictionaryDisplay()
        {
            lblDictCount.Text = $"Count: {_dictionary.Count}";
            lstDictDisplay.Items.Clear();
            foreach (var kvp in _dictionary)
            {
                lstDictDisplay.Items.Add($"{kvp.Key} → {kvp.Value}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
