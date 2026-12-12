using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class AddUserForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel    pnlHeader;
        private Label    lblHeaderTitle;
        private Label    lblUsername;
        private TextBox  txtUsername;
        private Label    lblPassword;
        private TextBox  txtPassword;
        private Label    lblRole;
        private ComboBox cmbRole;
        private Button   btnOK;
        private Button   btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components     = new System.ComponentModel.Container();
            this.pnlHeader      = new Panel();
            this.lblHeaderTitle = new Label();
            this.lblUsername    = new Label();
            this.txtUsername    = new TextBox();
            this.lblPassword    = new Label();
            this.txtPassword    = new TextBox();
            this.lblRole        = new Label();
            this.cmbRole        = new ComboBox();
            this.btnOK          = new Button();
            this.btnCancel      = new Button();

            this.SuspendLayout();

            
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 50;
            this.pnlHeader.BackColor = Color.FromArgb(34, 139, 34);

            this.lblHeaderTitle.Text      = "Add New User";
            this.lblHeaderTitle.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Dock      = DockStyle.Fill;
            this.lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            
            this.lblUsername.Text      = "Username:";
            this.lblUsername.Location  = new Point(20, 69);
            this.lblUsername.AutoSize  = true;
            this.lblUsername.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.txtUsername.Location  = new Point(150, 66);
            this.txtUsername.Width     = 195;
            this.txtUsername.Font      = new Font("Segoe UI", 10F);
            this.txtUsername.MaxLength = 30;

            
            this.lblPassword.Text      = "Password:";
            this.lblPassword.Location  = new Point(20, 113);
            this.lblPassword.AutoSize  = true;
            this.lblPassword.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(50, 80, 50);

           
            this.txtPassword.Location              = new Point(150, 110);
            this.txtPassword.Width                 = 195;
            this.txtPassword.Font                  = new Font("Segoe UI", 10F);
            this.txtPassword.UseSystemPasswordChar = true;

            
            this.lblRole.Text      = "Role:";
            this.lblRole.Location  = new Point(20, 157);
            this.lblRole.AutoSize  = true;
            this.lblRole.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblRole.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.cmbRole.Location      = new Point(150, 154);
            this.cmbRole.Width         = 195;
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbRole.Font          = new Font("Segoe UI", 10F);

            
            this.btnOK.Text                      = "Add User";
            this.btnOK.Location                  = new Point(150, 206);
            this.btnOK.Size                      = new Size(110, 38);
            this.btnOK.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnOK.ForeColor                 = Color.White;
            this.btnOK.FlatStyle                 = FlatStyle.Flat;
            this.btnOK.Font                      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnOK.Cursor                    = Cursors.Hand;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Click                    += new System.EventHandler(this.btnOK_Click);

            
            this.btnCancel.Text                      = "Cancel";
            this.btnCancel.Location                  = new Point(268, 206);
            this.btnCancel.Size                      = new Size(80, 38);
            this.btnCancel.BackColor                 = Color.FromArgb(180, 50, 50);
            this.btnCancel.ForeColor                 = Color.White;
            this.btnCancel.FlatStyle                 = FlatStyle.Flat;
            this.btnCancel.Font                      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.Cursor                    = Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Click                    += new System.EventHandler(this.btnCancel_Click);

            
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "Add New User";
            this.ClientSize          = new Size(380, 264);
            this.StartPosition       = FormStartPosition.CenterParent;
            this.FormBorderStyle     = FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.BackColor           = Color.FromArgb(245, 250, 245);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
