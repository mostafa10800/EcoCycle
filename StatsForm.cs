using System;
using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class StatsForm : Form
    {
        private readonly RecycleManager recycleManager;
        private readonly UserManager    userManager;

        public StatsForm(RecycleManager rm, UserManager um)
        {
            recycleManager = rm;
            userManager    = um;
            InitializeComponent();
            BuildReport();
        }

        private void BuildReport()
        {
            rtbStats.Clear();
            string bar = new string('=', 50);
            string div = new string('-', 50);

            Bold(Color.FromArgb(34, 100, 34), $"{bar}\n  ECOCYCLE — FULL STATISTICS REPORT\n{bar}\n");
            Normal(Color.DarkSlateGray, $" Generated: {DateTime.Now:dd/MM/yyyy  HH:mm:ss}\n\n");

            
            Bold(Color.FromArgb(20, 90, 20), $" OVERVIEW\n{div}\n");
            Normal(Color.Black,               $"  Total Items   : {recycleManager.Count}\n");
            Normal(Color.Black,               $"  Total Weight  : {recycleManager.GetTotalWeight():F2} kg\n");
            Normal(Color.FromArgb(34,120,34), $"  Total Points  : {recycleManager.GetTotalPoints():F0}\n\n");

            
            Bold(Color.FromArgb(20, 90, 20), $" BY CATEGORY\n{div}\n");
            foreach (RecycleCategory cat in Enum.GetValues(typeof(RecycleCategory)))
            {
                Normal(Color.Black,
                    $"  {cat,-12}  Count:{recycleManager.GetCountByCategory(cat),3}" +
                    $"  Weight:{recycleManager.GetWeightByCategory(cat),7:F2} kg" +
                    $"  Pts:{recycleManager.GetPointsByCategory(cat),7:F0}\n");
            }

            
            Bold(Color.FromArgb(20, 90, 20), $"\n BY USER\n{div}\n");
            foreach (User u in userManager.GetAllUsers())
            {
                double pts = recycleManager.GetPointsByUser(u.Username);
                int    cnt = recycleManager.GetItemsByUser(u.Username).Length;
                string role = u.IsAdmin ? "[Admin]" : "[User] ";
                Normal(Color.Black,
                    $"  {u.Username,-14} {role}  Items:{cnt,3}  Pts:{pts,7:F0}\n");
            }

           
            if (recycleManager.Count > 0)
            {
                Bold(Color.FromArgb(20, 90, 20), $"\n AVERAGES\n{div}\n");
                Normal(Color.Black, $"  Avg Weight / Item : {recycleManager.GetTotalWeight() / recycleManager.Count:F2} kg\n");
                Normal(Color.Black, $"  Avg Points / Item : {recycleManager.GetTotalPoints() / recycleManager.Count:F1}\n");
            }

            Bold(Color.FromArgb(34, 100, 34), $"\n{bar}\n  Thank you for recycling! 🌍\n{bar}\n");
            rtbStats.SelectionStart = 0;
        }

        private void Bold  (Color c, string t) { rtbStats.SelectionFont = new Font("Consolas",10,FontStyle.Bold); rtbStats.SelectionColor=c; rtbStats.AppendText(t); }
        private void Normal(Color c, string t) { rtbStats.SelectionFont = new Font("Consolas",10);               rtbStats.SelectionColor=c; rtbStats.AppendText(t); }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
