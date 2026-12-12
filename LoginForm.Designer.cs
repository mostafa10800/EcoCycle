using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel     pnlTop;
        private Label     lblAppName;
        private Label     lblSubtitle;
        private Panel     pnlCard;
        private Label     lblUsername;
        private TextBox   txtUsername;
        private Label     lblPassword;
        private TextBox   txtPassword;
        private LinkLabel llblShowPass;
        private Button    btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTop       = new Panel();
            this.lblAppName   = new Label();
            this.lblSubtitle  = new Label();
            this.pnlCard      = new Panel();
            this.lblUsername  = new Label();
            this.txtUsername  = new TextBox();
            this.lblPassword  = new Label();
            this.txtPassword  = new TextBox();
            this.llblShowPass = new LinkLabel();
            this.btnLogin     = new Button();

            this.SuspendLayout();

           
            this.pnlTop.Controls.Add(this.lblSubtitle);
            this.pnlTop.Controls.Add(this.lblAppName);
            this.pnlTop.Dock      = DockStyle.Top;
            this.pnlTop.Height    = 110;
            this.pnlTop.BackColor = Color.FromArgb(34, 139, 34);

            
            this.lblAppName.Text      = "EcoCycle";
            this.lblAppName.Font      = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblAppName.ForeColor = Color.White;
            this.lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            this.lblAppName.Dock      = DockStyle.Top;
            this.lblAppName.Height    = 70;

            
            this.lblSubtitle.Text      = "Recycling Management System";
            this.lblSubtitle.Font      = new Font("Segoe UI", 11F, FontStyle.Italic);
            this.lblSubtitle.ForeColor = Color.FromArgb(200, 240, 200);
            this.lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            this.lblSubtitle.Dock      = DockStyle.Fill;

            
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.llblShowPass);
            this.pnlCard.Controls.Add(this.btnLogin);
            this.pnlCard.Location  = new Point(50, 130);
            this.pnlCard.Size      = new Size(340, 240);
            this.pnlCard.BackColor = Color.White;

            
            this.lblUsername.Text      = "Username";
            this.lblUsername.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblUsername.ForeColor = Color.FromArgb(50, 90, 50);
            this.lblUsername.Location  = new Point(30, 22);
            this.lblUsername.AutoSize  = true;

            
            this.txtUsername.Location    = new Point(30, 46);
            this.txtUsername.Width       = 280;
            this.txtUsername.Font        = new Font("Segoe UI", 11F);
            this.txtUsername.BorderStyle = BorderStyle.FixedSingle;

            
            this.lblPassword.Text      = "Password";
            this.lblPassword.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPassword.ForeColor = Color.FromArgb(50, 90, 50);
            this.lblPassword.Location  = new Point(30, 90);
            this.lblPassword.AutoSize  = true;

            
            this.txtPassword.Location              = new Point(30, 114);
            this.txtPassword.Width                 = 245;
            this.txtPassword.Font                  = new Font("Segoe UI", 11F);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.BorderStyle           = BorderStyle.FixedSingle;
            this.txtPassword.KeyDown              += new KeyEventHandler(this.txtPassword_KeyDown);

            
            this.llblShowPass.Text      = "Show";
            this.llblShowPass.Location  = new Point(283, 118);
            this.llblShowPass.AutoSize  = true;
            this.llblShowPass.Font      = new Font("Segoe UI", 9F);
            this.llblShowPass.LinkColor = Color.FromArgb(34, 139, 34);
            this.llblShowPass.LinkClicked += new LinkLabelLinkClickedEventHandler(this.llblShowPass_LinkClicked);

            
            this.btnLogin.Text                        = "Login";
            this.btnLogin.Location                    = new Point(30, 170);
            this.btnLogin.Size                        = new Size(280, 46);
            this.btnLogin.BackColor                   = Color.FromArgb(34, 139, 34);
            this.btnLogin.ForeColor                   = Color.White;
            this.btnLogin.FlatStyle                   = FlatStyle.Flat;
            this.btnLogin.Font                        = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.btnLogin.Cursor                      = Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize   = 0;
            this.btnLogin.Click                      += new System.EventHandler(this.btnLogin_Click);

            
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "EcoCycle — Login";
            this.Size                = new Size(440, 420);
            this.MinimumSize         = new Size(440, 420);
            this.MaximumSize         = new Size(440, 420);
            this.StartPosition       = FormStartPosition.CenterScreen;
            this.FormBorderStyle     = FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.BackColor           = Color.FromArgb(230, 245, 230);

            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlCard);

            this.ResumeLayout(false);
        }
    }
}
