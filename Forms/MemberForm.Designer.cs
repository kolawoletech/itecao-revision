using System.Windows.Forms;

namespace Revision.Forms
{
    partial class MemberForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblLastTransaction = new System.Windows.Forms.Label();
            
            this.pnlEvents = new System.Windows.Forms.Panel();
            this.lblEvents = new System.Windows.Forms.Label();
            this.lstEvents = new System.Windows.Forms.ListBox();
            
            this.pnlBooking = new System.Windows.Forms.Panel();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.btnBook = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            
            this.pnlTransactions = new System.Windows.Forms.Panel();
            this.lblTransactions = new System.Windows.Forms.Label();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.btnCancel = new System.Windows.Forms.Button();
            
            this.btnLogout = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            this.pnlEvents.SuspendLayout();
            this.pnlBooking.SuspendLayout();
            this.pnlTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.DarkBlue;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblBalance);
            this.pnlTop.Controls.Add(this.lblLastTransaction);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 100;
            this.pnlTop.Name = "pnlTop";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Text = "Member Booking Portal";

            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.White;
            this.lblBalance.Location = new System.Drawing.Point(10, 35);
            this.lblBalance.Text = "Balance: R0.00";

            this.lblLastTransaction.AutoSize = true;
            this.lblLastTransaction.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLastTransaction.ForeColor = System.Drawing.Color.White;
            this.lblLastTransaction.Location = new System.Drawing.Point(10, 60);
            this.lblLastTransaction.Text = "Last Transaction: None";

            // pnlEvents
            this.pnlEvents.BackColor = System.Drawing.Color.White;
            this.pnlEvents.Controls.Add(this.lblEvents);
            this.pnlEvents.Controls.Add(this.lstEvents);
            this.pnlEvents.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEvents.Width = 300;
            this.pnlEvents.Name = "pnlEvents";

            this.lblEvents.AutoSize = true;
            this.lblEvents.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEvents.Location = new System.Drawing.Point(10, 10);
            this.lblEvents.Text = "Available Events";

            this.lstEvents.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstEvents.Location = new System.Drawing.Point(10, 35);
            this.lstEvents.Size = new System.Drawing.Size(280, 400);
            this.lstEvents.Name = "lstEvents";

            // pnlBooking
            this.pnlBooking.BackColor = System.Drawing.Color.LightGray;
            this.pnlBooking.Controls.Add(this.lblQuantity);
            this.pnlBooking.Controls.Add(this.numQuantity);
            this.pnlBooking.Controls.Add(this.btnBook);
            this.pnlBooking.Controls.Add(this.btnDetails);
            this.pnlBooking.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlBooking.Width = 200;
            this.pnlBooking.Name = "pnlBooking";

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblQuantity.Location = new System.Drawing.Point(10, 10);
            this.lblQuantity.Text = "Quantity:";

            this.numQuantity.Location = new System.Drawing.Point(10, 35);
            this.numQuantity.Minimum = 1;
            this.numQuantity.Maximum = 10;
            this.numQuantity.Value = 1;
            this.numQuantity.Size = new System.Drawing.Size(100, 25);

            this.btnBook.BackColor = System.Drawing.Color.Green;
            this.btnBook.ForeColor = System.Drawing.Color.White;
            this.btnBook.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBook.Location = new System.Drawing.Point(10, 75);
            this.btnBook.Size = new System.Drawing.Size(180, 35);
            this.btnBook.Text = "Book Tickets";
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);

            this.btnDetails.BackColor = System.Drawing.Color.Blue;
            this.btnDetails.ForeColor = System.Drawing.Color.White;
            this.btnDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDetails.Location = new System.Drawing.Point(10, 115);
            this.btnDetails.Size = new System.Drawing.Size(180, 35);
            this.btnDetails.Text = "Event Details";
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);

            // pnlTransactions
            this.pnlTransactions.BackColor = System.Drawing.Color.White;
            this.pnlTransactions.Controls.Add(this.lblTransactions);
            this.pnlTransactions.Controls.Add(this.dgvTransactions);
            this.pnlTransactions.Controls.Add(this.btnCancel);
            this.pnlTransactions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTransactions.Height = 200;
            this.pnlTransactions.Name = "pnlTransactions";

            this.lblTransactions.AutoSize = true;
            this.lblTransactions.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTransactions.Location = new System.Drawing.Point(10, 10);
            this.lblTransactions.Text = "My Transactions";

            this.dgvTransactions.AllowUserToAddRows = false;
            this.dgvTransactions.Location = new System.Drawing.Point(10, 35);
            this.dgvTransactions.Size = new System.Drawing.Size(780, 130);
            this.dgvTransactions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvTransactions.Name = "dgvTransactions";

            this.btnCancel.BackColor = System.Drawing.Color.Red;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(10, 170);
            this.btnCancel.Size = new System.Drawing.Size(120, 25);
            this.btnCancel.Text = "Cancel Selected";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.Gray;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(700, 550);
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // MemberForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.pnlEvents);
            this.Controls.Add(this.pnlBooking);
            this.Controls.Add(this.pnlTransactions);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.btnLogout);
            this.Name = "MemberForm";
            this.Text = "Member Portal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MemberForm_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlEvents.ResumeLayout(false);
            this.pnlEvents.PerformLayout();
            this.pnlBooking.ResumeLayout(false);
            this.pnlBooking.PerformLayout();
            this.pnlTransactions.ResumeLayout(false);
            this.pnlTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblLastTransaction;
        
        private System.Windows.Forms.Panel pnlEvents;
        private System.Windows.Forms.Label lblEvents;
        private System.Windows.Forms.ListBox lstEvents;
        
        private System.Windows.Forms.Panel pnlBooking;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Button btnBook;
        private System.Windows.Forms.Button btnDetails;
        
        private System.Windows.Forms.Panel pnlTransactions;
        private System.Windows.Forms.Label lblTransactions;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Button btnCancel;
        
        private System.Windows.Forms.Button btnLogout;
    }
}
