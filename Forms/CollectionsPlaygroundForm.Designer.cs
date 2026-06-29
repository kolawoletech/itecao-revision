using System.Windows.Forms;

namespace Revision.Forms
{
    partial class CollectionsPlaygroundForm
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
            // List Controls
            this.gbList = new System.Windows.Forms.GroupBox();
            this.lblListItem = new System.Windows.Forms.Label();
            this.txtListItem = new System.Windows.Forms.TextBox();
            this.btnListAdd = new System.Windows.Forms.Button();
            this.btnListRemove = new System.Windows.Forms.Button();
            this.btnListContains = new System.Windows.Forms.Button();
            this.btnListClear = new System.Windows.Forms.Button();
            this.lstListDisplay = new System.Windows.Forms.ListBox();
            this.lblListCount = new System.Windows.Forms.Label();

            // Stack Controls
            this.gbStack = new System.Windows.Forms.GroupBox();
            this.lblStackItem = new System.Windows.Forms.Label();
            this.txtStackItem = new System.Windows.Forms.TextBox();
            this.btnStackPush = new System.Windows.Forms.Button();
            this.btnStackPop = new System.Windows.Forms.Button();
            this.btnStackPeek = new System.Windows.Forms.Button();
            this.btnStackClear = new System.Windows.Forms.Button();
            this.lstStackDisplay = new System.Windows.Forms.ListBox();
            this.lblStackCount = new System.Windows.Forms.Label();

            // Queue Controls
            this.gbQueue = new System.Windows.Forms.GroupBox();
            this.lblQueueItem = new System.Windows.Forms.Label();
            this.txtQueueItem = new System.Windows.Forms.TextBox();
            this.btnQueueEnqueue = new System.Windows.Forms.Button();
            this.btnQueueDequeue = new System.Windows.Forms.Button();
            this.btnQueuePeek = new System.Windows.Forms.Button();
            this.btnQueueClear = new System.Windows.Forms.Button();
            this.lstQueueDisplay = new System.Windows.Forms.ListBox();
            this.lblQueueCount = new System.Windows.Forms.Label();

            // Dictionary Controls
            this.gbDictionary = new System.Windows.Forms.GroupBox();
            this.lblDictKey = new System.Windows.Forms.Label();
            this.txtDictKey = new System.Windows.Forms.TextBox();
            this.lblDictValue = new System.Windows.Forms.Label();
            this.txtDictValue = new System.Windows.Forms.TextBox();
            this.btnDictAdd = new System.Windows.Forms.Button();
            this.btnDictRemove = new System.Windows.Forms.Button();
            this.btnDictLookup = new System.Windows.Forms.Button();
            this.btnDictClear = new System.Windows.Forms.Button();
            this.lstDictDisplay = new System.Windows.Forms.ListBox();
            this.lblDictCount = new System.Windows.Forms.Label();

            this.btnClose = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ==================
            // LIST GROUP BOX
            // ==================
            this.gbList.BackColor = System.Drawing.Color.LightBlue;
            this.gbList.Controls.Add(this.lblListCount);
            this.gbList.Controls.Add(this.lstListDisplay);
            this.gbList.Controls.Add(this.btnListClear);
            this.gbList.Controls.Add(this.btnListContains);
            this.gbList.Controls.Add(this.btnListRemove);
            this.gbList.Controls.Add(this.btnListAdd);
            this.gbList.Controls.Add(this.txtListItem);
            this.gbList.Controls.Add(this.lblListItem);
            this.gbList.Location = new System.Drawing.Point(10, 10);
            this.gbList.Size = new System.Drawing.Size(480, 280);
            this.gbList.TabIndex = 0;
            this.gbList.TabStop = false;
            this.gbList.Text = "LIST<T> - Ordered Collection (Random Access)";
            this.gbList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblListItem.Location = new System.Drawing.Point(10, 25);
            this.lblListItem.AutoSize = true;
            this.lblListItem.Text = "Item:";

            this.txtListItem.Location = new System.Drawing.Point(10, 45);
            this.txtListItem.Size = new System.Drawing.Size(200, 25);

            this.btnListAdd.BackColor = System.Drawing.Color.Green;
            this.btnListAdd.ForeColor = System.Drawing.Color.White;
            this.btnListAdd.Location = new System.Drawing.Point(220, 45);
            this.btnListAdd.Size = new System.Drawing.Size(80, 25);
            this.btnListAdd.Text = "Add";
            this.btnListAdd.Click += new System.EventHandler(this.btnListAdd_Click);

            this.btnListRemove.BackColor = System.Drawing.Color.Red;
            this.btnListRemove.ForeColor = System.Drawing.Color.White;
            this.btnListRemove.Location = new System.Drawing.Point(305, 45);
            this.btnListRemove.Size = new System.Drawing.Size(80, 25);
            this.btnListRemove.Text = "Remove";
            this.btnListRemove.Click += new System.EventHandler(this.btnListRemove_Click);

            this.btnListContains.BackColor = System.Drawing.Color.Orange;
            this.btnListContains.Location = new System.Drawing.Point(390, 45);
            this.btnListContains.Size = new System.Drawing.Size(80, 25);
            this.btnListContains.Text = "Contains?";
            this.btnListContains.Click += new System.EventHandler(this.btnListContains_Click);

            this.btnListClear.BackColor = System.Drawing.Color.Gray;
            this.btnListClear.ForeColor = System.Drawing.Color.White;
            this.btnListClear.Location = new System.Drawing.Point(220, 75);
            this.btnListClear.Size = new System.Drawing.Size(250, 25);
            this.btnListClear.Text = "Clear All";
            this.btnListClear.Click += new System.EventHandler(this.btnListClear_Click);

            this.lstListDisplay.Location = new System.Drawing.Point(10, 110);
            this.lstListDisplay.Size = new System.Drawing.Size(460, 130);
            this.lstListDisplay.Name = "lstListDisplay";

            this.lblListCount.Location = new System.Drawing.Point(10, 250);
            this.lblListCount.AutoSize = true;
            this.lblListCount.Text = "Count: 0";
            this.lblListCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ==================
            // STACK GROUP BOX
            // ==================
            this.gbStack.BackColor = System.Drawing.Color.LightCoral;
            this.gbStack.Controls.Add(this.lblStackCount);
            this.gbStack.Controls.Add(this.lstStackDisplay);
            this.gbStack.Controls.Add(this.btnStackClear);
            this.gbStack.Controls.Add(this.btnStackPeek);
            this.gbStack.Controls.Add(this.btnStackPop);
            this.gbStack.Controls.Add(this.btnStackPush);
            this.gbStack.Controls.Add(this.txtStackItem);
            this.gbStack.Controls.Add(this.lblStackItem);
            this.gbStack.Location = new System.Drawing.Point(500, 10);
            this.gbStack.Size = new System.Drawing.Size(480, 280);
            this.gbStack.TabIndex = 1;
            this.gbStack.TabStop = false;
            this.gbStack.Text = "STACK<T> - LIFO (Last In, First Out)";
            this.gbStack.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblStackItem.Location = new System.Drawing.Point(10, 25);
            this.lblStackItem.AutoSize = true;
            this.lblStackItem.Text = "Item:";

            this.txtStackItem.Location = new System.Drawing.Point(10, 45);
            this.txtStackItem.Size = new System.Drawing.Size(200, 25);

            this.btnStackPush.BackColor = System.Drawing.Color.Green;
            this.btnStackPush.ForeColor = System.Drawing.Color.White;
            this.btnStackPush.Location = new System.Drawing.Point(220, 45);
            this.btnStackPush.Size = new System.Drawing.Size(80, 25);
            this.btnStackPush.Text = "Push";
            this.btnStackPush.Click += new System.EventHandler(this.btnStackPush_Click);

            this.btnStackPop.BackColor = System.Drawing.Color.Red;
            this.btnStackPop.ForeColor = System.Drawing.Color.White;
            this.btnStackPop.Location = new System.Drawing.Point(305, 45);
            this.btnStackPop.Size = new System.Drawing.Size(80, 25);
            this.btnStackPop.Text = "Pop";
            this.btnStackPop.Click += new System.EventHandler(this.btnStackPop_Click);

            this.btnStackPeek.BackColor = System.Drawing.Color.Orange;
            this.btnStackPeek.Location = new System.Drawing.Point(390, 45);
            this.btnStackPeek.Size = new System.Drawing.Size(80, 25);
            this.btnStackPeek.Text = "Peek";
            this.btnStackPeek.Click += new System.EventHandler(this.btnStackPeek_Click);

            this.btnStackClear.BackColor = System.Drawing.Color.Gray;
            this.btnStackClear.ForeColor = System.Drawing.Color.White;
            this.btnStackClear.Location = new System.Drawing.Point(220, 75);
            this.btnStackClear.Size = new System.Drawing.Size(250, 25);
            this.btnStackClear.Text = "Clear All";
            this.btnStackClear.Click += new System.EventHandler(this.btnStackClear_Click);

            this.lstStackDisplay.Location = new System.Drawing.Point(10, 110);
            this.lstStackDisplay.Size = new System.Drawing.Size(460, 130);
            this.lstStackDisplay.Name = "lstStackDisplay";

            this.lblStackCount.Location = new System.Drawing.Point(10, 250);
            this.lblStackCount.AutoSize = true;
            this.lblStackCount.Text = "Count: 0";
            this.lblStackCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ==================
            // QUEUE GROUP BOX
            // ==================
            this.gbQueue.BackColor = System.Drawing.Color.LightGreen;
            this.gbQueue.Controls.Add(this.lblQueueCount);
            this.gbQueue.Controls.Add(this.lstQueueDisplay);
            this.gbQueue.Controls.Add(this.btnQueueClear);
            this.gbQueue.Controls.Add(this.btnQueuePeek);
            this.gbQueue.Controls.Add(this.btnQueueDequeue);
            this.gbQueue.Controls.Add(this.btnQueueEnqueue);
            this.gbQueue.Controls.Add(this.txtQueueItem);
            this.gbQueue.Controls.Add(this.lblQueueItem);
            this.gbQueue.Location = new System.Drawing.Point(990, 10);
            this.gbQueue.Size = new System.Drawing.Size(480, 280);
            this.gbQueue.TabIndex = 2;
            this.gbQueue.TabStop = false;
            this.gbQueue.Text = "QUEUE<T> - FIFO (First In, First Out)";
            this.gbQueue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblQueueItem.Location = new System.Drawing.Point(10, 25);
            this.lblQueueItem.AutoSize = true;
            this.lblQueueItem.Text = "Item:";

            this.txtQueueItem.Location = new System.Drawing.Point(10, 45);
            this.txtQueueItem.Size = new System.Drawing.Size(200, 25);

            this.btnQueueEnqueue.BackColor = System.Drawing.Color.Green;
            this.btnQueueEnqueue.ForeColor = System.Drawing.Color.White;
            this.btnQueueEnqueue.Location = new System.Drawing.Point(220, 45);
            this.btnQueueEnqueue.Size = new System.Drawing.Size(80, 25);
            this.btnQueueEnqueue.Text = "Enqueue";
            this.btnQueueEnqueue.Click += new System.EventHandler(this.btnQueueEnqueue_Click);

            this.btnQueueDequeue.BackColor = System.Drawing.Color.Red;
            this.btnQueueDequeue.ForeColor = System.Drawing.Color.White;
            this.btnQueueDequeue.Location = new System.Drawing.Point(305, 45);
            this.btnQueueDequeue.Size = new System.Drawing.Size(80, 25);
            this.btnQueueDequeue.Text = "Dequeue";
            this.btnQueueDequeue.Click += new System.EventHandler(this.btnQueueDequeue_Click);

            this.btnQueuePeek.BackColor = System.Drawing.Color.Orange;
            this.btnQueuePeek.Location = new System.Drawing.Point(390, 45);
            this.btnQueuePeek.Size = new System.Drawing.Size(80, 25);
            this.btnQueuePeek.Text = "Peek";
            this.btnQueuePeek.Click += new System.EventHandler(this.btnQueuePeek_Click);

            this.btnQueueClear.BackColor = System.Drawing.Color.Gray;
            this.btnQueueClear.ForeColor = System.Drawing.Color.White;
            this.btnQueueClear.Location = new System.Drawing.Point(220, 75);
            this.btnQueueClear.Size = new System.Drawing.Size(250, 25);
            this.btnQueueClear.Text = "Clear All";
            this.btnQueueClear.Click += new System.EventHandler(this.btnQueueClear_Click);

            this.lstQueueDisplay.Location = new System.Drawing.Point(10, 110);
            this.lstQueueDisplay.Size = new System.Drawing.Size(460, 130);
            this.lstQueueDisplay.Name = "lstQueueDisplay";

            this.lblQueueCount.Location = new System.Drawing.Point(10, 250);
            this.lblQueueCount.AutoSize = true;
            this.lblQueueCount.Text = "Count: 0";
            this.lblQueueCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ==================
            // DICTIONARY GROUP BOX
            // ==================
            this.gbDictionary.BackColor = System.Drawing.Color.LightYellow;
            this.gbDictionary.Controls.Add(this.lblDictCount);
            this.gbDictionary.Controls.Add(this.lstDictDisplay);
            this.gbDictionary.Controls.Add(this.btnDictClear);
            this.gbDictionary.Controls.Add(this.btnDictLookup);
            this.gbDictionary.Controls.Add(this.btnDictRemove);
            this.gbDictionary.Controls.Add(this.btnDictAdd);
            this.gbDictionary.Controls.Add(this.txtDictValue);
            this.gbDictionary.Controls.Add(this.lblDictValue);
            this.gbDictionary.Controls.Add(this.txtDictKey);
            this.gbDictionary.Controls.Add(this.lblDictKey);
            this.gbDictionary.Location = new System.Drawing.Point(10, 300);
            this.gbDictionary.Size = new System.Drawing.Size(1460, 280);
            this.gbDictionary.TabIndex = 3;
            this.gbDictionary.TabStop = false;
            this.gbDictionary.Text = "DICTIONARY<K,V> - Key-Value Pairs (Fast Lookup)";
            this.gbDictionary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);

            this.lblDictKey.Location = new System.Drawing.Point(10, 25);
            this.lblDictKey.AutoSize = true;
            this.lblDictKey.Text = "Key:";

            this.txtDictKey.Location = new System.Drawing.Point(10, 45);
            this.txtDictKey.Size = new System.Drawing.Size(150, 25);

            this.lblDictValue.Location = new System.Drawing.Point(170, 25);
            this.lblDictValue.AutoSize = true;
            this.lblDictValue.Text = "Value:";

            this.txtDictValue.Location = new System.Drawing.Point(170, 45);
            this.txtDictValue.Size = new System.Drawing.Size(150, 25);

            this.btnDictAdd.BackColor = System.Drawing.Color.Green;
            this.btnDictAdd.ForeColor = System.Drawing.Color.White;
            this.btnDictAdd.Location = new System.Drawing.Point(330, 45);
            this.btnDictAdd.Size = new System.Drawing.Size(80, 25);
            this.btnDictAdd.Text = "Add";
            this.btnDictAdd.Click += new System.EventHandler(this.btnDictAdd_Click);

            this.btnDictRemove.BackColor = System.Drawing.Color.Red;
            this.btnDictRemove.ForeColor = System.Drawing.Color.White;
            this.btnDictRemove.Location = new System.Drawing.Point(415, 45);
            this.btnDictRemove.Size = new System.Drawing.Size(80, 25);
            this.btnDictRemove.Text = "Remove";
            this.btnDictRemove.Click += new System.EventHandler(this.btnDictRemove_Click);

            this.btnDictLookup.BackColor = System.Drawing.Color.Orange;
            this.btnDictLookup.Location = new System.Drawing.Point(500, 45);
            this.btnDictLookup.Size = new System.Drawing.Size(80, 25);
            this.btnDictLookup.Text = "Lookup";
            this.btnDictLookup.Click += new System.EventHandler(this.btnDictLookup_Click);

            this.btnDictClear.BackColor = System.Drawing.Color.Gray;
            this.btnDictClear.ForeColor = System.Drawing.Color.White;
            this.btnDictClear.Location = new System.Drawing.Point(585, 45);
            this.btnDictClear.Size = new System.Drawing.Size(80, 25);
            this.btnDictClear.Text = "Clear All";
            this.btnDictClear.Click += new System.EventHandler(this.btnDictClear_Click);

            this.lstDictDisplay.Location = new System.Drawing.Point(10, 80);
            this.lstDictDisplay.Size = new System.Drawing.Size(1440, 160);
            this.lstDictDisplay.Name = "lstDictDisplay";

            this.lblDictCount.Location = new System.Drawing.Point(10, 250);
            this.lblDictCount.AutoSize = true;
            this.lblDictCount.Text = "Count: 0";
            this.lblDictCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ==================
            // CLOSE BUTTON
            // ==================
            this.btnClose.BackColor = System.Drawing.Color.DarkGray;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.Location = new System.Drawing.Point(1350, 590);
            this.btnClose.Size = new System.Drawing.Size(120, 30);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ==================
            // FORM
            // ==================
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1480, 630);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDictionary);
            this.Controls.Add(this.gbQueue);
            this.Controls.Add(this.gbStack);
            this.Controls.Add(this.gbList);
            this.Name = "CollectionsPlaygroundForm";
            this.Text = "Collections Playground";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.CollectionsPlaygroundForm_Load);

            this.ResumeLayout(false);
        }

        // List Controls
        private System.Windows.Forms.GroupBox gbList;
        private System.Windows.Forms.Label lblListItem;
        private System.Windows.Forms.TextBox txtListItem;
        private System.Windows.Forms.Button btnListAdd;
        private System.Windows.Forms.Button btnListRemove;
        private System.Windows.Forms.Button btnListContains;
        private System.Windows.Forms.Button btnListClear;
        private System.Windows.Forms.ListBox lstListDisplay;
        private System.Windows.Forms.Label lblListCount;

        // Stack Controls
        private System.Windows.Forms.GroupBox gbStack;
        private System.Windows.Forms.Label lblStackItem;
        private System.Windows.Forms.TextBox txtStackItem;
        private System.Windows.Forms.Button btnStackPush;
        private System.Windows.Forms.Button btnStackPop;
        private System.Windows.Forms.Button btnStackPeek;
        private System.Windows.Forms.Button btnStackClear;
        private System.Windows.Forms.ListBox lstStackDisplay;
        private System.Windows.Forms.Label lblStackCount;

        // Queue Controls
        private System.Windows.Forms.GroupBox gbQueue;
        private System.Windows.Forms.Label lblQueueItem;
        private System.Windows.Forms.TextBox txtQueueItem;
        private System.Windows.Forms.Button btnQueueEnqueue;
        private System.Windows.Forms.Button btnQueueDequeue;
        private System.Windows.Forms.Button btnQueuePeek;
        private System.Windows.Forms.Button btnQueueClear;
        private System.Windows.Forms.ListBox lstQueueDisplay;
        private System.Windows.Forms.Label lblQueueCount;

        // Dictionary Controls
        private System.Windows.Forms.GroupBox gbDictionary;
        private System.Windows.Forms.Label lblDictKey;
        private System.Windows.Forms.TextBox txtDictKey;
        private System.Windows.Forms.Label lblDictValue;
        private System.Windows.Forms.TextBox txtDictValue;
        private System.Windows.Forms.Button btnDictAdd;
        private System.Windows.Forms.Button btnDictRemove;
        private System.Windows.Forms.Button btnDictLookup;
        private System.Windows.Forms.Button btnDictClear;
        private System.Windows.Forms.ListBox lstDictDisplay;
        private System.Windows.Forms.Label lblDictCount;

        // Close Button
        private System.Windows.Forms.Button btnClose;
    }
}
