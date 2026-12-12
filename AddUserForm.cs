using System;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class AddUserForm : Form
    {
        public User? NewUser { get; private set; }

        public AddUserForm()
        {
            InitializeComponent();
            cmbRole.Items.AddRange(Enum.GetNames(typeof(UserRole)));
            cmbRole.SelectedIndex = 1; 
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                    throw new ArgumentException("Username cannot be empty.");
                if (txtUsername.Text.Contains('|'))
                    throw new ArgumentException("Username must not contain '|'.");
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                    throw new ArgumentException("Password cannot be empty.");
                if (txtPassword.Text.Length < 4)
                    throw new ArgumentException("Password must be at least 4 characters.");

                NewUser = new User(
                    txtUsername.Text.Trim(),
                    txtPassword.Text,
                    Enum.Parse<UserRole>(cmbRole.SelectedItem!.ToString()!));

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
