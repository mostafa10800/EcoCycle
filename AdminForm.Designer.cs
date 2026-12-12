using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel         pnlHeader;
        internal Label        lblTitle;
        internal Label        lblWelcome;
        private Button        btnLogout;
        private Panel         pnlStatus;
        internal Label        lblStatusItems;
        internal Label        lblStatusWeight;
        internal Label        lblStatusPoints;
        private TabControl    tabMain;
        private TabPage       tabItems;
        private TabPage       tabUsers;
        private Panel         pnlItemArea;
        private Panel         pnlItemBtns;
        internal DataGridView dgvItems;
        private Button        btnAddItem;
        private Button        btnDeleteItem;
        private Button        btnClearAll;
        private Button        btnSave;
        private Button        btnLoad;
        private Button        btnStats;
        private Panel         pnlUserArea;
        private Panel         pnlUserBtns;
        internal DataGridView dgvUsers;
        private Button        btnAddUser;
        private Button        btnDeleteUser;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components       = new System.ComponentModel.Container();
            this.pnlHeader        = new Panel();
            this.lblTitle         = new Label();
            this.lblWelcome       = new Label();
            this.btnLogout        = new Button();
            this.pnlStatus        = new Panel();
            this.lblStatusItems   = new Label();
            this.lblStatusWeight  = new Label();
            this.lblStatusPoints  = new Label();
            this.tabMain          = new TabControl();
            this.tabItems         = new TabPage();
            this.tabUsers         = new TabPage();
            this.pnlItemArea      = new Panel();
            this.pnlItemBtns      = new Panel();
            this.dgvItems         = new DataGridView();
            this.btnAddItem       = new Button();
            this.btnDeleteItem    = new Button();
            this.btnClearAll      = new Button();
            this.btnSave          = new Button();
            this.btnLoad          = new Button();
            this.btnStats         = new Button();
            this.pnlUserArea      = new Panel();
            this.pnlUserBtns      = new Panel();
            this.dgvUsers         = new DataGridView();
            this.btnAddUser       = new Button();
            this.btnDeleteUser    = new Button();

            this.SuspendLayout();

            
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 58;
            this.pnlHeader.BackColor = Color.FromArgb(34, 139, 34);
            this.pnlHeader.Resize   += new System.EventHandler(this.pnlHeader_Resize);

            this.lblTitle.Text      = "EcoCycle  -  Admin Dashboard";
            this.lblTitle.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location  = new Point(14, 10);
            this.lblTitle.AutoSize  = true;

            this.lblWelcome.Text      = "Welcome, admin";
            this.lblWelcome.Font      = new Font("Segoe UI", 9F);
            this.lblWelcome.ForeColor = Color.FromArgb(200, 245, 200);
            this.lblWelcome.Location  = new Point(14, 36);
            this.lblWelcome.AutoSize  = true;

            this.btnLogout.Text                      = "Logout";
            this.btnLogout.Location                  = new Point(950, 13);
            this.btnLogout.Size                      = new Size(90, 32);
            this.btnLogout.BackColor                 = Color.FromArgb(180, 50, 50);
            this.btnLogout.ForeColor                 = Color.White;
            this.btnLogout.FlatStyle                 = FlatStyle.Flat;
            this.btnLogout.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLogout.Cursor                    = Cursors.Hand;
            this.btnLogout.Anchor                    = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Click                    += new System.EventHandler(this.btnLogout_Click);

            
            this.pnlStatus.Controls.Add(this.lblStatusItems);
            this.pnlStatus.Controls.Add(this.lblStatusWeight);
            this.pnlStatus.Controls.Add(this.lblStatusPoints);
            this.pnlStatus.Dock      = DockStyle.Bottom;
            this.pnlStatus.Height    = 36;
            this.pnlStatus.BackColor = Color.FromArgb(22, 100, 22);

            this.lblStatusItems.Text      = "Total Items: 0";
            this.lblStatusItems.ForeColor = Color.White;
            this.lblStatusItems.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatusItems.Location  = new Point(16, 9);
            this.lblStatusItems.AutoSize  = true;

            this.lblStatusWeight.Text      = "Total Weight: 0 kg";
            this.lblStatusWeight.ForeColor = Color.White;
            this.lblStatusWeight.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatusWeight.Location  = new Point(180, 9);
            this.lblStatusWeight.AutoSize  = true;

            this.lblStatusPoints.Text      = "Total Points: 0";
            this.lblStatusPoints.ForeColor = Color.LightGreen;
            this.lblStatusPoints.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatusPoints.Location  = new Point(400, 9);
            this.lblStatusPoints.AutoSize  = true;

            
            this.tabMain.Controls.Add(this.tabItems);
            this.tabMain.Controls.Add(this.tabUsers);
            this.tabMain.Dock = DockStyle.Fill;
            this.tabMain.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            
            this.tabItems.Controls.Add(this.pnlItemArea);
            this.tabItems.Text      = "  Recycling Items  ";
            this.tabItems.BackColor = Color.FromArgb(245, 250, 245);

            this.pnlItemArea.Controls.Add(this.dgvItems);
            this.pnlItemArea.Controls.Add(this.pnlItemBtns);
            this.pnlItemArea.Dock = DockStyle.Fill;

            this.pnlItemBtns.Controls.Add(this.btnAddItem);
            this.pnlItemBtns.Controls.Add(this.btnDeleteItem);
            this.pnlItemBtns.Controls.Add(this.btnStats);
            this.pnlItemBtns.Controls.Add(this.btnSave);
            this.pnlItemBtns.Controls.Add(this.btnLoad);
            this.pnlItemBtns.Controls.Add(this.btnClearAll);
            this.pnlItemBtns.Dock      = DockStyle.Left;
            this.pnlItemBtns.Width     = 155;
            this.pnlItemBtns.BackColor = Color.FromArgb(232, 245, 232);

            this.btnAddItem.Text                      = "Add Item";
            this.btnAddItem.Location                  = new Point(10, 14);
            this.btnAddItem.Size                      = new Size(133, 40);
            this.btnAddItem.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnAddItem.ForeColor                 = Color.White;
            this.btnAddItem.FlatStyle                 = FlatStyle.Flat;
            this.btnAddItem.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAddItem.Cursor                    = Cursors.Hand;
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.Click                    += new System.EventHandler(this.btnAddItem_Click);

            this.btnDeleteItem.Text                      = "Delete Item";
            this.btnDeleteItem.Location                  = new Point(10, 66);
            this.btnDeleteItem.Size                      = new Size(133, 40);
            this.btnDeleteItem.BackColor                 = Color.FromArgb(185, 50, 50);
            this.btnDeleteItem.ForeColor                 = Color.White;
            this.btnDeleteItem.FlatStyle                 = FlatStyle.Flat;
            this.btnDeleteItem.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDeleteItem.Cursor                    = Cursors.Hand;
            this.btnDeleteItem.FlatAppearance.BorderSize = 0;
            this.btnDeleteItem.Click                    += new System.EventHandler(this.btnDeleteItem_Click);

            this.btnStats.Text                      = "Statistics";
            this.btnStats.Location                  = new Point(10, 118);
            this.btnStats.Size                      = new Size(133, 40);
            this.btnStats.BackColor                 = Color.FromArgb(95, 50, 160);
            this.btnStats.ForeColor                 = Color.White;
            this.btnStats.FlatStyle                 = FlatStyle.Flat;
            this.btnStats.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnStats.Cursor                    = Cursors.Hand;
            this.btnStats.FlatAppearance.BorderSize = 0;
            this.btnStats.Click                    += new System.EventHandler(this.btnStats_Click);

            this.btnSave.Text                      = "Save Data";
            this.btnSave.Location                  = new Point(10, 170);
            this.btnSave.Size                      = new Size(133, 40);
            this.btnSave.BackColor                 = Color.FromArgb(30, 110, 185);
            this.btnSave.ForeColor                 = Color.White;
            this.btnSave.FlatStyle                 = FlatStyle.Flat;
            this.btnSave.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSave.Cursor                    = Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click                    += new System.EventHandler(this.btnSave_Click);

            this.btnLoad.Text                      = "Load Data";
            this.btnLoad.Location                  = new Point(10, 222);
            this.btnLoad.Size                      = new Size(133, 40);
            this.btnLoad.BackColor                 = Color.FromArgb(155, 100, 28);
            this.btnLoad.ForeColor                 = Color.White;
            this.btnLoad.FlatStyle                 = FlatStyle.Flat;
            this.btnLoad.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLoad.Cursor                    = Cursors.Hand;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.Click                    += new System.EventHandler(this.btnLoad_Click);

            this.btnClearAll.Text                      = "Clear All";
            this.btnClearAll.Location                  = new Point(10, 274);
            this.btnClearAll.Size                      = new Size(133, 40);
            this.btnClearAll.BackColor                 = Color.FromArgb(110, 110, 110);
            this.btnClearAll.ForeColor                 = Color.White;
            this.btnClearAll.FlatStyle                 = FlatStyle.Flat;
            this.btnClearAll.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnClearAll.Cursor                    = Cursors.Hand;
            this.btnClearAll.FlatAppearance.BorderSize = 0;
            this.btnClearAll.Click                    += new System.EventHandler(this.btnClearAll_Click);

            this.dgvItems.Dock                          = DockStyle.Fill;
            this.dgvItems.ReadOnly                      = true;
            this.dgvItems.AllowUserToAddRows            = false;
            this.dgvItems.AllowUserToDeleteRows         = false;
            this.dgvItems.SelectionMode                 = DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.MultiSelect                   = false;
            this.dgvItems.AutoSizeColumnsMode           = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.BackgroundColor               = Color.White;
            this.dgvItems.BorderStyle                   = BorderStyle.None;
            this.dgvItems.GridColor                     = Color.FromArgb(195, 230, 195);
            this.dgvItems.RowHeadersVisible             = false;
            this.dgvItems.EnableHeadersVisualStyles     = false;
            this.dgvItems.ColumnHeadersHeight           = 34;
            this.dgvItems.ColumnHeadersHeightSizeMode   = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 120, 34);
            this.dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvItems.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvItems.DefaultCellStyle.SelectionBackColor     = Color.FromArgb(180, 230, 180);
            this.dgvItems.DefaultCellStyle.SelectionForeColor     = Color.Black;
            this.dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 250, 238);
            this.dgvItems.RowTemplate.Height = 26;

            
            this.tabUsers.Controls.Add(this.pnlUserArea);
            this.tabUsers.Text      = "  User Management  ";
            this.tabUsers.BackColor = Color.FromArgb(245, 250, 245);

            this.pnlUserArea.Controls.Add(this.dgvUsers);
            this.pnlUserArea.Controls.Add(this.pnlUserBtns);
            this.pnlUserArea.Dock = DockStyle.Fill;

            this.pnlUserBtns.Controls.Add(this.btnAddUser);
            this.pnlUserBtns.Controls.Add(this.btnDeleteUser);
            this.pnlUserBtns.Dock      = DockStyle.Left;
            this.pnlUserBtns.Width     = 155;
            this.pnlUserBtns.BackColor = Color.FromArgb(232, 245, 232);

            this.btnAddUser.Text                      = "Add User";
            this.btnAddUser.Location                  = new Point(10, 14);
            this.btnAddUser.Size                      = new Size(133, 40);
            this.btnAddUser.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnAddUser.ForeColor                 = Color.White;
            this.btnAddUser.FlatStyle                 = FlatStyle.Flat;
            this.btnAddUser.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnAddUser.Cursor                    = Cursors.Hand;
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.Click                    += new System.EventHandler(this.btnAddUser_Click);

            this.btnDeleteUser.Text                      = "Delete User";
            this.btnDeleteUser.Location                  = new Point(10, 66);
            this.btnDeleteUser.Size                      = new Size(133, 40);
            this.btnDeleteUser.BackColor                 = Color.FromArgb(185, 50, 50);
            this.btnDeleteUser.ForeColor                 = Color.White;
            this.btnDeleteUser.FlatStyle                 = FlatStyle.Flat;
            this.btnDeleteUser.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDeleteUser.Cursor                    = Cursors.Hand;
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.Click                    += new System.EventHandler(this.btnDeleteUser_Click);

            this.dgvUsers.Dock                          = DockStyle.Fill;
            this.dgvUsers.ReadOnly                      = true;
            this.dgvUsers.AllowUserToAddRows            = false;
            this.dgvUsers.AllowUserToDeleteRows         = false;
            this.dgvUsers.SelectionMode                 = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.MultiSelect                   = false;
            this.dgvUsers.AutoSizeColumnsMode           = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor               = Color.White;
            this.dgvUsers.BorderStyle                   = BorderStyle.None;
            this.dgvUsers.GridColor                     = Color.FromArgb(195, 230, 195);
            this.dgvUsers.RowHeadersVisible             = false;
            this.dgvUsers.EnableHeadersVisualStyles     = false;
            this.dgvUsers.ColumnHeadersHeight           = 34;
            this.dgvUsers.ColumnHeadersHeightSizeMode   = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 120, 34);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvUsers.DefaultCellStyle.SelectionBackColor     = Color.FromArgb(180, 230, 180);
            this.dgvUsers.DefaultCellStyle.SelectionForeColor     = Color.Black;
            this.dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 250, 238);
            this.dgvUsers.RowTemplate.Height = 26;

     
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "EcoCycle  -  Admin Dashboard";
            this.Size                = new Size(1060, 680);
            this.MinimumSize         = new Size(900, 550);
            this.StartPosition       = FormStartPosition.CenterScreen;
            this.BackColor           = Color.FromArgb(245, 250, 245);
            this.Font                = new Font("Segoe UI", 9F);

            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.pnlHeader);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
