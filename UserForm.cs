using System;
using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class UserForm : Form
    {
        private readonly User           currentUser;
        private readonly UserManager    userManager;
        private readonly RecycleManager recycleManager;

        
        private readonly string autoSavePath =
            System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EcoCycleAutoSave.eco");

        public UserForm(User user, UserManager um, RecycleManager rm)
        {
            currentUser    = user;
            userManager    = um;
            recycleManager = rm;
            InitializeComponent();
            SetupGridColumns();

           
            try
            {
                if (System.IO.File.Exists(autoSavePath))
                    recycleManager.LoadFromFile(autoSavePath);
            }
            catch { }

            RefreshAll();

            
            this.FormClosing += (s, e) =>
            {
                try { recycleManager.SaveToFile(autoSavePath); } catch { }
            };
        }

        private void SetupGridColumns()
        {
            dgvMyItems.Columns.Clear();
            AddCol("ID",        "ID",           28);
            AddCol("Name",      "Item Name",   110);
            AddCol("Category",  "Category",     75);
            AddCol("ExtraInfo", "Type/Color",   80);
            AddCol("Weight",    "Weight (kg)",  70);
            AddCol("Condition", "Condition",    70);
            AddCol("Points",    "Points",       60);
            AddCol("Date",      "Date",         80);
        }

        private void AddCol(string name, string header, int fw)
        {
            dgvMyItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = name, HeaderText = header, FillWeight = fw,
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void RefreshAll()
        {
            
            dgvMyItems.Rows.Clear();
            foreach (RecyclableItem item in recycleManager.GetItemsByUser(currentUser.Username))
            {
                int idx = dgvMyItems.Rows.Add(
                    item.ID, item.Name, item.Category, item.GetExtraInfo(),
                    item.Weight.ToString("F2"), item.Condition,
                    item.CalculatePoints().ToString("F0"),
                    item.DateAdded.ToString("dd/MM/yyyy"));

                dgvMyItems.Rows[idx].DefaultCellStyle.BackColor = item.Category switch
                {
                    RecycleCategory.Plastic    => Color.FromArgb(255, 250, 215),
                    RecycleCategory.Glass      => Color.FromArgb(215, 248, 255),
                    RecycleCategory.Metal      => Color.FromArgb(240, 240, 240),
                    RecycleCategory.Paper      => Color.FromArgb(255, 255, 215),
                    RecycleCategory.Electronic => Color.FromArgb(242, 220, 255),
                    _                          => Color.White
                };
            }

           
            double myPoints = recycleManager.GetPointsByUser(currentUser.Username);
            int    myItems  = recycleManager.GetItemsByUser(currentUser.Username).Length;
            double myWeight = 0;
            foreach (var i in recycleManager.GetItemsByUser(currentUser.Username))
                myWeight += i.Weight;

            lblMyPoints.Text  = $"{myPoints:F0}";
            lblMyItems.Text   = $"{myItems}";
            lblMyWeight.Text  = $"{myWeight:F2} kg";

           
            int rank = 1;
            double pts = recycleManager.GetPointsByUser(currentUser.Username);
            foreach (User u in userManager.GetAllUsers())
            {
                if (!u.IsAdmin && recycleManager.GetPointsByUser(u.Username) > pts)
                    rank++;
            }
            lblMyRank.Text = $"#{rank}";
        }

        
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                using AddItemForm frm = new AddItemForm(currentUser.Username);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    recycleManager.AddItem(frm.NewItem!);
                    RefreshAll();
                    MessageBox.Show(
                        $"Item submitted! You earned {frm.NewItem!.CalculatePoints():F0} points.",
                        "Great job!", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Save error:\n" + ex.Message, "Error",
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
                    RefreshAll();
                    MessageBox.Show("Loaded " + recycleManager.Count + " items.", "Loaded",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}