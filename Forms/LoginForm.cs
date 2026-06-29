using System;
using System.Windows.Forms;
using Revision.Data;
using Revision.Models;

namespace Revision.Forms
{
    /// <summary>
    /// LoginForm - First form shown to the user.
    /// 
    /// WINDOWS FORMS TEACHING:
    /// =======================
    /// 
    /// FORM HIERARCHY:
    /// Form → LoginForm (inherits from Form)
    /// 
    /// FORM COMPONENTS:
    /// - Controls: TextBox, Label, Button, ComboBox, etc.
    /// - Events: Click, Load, TextChanged, KeyPress, etc.
    /// - Properties: Text, Size, Location, BackColor, etc.
    /// 
    /// NAMING CONVENTIONS:
    /// Control types get prefixes:
    /// - txtPassword (TextBox)
    /// - lblTitle (Label)
    /// - btnLogin (Button)
    /// - cmbRole (ComboBox)
    /// - pnlMain (Panel)
    /// 
    /// WHY NAMING MATTERS:
    /// ✅ Easier to find controls in code
    /// ✅ Clear what type of control each is
    /// ✅ Professional industry standard
    /// 
    /// FORM LIFECYCLE:
    /// 1. Constructor: Form created, not visible
    /// 2. Load event: Form about to display
    /// 3. User interacts with controls
    /// 4. Closed/Closing event: Form closing
    /// 5. Dispose: Resources released
    /// </summary>
    public partial class LoginForm : Form
    {
        private DataStore _dataStore;

        /// <summary>
        /// Initialises a new instance of the LoginForm.
        /// Constructor runs before form displays.
        /// </summary>
        public LoginForm()
        {
            InitializeComponent();
            _dataStore = new DataStore();
        }

        /// <summary>
        /// Load event handler - runs when form is first displayed.
        /// 
        /// TEACHING: Load event is best place for initialization
        /// - All controls exist and can be accessed
        /// - Form is about to become visible
        /// - Perfect place to populate dropdowns, load data, set defaults
        /// </summary>
        private void LoginForm_Load(object sender, EventArgs e)
        {
            // TEACHING: Populate role ComboBox
            cmbRole.Items.Add("Member");
            cmbRole.Items.Add("Administrator");
            cmbRole.SelectedIndex = 0;  // Default to Member

            // TEACHING: Populate member/admin ComboBox based on selection
            PopulateUserList();

            // Set form properties
            this.Text = "Event Ticketing System - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.LightGray;
        }

        /// <summary>
        /// Populates the user list dropdown based on selected role.
        /// 
        /// TEACHING:
        /// - Event handlers should call reusable methods
        /// - This method can be called from multiple places
        /// - Clear existing items before adding new ones
        /// </summary>
        private void PopulateUserList()
        {
            cmbUser.Items.Clear();

            // TEACHING: Different data based on role
            if (cmbRole.SelectedItem == null) return;

            string selectedRole = cmbRole.SelectedItem.ToString();

            if (selectedRole == "Member")
            {
                // TEACHING: Get all members and add to dropdown
                var members = _dataStore.GetAllMembers();
                foreach (var member in members)
                {
                    cmbUser.Items.Add($"{member.Name} (ID: {member.PersonID})");
                }
            }
            else if (selectedRole == "Administrator")
            {
                // TEACHING: Get all admins and add to dropdown
                var admins = _dataStore.GetAllAdministrators();
                foreach (var admin in admins)
                {
                    cmbUser.Items.Add($"{admin.Name} (ID: {admin.PersonID})");
                }
            }

            // Set first item as selected
            if (cmbUser.Items.Count > 0)
                cmbUser.SelectedIndex = 0;
        }

        /// <summary>
        /// SelectedIndexChanged event for role ComboBox.
        /// 
        /// EVENT HANDLER TEACHING:
        /// - Runs when ComboBox selection changes
        /// - Triggered by user selecting different item
        /// - Re-populates user list based on new role
        /// </summary>
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateUserList();
        }

        /// <summary>
        /// Click event handler for Login button.
        /// 
        /// BUTTON CLICK TEACHING:
        /// - Runs when button is clicked
        /// - Perform action user expects
        /// - Validate input before processing
        /// - Show result (MessageBox or navigate to next form)
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // TEACHING: Validation
            if (cmbRole.SelectedItem == null || cmbUser.SelectedItem == null)
            {
                MessageBox.Show("Please select a role and user.", "Login Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TEACHING: Extract ID from display text
            string userText = cmbUser.SelectedItem.ToString();
            int userID = ExtractIDFromText(userText);

            string role = cmbRole.SelectedItem.ToString();

            // TEACHING: Validate ID was found
            if (userID == -1)
            {
                MessageBox.Show("Invalid user selection.", "Login Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // TEACHING: Navigate to appropriate form based on role
            if (role == "Member")
            {
                Member member = _dataStore.GetMemberByID(userID);
                if (member == null)
                {
                    MessageBox.Show("Member not found.", "Login Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open MemberForm
                MemberForm memberForm = new MemberForm(_dataStore, member);
                this.Hide();  // Hide login form
                memberForm.ShowDialog();  // Show member form (modal)
                this.Show();  // Show login again if member form closes
            }
            else if (role == "Administrator")
            {
                Administrator admin = _dataStore.GetAdministratorByID(userID);
                if (admin == null)
                {
                    MessageBox.Show("Administrator not found.", "Login Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Open AdminForm
                AdminForm adminForm = new AdminForm(_dataStore, admin);
                this.Hide();
                adminForm.ShowDialog();
                this.Show();
            }
        }

        /// <summary>
        /// Helper method to extract ID from ComboBox text.
        /// Text format: "Name (ID: 1000)"
        /// 
        /// TEACHING: String parsing
        /// - Substring to find text between ( and )
        /// - IndexOf to find position of character
        /// - Int32.TryParse for safe conversion
        /// </summary>
        private int ExtractIDFromText(string text)
        {
            try
            {
                int startIndex = text.LastIndexOf("(ID: ");
                int endIndex = text.LastIndexOf(")");

                if (startIndex == -1 || endIndex == -1)
                    return -1;

                string idText = text.Substring(startIndex + 5, endIndex - startIndex - 5);
                if (int.TryParse(idText, out int id))
                    return id;

                return -1;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Click event handler for Collections Playground button.
        ///
        /// TEACHING: Opens the interactive Collections Playground form.
        /// - No login required; this is a standalone learning tool
        /// - ShowDialog() opens it modally over the login form
        /// </summary>
        private void btnPlayground_Click(object sender, EventArgs e)
        {
            CollectionsPlaygroundForm playground = new CollectionsPlaygroundForm();
            this.Hide();
            playground.ShowDialog();
            this.Show();
        }

        /// <summary>
        /// Click event handler for Exit button.
        /// </summary>
        private void btnExit_Click(object sender, EventArgs e)
        {
            // TEACHING: Close() ends the form
            // Since LoginForm is main form, this exits application
            this.Close();
        }
    }
}
