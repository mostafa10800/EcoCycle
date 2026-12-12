using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class StatsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel       pnlHeader;
        private Label       lblTitle;
        private RichTextBox rtbStats;
        private Button      btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader  = new Panel();
            this.lblTitle   = new Label();
            this.rtbStats   = new RichTextBox();
            this.btnClose   = new Button();

            this.SuspendLayout();

           
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 54;
            this.pnlHeader.BackColor = Color.FromArgb(34, 139, 34);

            this.lblTitle.Text      = "Statistics Report";
            this.lblTitle.Font      = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Dock      = DockStyle.Fill;
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            
            this.rtbStats.Location    = new Point(18, 68);
            this.rtbStats.Size        = new Size(510, 440);
            this.rtbStats.ReadOnly    = true;
            this.rtbStats.Font        = new Font("Consolas", 10F);
            this.rtbStats.BackColor   = Color.White;
            this.rtbStats.BorderStyle = BorderStyle.FixedSingle;
            this.rtbStats.ScrollBars  = RichTextBoxScrollBars.Vertical;
            this.rtbStats.Anchor      = AnchorStyles.Top | AnchorStyles.Left |
                                        AnchorStyles.Bottom | AnchorStyles.Right;

            
            this.btnClose.Text                      = "Close";
            this.btnClose.Location                  = new Point(220, 522);
            this.btnClose.Size                      = new Size(108, 36);
            this.btnClose.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnClose.ForeColor                 = Color.White;
            this.btnClose.FlatStyle                 = FlatStyle.Flat;
            this.btnClose.Font                      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnClose.Cursor                    = Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.Anchor                    = AnchorStyles.Bottom;
            this.btnClose.Click                    += new System.EventHandler(this.btnClose_Click);

            
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "Statistics Report";
            this.Size                = new Size(560, 590);
            this.StartPosition       = FormStartPosition.CenterParent;
            this.FormBorderStyle     = FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.BackColor           = Color.FromArgb(245, 250, 245);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.rtbStats);
            this.Controls.Add(this.btnClose);

            this.ResumeLayout(false);
        }
    }
}
