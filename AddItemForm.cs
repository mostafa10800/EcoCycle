using System;
using System.Windows.Forms;

namespace EcoCycle
{
    public partial class AddItemForm : Form
    {
        public RecyclableItem? NewItem { get; private set; }
        private readonly string submittedBy;

        public AddItemForm(string username = "unknown")
        {
            submittedBy = username;
            InitializeComponent();
            cmbCategory.Items.AddRange(Enum.GetNames(typeof(RecycleCategory)));
            cmbCondition.Items.AddRange(Enum.GetNames(typeof(ItemCondition)));
            cmbCategory.SelectedIndex  = 0;
            cmbCondition.SelectedIndex = 0;
            UpdateExtraLabel();
            UpdatePoints();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateExtraLabel();
            UpdatePoints();
        }

        private void nudWeight_ValueChanged(object sender, EventArgs e)         => UpdatePoints();
        private void cmbCondition_SelectedIndexChanged(object sender, EventArgs e) => UpdatePoints();

        private void UpdateExtraLabel()
        {
            string cat = cmbCategory.SelectedItem?.ToString() ?? "";
            lblExtra.Text = cat switch
            {
                "Plastic"    => "Plastic Type:",
                "Glass"      => "Glass Color:",
                "Metal"      => "Metal Type:",
                "Paper"      => "Paper Type:",
                "Electronic" => "Device Type:",
                _            => "Extra Info:"
            };
            txtExtra.Text = cat switch
            {
                "Plastic"    => "PET",
                "Glass"      => "Clear",
                "Metal"      => "Aluminum",
                "Paper"      => "Cardboard",
                "Electronic" => "Phone",
                _            => ""
            };
        }

        private void UpdatePoints()
        {
            try
            {
                double w    = (double)nudWeight.Value;
                string cat  = cmbCategory.SelectedItem?.ToString()  ?? "Plastic";
                string cond = cmbCondition.SelectedItem?.ToString() ?? "Good";
                ItemCondition condition = Enum.Parse<ItemCondition>(cond);

                double rate = cat switch
                {
                    "Plastic"    => 10, "Glass" => 8, "Metal" => 15,
                    "Paper"      => 5,  "Electronic" => 20, _ => 10
                };
                double mult = condition switch
                {
                    ItemCondition.Good => 1.5, ItemCondition.Poor => 0.5, _ => 1.0
                };
                lblPoints.Text = $"Estimated Points:  {w * rate * mult:F0}  ⭐";
            }
            catch { }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new ArgumentException("Item name cannot be empty.");
                if (txtName.Text.Contains('|'))
                    throw new ArgumentException("Name must not contain '|'.");
                if (string.IsNullOrWhiteSpace(txtExtra.Text))
                    throw new ArgumentException("Please fill in the type/color field.");

                string        name = txtName.Text.Trim();
                double        wt   = (double)nudWeight.Value;
                ItemCondition cond = Enum.Parse<ItemCondition>(cmbCondition.SelectedItem!.ToString()!);
                string        ext  = txtExtra.Text.Trim();

                NewItem = cmbCategory.SelectedItem!.ToString() switch
                {
                    "Plastic"    => new PlasticItem   (0, name, wt, cond, ext, submittedBy),
                    "Glass"      => new GlassItem     (0, name, wt, cond, ext, submittedBy),
                    "Metal"      => new MetalItem     (0, name, wt, cond, ext, submittedBy),
                    "Paper"      => new PaperItem     (0, name, wt, cond, ext, submittedBy),
                    "Electronic" => new ElectronicItem(0, name, wt, cond, ext, submittedBy),
                    _            => throw new InvalidOperationException("Unknown category.")
                };

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
