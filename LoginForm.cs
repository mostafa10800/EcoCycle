using System;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class LoginForm : Form
    {
        private readonly UserManager    userManager;
        private readonly RecycleManager recycleManager;

        public LoginForm()
        {
            userManager    = new UserManager();
            recycleManager = new RecycleManager();
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("Please enter both username and password.");

                User? user = userManager.Login(username, password);

                if (user == null)
                    throw new UnauthorizedAccessException("Invalid username or password.");

       
                Form dashboard = user.IsAdmin
                    ? new AdminForm(user, userManager, recycleManager)
                    : new UserForm (user, userManager, recycleManager);

                Hide();
                dashboard.FormClosed += (s, args) => Close();
                dashboard.Show();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) btnLogin_Click(sender, e);
        }

        private void llblShowPass_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            llblShowPass.Text = txtPassword.UseSystemPasswordChar ? "Show" : "Hide";
        }
    }
}
