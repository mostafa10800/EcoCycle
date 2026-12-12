using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class UserForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel         pnlHeader;
        private Label         lblTitle;
        private Button        btnLogout;
        private Panel         pnlProfile;
        private Label         lblProfileTitle;
        private Panel         pnlPts;
        private Label         lblPtsCaption;
        internal Label        lblMyPoints;
        private Panel         pnlItemCount;
        private Label         lblItemsCaption;
        internal Label        lblMyItems;
        private Panel         pnlWt;
        private Label         lblWeightCaption;
        internal Label        lblMyWeight;
        private Panel         pnlRank;
        private Label         lblRankCaption;
        internal Label        lblMyRank;
        private Button        btnSubmit;
        private Button        btnSave;
        private Button        btnLoad;
        private Panel         pnlRight;
        private Label         lblGridTitle;
        internal DataGridView dgvMyItems;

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
            this.btnLogout        = new Button();
            this.pnlProfile       = new Panel();
            this.lblProfileTitle  = new Label();
            this.pnlPts           = new Panel();
            this.lblPtsCaption    = new Label();
            this.lblMyPoints      = new Label();
            this.pnlItemCount     = new Panel();
            this.lblItemsCaption  = new Label();
            this.lblMyItems       = new Label();
            this.pnlWt            = new Panel();
            this.lblWeightCaption = new Label();
            this.lblMyWeight      = new Label();
            this.pnlRank          = new Panel();
            this.lblRankCaption   = new Label();
            this.lblMyRank        = new Label();
            this.btnSubmit        = new Button();
            this.btnSave          = new Button();
            this.btnLoad          = new Button();
            this.pnlRight         = new Panel();
            this.lblGridTitle     = new Label();
            this.dgvMyItems       = new DataGridView();

            this.SuspendLayout();

            
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 58;
            this.pnlHeader.BackColor = Color.FromArgb(34, 139, 34);
            this.pnlHeader.Resize   += new System.EventHandler(this.pnlHeader_Resize);

            this.lblTitle.Text      = "EcoCycle  -  My Dashboard";
            this.lblTitle.Font      = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location  = new Point(14, 15);
            this.lblTitle.AutoSize  = true;

            this.btnLogout.Text                      = "Logout";
            this.btnLogout.Location                  = new Point(860, 13);
            this.btnLogout.Size                      = new Size(90, 32);
            this.btnLogout.BackColor                 = Color.FromArgb(180, 50, 50);
            this.btnLogout.ForeColor                 = Color.White;
            this.btnLogout.FlatStyle                 = FlatStyle.Flat;
            this.btnLogout.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLogout.Cursor                    = Cursors.Hand;
            this.btnLogout.Anchor                    = AnchorStyles.Top | AnchorStyles.Right;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Click                    += new System.EventHandler(this.btnLogout_Click);

           
            this.pnlProfile.Controls.Add(this.lblProfileTitle);
            this.pnlProfile.Controls.Add(this.pnlPts);
            this.pnlProfile.Controls.Add(this.pnlItemCount);
            this.pnlProfile.Controls.Add(this.pnlWt);
            this.pnlProfile.Controls.Add(this.pnlRank);
            this.pnlProfile.Controls.Add(this.btnSubmit);
            this.pnlProfile.Controls.Add(this.btnSave);
            this.pnlProfile.Controls.Add(this.btnLoad);
            this.pnlProfile.Dock      = DockStyle.Left;
            this.pnlProfile.Width     = 228;
            this.pnlProfile.BackColor = Color.White;

            this.lblProfileTitle.Text      = "My Profile";
            this.lblProfileTitle.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblProfileTitle.ForeColor = Color.FromArgb(34, 100, 34);
            this.lblProfileTitle.Location  = new Point(16, 18);
            this.lblProfileTitle.AutoSize  = true;

            
            this.pnlPts.Controls.Add(this.lblPtsCaption);
            this.pnlPts.Controls.Add(this.lblMyPoints);
            this.pnlPts.Location  = new Point(14, 60);
            this.pnlPts.Size      = new Size(198, 84);
            this.pnlPts.BackColor = Color.FromArgb(230, 255, 230);

            this.lblPtsCaption.Text      = "Total Points";
            this.lblPtsCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblPtsCaption.ForeColor = Color.Gray;
            this.lblPtsCaption.Location  = new Point(10, 8);
            this.lblPtsCaption.AutoSize  = true;

            this.lblMyPoints.Text      = "0";
            this.lblMyPoints.Font      = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblMyPoints.ForeColor = Color.FromArgb(34, 120, 34);
            this.lblMyPoints.Location  = new Point(10, 26);
            this.lblMyPoints.AutoSize  = true;

          
            this.pnlItemCount.Controls.Add(this.lblItemsCaption);
            this.pnlItemCount.Controls.Add(this.lblMyItems);
            this.pnlItemCount.Location  = new Point(14, 158);
            this.pnlItemCount.Size      = new Size(198, 84);
            this.pnlItemCount.BackColor = Color.FromArgb(215, 248, 255);

            this.lblItemsCaption.Text      = "Items Submitted";
            this.lblItemsCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblItemsCaption.ForeColor = Color.Gray;
            this.lblItemsCaption.Location  = new Point(10, 8);
            this.lblItemsCaption.AutoSize  = true;

            this.lblMyItems.Text      = "0";
            this.lblMyItems.Font      = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblMyItems.ForeColor = Color.FromArgb(20, 80, 160);
            this.lblMyItems.Location  = new Point(10, 26);
            this.lblMyItems.AutoSize  = true;

            
            this.pnlWt.Controls.Add(this.lblWeightCaption);
            this.pnlWt.Controls.Add(this.lblMyWeight);
            this.pnlWt.Location  = new Point(14, 256);
            this.pnlWt.Size      = new Size(198, 84);
            this.pnlWt.BackColor = Color.FromArgb(255, 250, 215);

            this.lblWeightCaption.Text      = "Total Weight";
            this.lblWeightCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblWeightCaption.ForeColor = Color.Gray;
            this.lblWeightCaption.Location  = new Point(10, 8);
            this.lblWeightCaption.AutoSize  = true;

            this.lblMyWeight.Text      = "0 kg";
            this.lblMyWeight.Font      = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblMyWeight.ForeColor = Color.FromArgb(130, 80, 0);
            this.lblMyWeight.Location  = new Point(10, 30);
            this.lblMyWeight.AutoSize  = true;

            
            this.pnlRank.Controls.Add(this.lblRankCaption);
            this.pnlRank.Controls.Add(this.lblMyRank);
            this.pnlRank.Location  = new Point(14, 354);
            this.pnlRank.Size      = new Size(198, 84);
            this.pnlRank.BackColor = Color.FromArgb(242, 220, 255);

            this.lblRankCaption.Text      = "My Rank";
            this.lblRankCaption.Font      = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.lblRankCaption.ForeColor = Color.Gray;
            this.lblRankCaption.Location  = new Point(10, 8);
            this.lblRankCaption.AutoSize  = true;

            this.lblMyRank.Text      = "#-";
            this.lblMyRank.Font      = new Font("Segoe UI", 26F, FontStyle.Bold);
            this.lblMyRank.ForeColor = Color.FromArgb(90, 30, 150);
            this.lblMyRank.Location  = new Point(10, 26);
            this.lblMyRank.AutoSize  = true;

            
            this.btnSubmit.Text                      = "Submit New Item";
            this.btnSubmit.Location                  = new Point(14, 460);
            this.btnSubmit.Size                      = new Size(198, 48);
            this.btnSubmit.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnSubmit.ForeColor                 = Color.White;
            this.btnSubmit.FlatStyle                 = FlatStyle.Flat;
            this.btnSubmit.Font                      = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnSubmit.Cursor                    = Cursors.Hand;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.Click                    += new System.EventHandler(this.btnSubmit_Click);
            
            this.btnSave.Text                      = "Save Data";
            this.btnSave.Location                  = new Point(14, 518);
            this.btnSave.Size                      = new Size(198, 40);
            this.btnSave.BackColor                 = Color.FromArgb(30, 110, 185);
            this.btnSave.ForeColor                 = Color.White;
            this.btnSave.FlatStyle                 = FlatStyle.Flat;
            this.btnSave.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSave.Cursor                    = Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Click                    += new System.EventHandler(this.btnSave_Click);

           
            this.btnLoad.Text                      = "Load Data";
            this.btnLoad.Location                  = new Point(14, 566);
            this.btnLoad.Size                      = new Size(198, 40);
            this.btnLoad.BackColor                 = Color.FromArgb(155, 100, 28);
            this.btnLoad.ForeColor                 = Color.White;
            this.btnLoad.FlatStyle                 = FlatStyle.Flat;
            this.btnLoad.Font                      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnLoad.Cursor                    = Cursors.Hand;
            this.btnLoad.FlatAppearance.BorderSize = 0;
            this.btnLoad.Click                    += new System.EventHandler(this.btnLoad_Click);


            
            this.pnlRight.Controls.Add(this.dgvMyItems);
            this.pnlRight.Controls.Add(this.lblGridTitle);
            this.pnlRight.Dock = DockStyle.Fill;

            this.lblGridTitle.Text      = "My Submitted Items";
            this.lblGridTitle.Font      = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblGridTitle.ForeColor = Color.FromArgb(34, 100, 34);
            this.lblGridTitle.Dock      = DockStyle.Top;
            this.lblGridTitle.Height    = 36;
            this.lblGridTitle.TextAlign = ContentAlignment.MiddleLeft;
            this.lblGridTitle.Padding   = new Padding(8, 0, 0, 0);

            this.dgvMyItems.Dock                          = DockStyle.Fill;
            this.dgvMyItems.ReadOnly                      = true;
            this.dgvMyItems.AllowUserToAddRows            = false;
            this.dgvMyItems.AllowUserToDeleteRows         = false;
            this.dgvMyItems.SelectionMode                 = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyItems.MultiSelect                   = false;
            this.dgvMyItems.AutoSizeColumnsMode           = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyItems.BackgroundColor               = Color.White;
            this.dgvMyItems.BorderStyle                   = BorderStyle.None;
            this.dgvMyItems.GridColor                     = Color.FromArgb(195, 230, 195);
            this.dgvMyItems.RowHeadersVisible             = false;
            this.dgvMyItems.EnableHeadersVisualStyles     = false;
            this.dgvMyItems.ColumnHeadersHeight           = 34;
            this.dgvMyItems.ColumnHeadersHeightSizeMode   = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvMyItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(34, 120, 34);
            this.dgvMyItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvMyItems.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.dgvMyItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvMyItems.DefaultCellStyle.SelectionBackColor     = Color.FromArgb(180, 230, 180);
            this.dgvMyItems.DefaultCellStyle.SelectionForeColor     = Color.Black;
            this.dgvMyItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 250, 238);
            this.dgvMyItems.RowTemplate.Height = 26;
            
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "EcoCycle  -  My Dashboard";
            this.Size                = new Size(980, 660);
            this.MinimumSize         = new Size(820, 520);
            this.StartPosition       = FormStartPosition.CenterScreen;
            this.BackColor           = Color.FromArgb(245, 250, 245);
            this.Font                = new Font("Segoe UI", 9F);

            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlProfile);
            this.Controls.Add(this.pnlHeader);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
