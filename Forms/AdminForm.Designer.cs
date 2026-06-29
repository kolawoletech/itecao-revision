using System.Windows.Forms;

namespace Revision.Forms
{
    partial class AdminForm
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAdminName = new System.Windows.Forms.Label();
            this.lblAdminLevel = new System.Windows.Forms.Label();
            this.lblEventsCreated = new System.Windows.Forms.Label();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalBookings = new System.Windows.Forms.Label();
            
            this.pnlCreateEvent = new System.Windows.Forms.Panel();
            this.lblEventName = new System.Windows.Forms.Label();
            this.txtEventName = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblEventDate = new System.Windows.Forms.Label();
            this.txtEventDate = new System.Windows.Forms.TextBox();
            this.lblTicketPrice = new System.Windows.Forms.Label();
            this.txtTicketPrice = new System.Windows.Forms.TextBox();
            this.lblTotalTickets = new System.Windows.Forms.Label();
            this.txtTotalTickets = new System.Windows.Forms.TextBox();
            this.btnCreateEvent = new System.Windows.Forms.Button();
            
            this.pnlEvents = new System.Windows.Forms.Panel();
            this.lblEventsList = new System.Windows.Forms.Label();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            
            this.btnLogout = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            this.pnlCreateEvent.SuspendLayout();
            this.pnlEvents.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.SuspendLayout();

            // pnlTop
            this.pnlTop.BackColor = System.Drawing.Color.DarkRed;
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Controls.Add(this.lblAdminName);
            this.pnlTop.Controls.Add(this.lblAdminLevel);
            this.pnlTop.Controls.Add(this.lblEventsCreated);
            this.pnlTop.Controls.Add(this.lblTotalRevenue);
            this.pnlTop.Controls.Add(this.lblTotalBookings);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Height = 120;
            this.pnlTop.Name = "pnlTop";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Text = "Administrator Panel";

            this.lblAdminName.AutoSize = true;
            this.lblAdminName.ForeColor = System.Drawing.Color.White;
            this.lblAdminName.Location = new System.Drawing.Point(10, 35);
            this.lblAdminName.Text = "Admin: ";

            this.lblAdminLevel.AutoSize = true;
            this.lblAdminLevel.ForeColor = System.Drawing.Color.White;
            this.lblAdminLevel.Location = new System.Drawing.Point(10, 50);
            this.lblAdminLevel.Text = "Access Level: ";

            this.lblEventsCreated.AutoSize = true;
            this.lblEventsCreated.ForeColor = System.Drawing.Color.White;
            this.lblEventsCreated.Location = new System.Drawing.Point(300, 35);
            this.lblEventsCreated.Text = "Events Created: 0";

            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.White;
            this.lblTotalRevenue.Location = new System.Drawing.Point(300, 50);
            this.lblTotalRevenue.Text = "Total Revenue: R0.00";

            this.lblTotalBookings.AutoSize = true;
            this.lblTotalBookings.ForeColor = System.Drawing.Color.White;
            this.lblTotalBookings.Location = new System.Drawing.Point(550, 50);
            this.lblTotalBookings.Text = "Total Bookings: 0";

            // pnlCreateEvent
            this.pnlCreateEvent.BackColor = System.Drawing.Color.LightGray;
            this.pnlCreateEvent.Controls.Add(this.lblEventName);
            this.pnlCreateEvent.Controls.Add(this.txtEventName);
            this.pnlCreateEvent.Controls.Add(this.lblDescription);
            this.pnlCreateEvent.Controls.Add(this.txtDescription);
            this.pnlCreateEvent.Controls.Add(this.lblEventDate);
            this.pnlCreateEvent.Controls.Add(this.txtEventDate);
            this.pnlCreateEvent.Controls.Add(this.lblTicketPrice);
            this.pnlCreateEvent.Controls.Add(this.txtTicketPrice);
            this.pnlCreateEvent.Controls.Add(this.lblTotalTickets);
            this.pnlCreateEvent.Controls.Add(this.txtTotalTickets);
            this.pnlCreateEvent.Controls.Add(this.btnCreateEvent);
            this.pnlCreateEvent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCreateEvent.Height = 200;
            this.pnlCreateEvent.Name = "pnlCreateEvent";

            this.lblEventName.AutoSize = true;
            this.lblEventName.Location = new System.Drawing.Point(10, 10);
            this.lblEventName.Text = "Event Name:";

            this.txtEventName.Location = new System.Drawing.Point(10, 30);
            this.txtEventName.Width = 300;

            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(320, 10);
            this.lblDescription.Text = "Description:";

            this.txtDescription.Location = new System.Drawing.Point(320, 30);
            this.txtDescription.Width = 300;

            this.lblEventDate.AutoSize = true;
            this.lblEventDate.Location = new System.Drawing.Point(10, 60);
            this.lblEventDate.Text = "Event Date (yyyy-MM-dd HH:mm):";

            this.txtEventDate.Location = new System.Drawing.Point(10, 80);
            this.txtEventDate.Width = 150;

            this.lblTicketPrice.AutoSize = true;
            this.lblTicketPrice.Location = new System.Drawing.Point(170, 60);
            this.lblTicketPrice.Text = "Ticket Price:";

            this.txtTicketPrice.Location = new System.Drawing.Point(170, 80);
            this.txtTicketPrice.Width = 100;

            this.lblTotalTickets.AutoSize = true;
            this.lblTotalTickets.Location = new System.Drawing.Point(280, 60);
            this.lblTotalTickets.Text = "Total Tickets:";

            this.txtTotalTickets.Location = new System.Drawing.Point(280, 80);
            this.txtTotalTickets.Width = 100;

            this.btnCreateEvent.BackColor = System.Drawing.Color.Green;
            this.btnCreateEvent.ForeColor = System.Drawing.Color.White;
            this.btnCreateEvent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCreateEvent.Location = new System.Drawing.Point(390, 80);
            this.btnCreateEvent.Size = new System.Drawing.Size(150, 30);
            this.btnCreateEvent.Text = "Create Event";
            this.btnCreateEvent.Click += new System.EventHandler(this.btnCreateEvent_Click);

            // pnlEvents
            this.pnlEvents.BackColor = System.Drawing.Color.White;
            this.pnlEvents.Controls.Add(this.lblEventsList);
            this.pnlEvents.Controls.Add(this.dgvEvents);
            this.pnlEvents.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEvents.Name = "pnlEvents";

            this.lblEventsList.AutoSize = true;
            this.lblEventsList.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEventsList.Location = new System.Drawing.Point(10, 10);
            this.lblEventsList.Text = "All Events";

            this.dgvEvents.AllowUserToAddRows = false;
            this.dgvEvents.Location = new System.Drawing.Point(10, 35);
            this.dgvEvents.Size = new System.Drawing.Size(900, 350);
            this.dgvEvents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvEvents.Name = "dgvEvents";

            // btnLogout
            this.btnLogout.BackColor = System.Drawing.Color.Gray;
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(850, 400);
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.Text = "Logout";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // AdminForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.pnlEvents);
            this.Controls.Add(this.pnlCreateEvent);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.btnLogout);
            this.Name = "AdminForm";
            this.Text = "Administrator Panel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AdminForm_Load);

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlCreateEvent.ResumeLayout(false);
            this.pnlCreateEvent.PerformLayout();
            this.pnlEvents.ResumeLayout(false);
            this.pnlEvents.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAdminName;
        private System.Windows.Forms.Label lblAdminLevel;
        private System.Windows.Forms.Label lblEventsCreated;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTotalBookings;
        
        private System.Windows.Forms.Panel pnlCreateEvent;
        private System.Windows.Forms.Label lblEventName;
        private System.Windows.Forms.TextBox txtEventName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblEventDate;
        private System.Windows.Forms.TextBox txtEventDate;
        private System.Windows.Forms.Label lblTicketPrice;
        private System.Windows.Forms.TextBox txtTicketPrice;
        private System.Windows.Forms.Label lblTotalTickets;
        private System.Windows.Forms.TextBox txtTotalTickets;
        private System.Windows.Forms.Button btnCreateEvent;
        
        private System.Windows.Forms.Panel pnlEvents;
        private System.Windows.Forms.Label lblEventsList;
        private System.Windows.Forms.DataGridView dgvEvents;
        
        private System.Windows.Forms.Button btnLogout;
    }
}
