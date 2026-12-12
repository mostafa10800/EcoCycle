using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class AdminForm : Form
    {
        private readonly User           currentAdmin;
        private readonly UserManager    userManager;
        private readonly RecycleManager recycleManager;

        
        private readonly string autoSavePath =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EcoCycleAutoSave.eco");

        public AdminForm(User admin, UserManager um, RecycleManager rm)
        {
            currentAdmin   = admin;
            userManager    = um;
            recycleManager = rm;
            InitializeComponent();
            SetupItemGridColumns();
            SetupUserGridColumns();

            
            try
            {
                if (File.Exists(autoSavePath))
                    recycleManager.LoadFromFile(autoSavePath);
            }
            catch { }

            RefreshItemGrid();
            RefreshUserGrid();
            lblWelcome.Text = $"Welcome, {currentAdmin.Username}  |  Role: Admin";

            
            this.FormClosing += (s, e) =>
            {
                try { recycleManager.SaveToFile(autoSavePath); } catch { }
            };
        }

       
        private void SetupItemGridColumns()
        {
            dgvItems.Columns.Clear();
            AddItemCol("ID",        "ID",           28);
            AddItemCol("Name",      "Item Name",   110);
            AddItemCol("Category",  "Category",     75);
            AddItemCol("ExtraInfo", "Type/Color",   80);
            AddItemCol("Weight",    "Weight (kg)",  70);
            AddItemCol("Condition", "Condition",    70);
            AddItemCol("Points",    "Points",       60);
            AddItemCol("AddedBy",   "Added By",     70);
            AddItemCol("Date",      "Date",         80);
        }

        private void AddItemCol(string name, string header, int fw)
        {
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, FillWeight = fw,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void SetupUserGridColumns()
        {
            dgvUsers.Columns.Clear();
            AddUserCol("Username", "Username",  100);
            AddUserCol("Role",     "Role",       60);
            AddUserCol("Points",   "Points",     70);
            AddUserCol("Items",    "Items",      60);
        }

        private void AddUserCol(string name, string header, int fw)
        {
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, FillWeight = fw,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        
        private void RefreshItemGrid()
        {
            dgvItems.Rows.Clear();
            foreach (RecyclableItem item in recycleManager.GetAllItems())
            {
                int idx = dgvItems.Rows.Add(
                    item.ID, item.Name, item.Category, item.GetExtraInfo(),
                    item.Weight.ToString("F2"), item.Condition,
                    item.CalculatePoints().ToString("F0"),
                    item.AddedBy, item.DateAdded.ToString("dd/MM/yyyy"));

                dgvItems.Rows[idx].DefaultCellStyle.BackColor = item.Category switch
                {
                    RecycleCategory.Plastic    => Color.FromArgb(255, 250, 215),
                    RecycleCategory.Glass      => Color.FromArgb(215, 248, 255),
                    RecycleCategory.Metal      => Color.FromArgb(240, 240, 240),
                    RecycleCategory.Paper      => Color.FromArgb(255, 255, 215),
                    RecycleCategory.Electronic => Color.FromArgb(242, 220, 255),
                    _                          => Color.White
                };
            }
            UpdateStatusBar();
        }

        private void RefreshUserGrid()
        {
            dgvUsers.Rows.Clear();
            foreach (User u in userManager.GetAllUsers())
            {
                
                u.TotalPoints = recycleManager.GetPointsByUser(u.Username);
                u.ItemsAdded  = recycleManager.GetItemsByUser(u.Username).Length;

                int idx = dgvUsers.Rows.Add(u.Username, u.Role,
                    u.TotalPoints.ToString("F0"), u.ItemsAdded);

                dgvUsers.Rows[idx].DefaultCellStyle.BackColor =
                    u.IsAdmin ? Color.FromArgb(255, 240, 200) : Color.White;
            }
        }

        private void UpdateStatusBar()
        {
            lblStatusItems.Text  = $"Total Items: {recycleManager.Count}";
            lblStatusWeight.Text = $"Total Weight: {recycleManager.GetTotalWeight():F2} kg";
            lblStatusPoints.Text = $"Total Points: {recycleManager.GetTotalPoints():F0}";
        }

        
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                using AddItemForm frm = new AddItemForm(currentAdmin.Username);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    recycleManager.AddItem(frm.NewItem!);
                    RefreshItemGrid();
                    RefreshUserGrid();
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Capacity Reached",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvItems.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select an item first.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int    id   = Convert.ToInt32(dgvItems.SelectedRows[0].Cells["ID"].Value);
                string name = dgvItems.SelectedRows[0].Cells["Name"].Value?.ToString() ?? "?";

                if (MessageBox.Show($"Delete \"{name}\"?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    recycleManager.DeleteItem(id);
                    RefreshItemGrid();
                    RefreshUserGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (recycleManager.Count == 0)
            {
                MessageBox.Show("No items to clear.", "Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Clear ALL recycling items? Cannot be undone.", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                recycleManager.ClearAll();
                RefreshItemGrid();
                RefreshUserGrid();
            }
        }

        
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Title = "Save Data", Filter = "EcoCycle (*.eco)|*.eco",
                    FileName = "EcoCycleData", DefaultExt = "eco"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    recycleManager.SaveToFile(sfd.FileName);
                    MessageBox.Show("Data saved successfully!", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                using OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = "Load Data", Filter = "EcoCycle (*.eco)|*.eco"
                };
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    recycleManager.LoadFromFile(ofd.FileName);
                    RefreshItemGrid();
                    RefreshUserGrid();
                    MessageBox.Show($"Loaded {recycleManager.Count} items.", "Loaded",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load error:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        private void btnStats_Click(object sender, EventArgs e)
        {
            using StatsForm sf = new StatsForm(recycleManager, userManager);
            sf.ShowDialog();
        }

       
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                using AddUserForm frm = new AddUserForm();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    userManager.AddUser(frm.NewUser!);
                    userManager.PersistDefaults();
                    RefreshUserGrid();
                    MessageBox.Show($"User '{frm.NewUser!.Username}' added.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Duplicate Username",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Select a user first.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string uname = dgvUsers.SelectedRows[0].Cells["Username"].Value?.ToString() ?? "";

                if (uname == currentAdmin.Username)
                {
                    MessageBox.Show("You cannot delete your own account.", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Delete user \"{uname}\"?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    userManager.DeleteUser(uname);
                    userManager.PersistDefaults();
                    RefreshUserGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            btnLogout.Location = new Point(pnlHeader.Width - 106, 13);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Log out?", "Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                new LoginForm().Show();
                Close();
            }
        }
    }
}
