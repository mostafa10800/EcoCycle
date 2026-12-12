using System.Drawing;
using System.Windows.Forms;

namespace EcoCycle
{
    partial class AddItemForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel         pnlHeader;
        private Label         lblHeaderTitle;
        private Label         lblCat;
        private ComboBox      cmbCategory;
        private Label         lblName;
        private TextBox       txtName;
        private Label         lblWt;
        private NumericUpDown nudWeight;
        private Label         lblCond;
        private ComboBox      cmbCondition;
        internal Label        lblExtra;
        private TextBox       txtExtra;
        internal Label        lblPoints;
        private Button        btnOK;
        private Button        btnCancel;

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
            this.lblCat         = new Label();
            this.cmbCategory    = new ComboBox();
            this.lblName        = new Label();
            this.txtName        = new TextBox();
            this.lblWt          = new Label();
            this.nudWeight      = new NumericUpDown();
            this.lblCond        = new Label();
            this.cmbCondition   = new ComboBox();
            this.lblExtra       = new Label();
            this.txtExtra       = new TextBox();
            this.lblPoints      = new Label();
            this.btnOK          = new Button();
            this.btnCancel      = new Button();

            this.SuspendLayout();

            
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock      = DockStyle.Top;
            this.pnlHeader.Height    = 52;
            this.pnlHeader.BackColor = Color.FromArgb(34, 139, 34);

            this.lblHeaderTitle.Text      = "Submit Recyclable Item";
            this.lblHeaderTitle.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = Color.White;
            this.lblHeaderTitle.Dock      = DockStyle.Fill;
            this.lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;

            
            this.lblCat.Text      = "Category:";
            this.lblCat.Location  = new Point(22, 71);
            this.lblCat.AutoSize  = true;
            this.lblCat.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCat.ForeColor = Color.FromArgb(50, 80, 50);

           
            this.cmbCategory.Location      = new Point(175, 68);
            this.cmbCategory.Width         = 215;
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Font          = new Font("Segoe UI", 10F);
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);

          
            this.lblName.Text      = "Item Name:";
            this.lblName.Location  = new Point(22, 113);
            this.lblName.AutoSize  = true;
            this.lblName.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblName.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.txtName.Location  = new Point(175, 110);
            this.txtName.Width     = 215;
            this.txtName.Font      = new Font("Segoe UI", 10F);
            this.txtName.MaxLength = 60;

           
            this.lblWt.Text      = "Weight (kg):";
            this.lblWt.Location  = new Point(22, 155);
            this.lblWt.AutoSize  = true;
            this.lblWt.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblWt.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.nudWeight.Location      = new Point(175, 152);
            this.nudWeight.Width         = 115;
            this.nudWeight.Font          = new Font("Segoe UI", 10F);
            this.nudWeight.DecimalPlaces = 2;
            this.nudWeight.Minimum       = new decimal(new int[] { 1, 0, 0, 131072 });
            this.nudWeight.Maximum       = new decimal(new int[] { 999999, 0, 0, 131072 });
            this.nudWeight.Increment     = new decimal(new int[] { 1, 0, 0, 65536 });
            this.nudWeight.Value         = new decimal(new int[] { 100, 0, 0, 131072 });
            this.nudWeight.ValueChanged += new System.EventHandler(this.nudWeight_ValueChanged);

            
            this.lblCond.Text      = "Condition:";
            this.lblCond.Location  = new Point(22, 197);
            this.lblCond.AutoSize  = true;
            this.lblCond.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblCond.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.cmbCondition.Location      = new Point(175, 194);
            this.cmbCondition.Width         = 215;
            this.cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCondition.Font          = new Font("Segoe UI", 10F);
            this.cmbCondition.SelectedIndexChanged += new System.EventHandler(this.cmbCondition_SelectedIndexChanged);

            
            this.lblExtra.Text      = "Plastic Type:";
            this.lblExtra.Location  = new Point(22, 239);
            this.lblExtra.AutoSize  = true;
            this.lblExtra.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblExtra.ForeColor = Color.FromArgb(50, 80, 50);

            
            this.txtExtra.Location = new Point(175, 236);
            this.txtExtra.Width    = 215;
            this.txtExtra.Font     = new Font("Segoe UI", 10F);

           
            this.lblPoints.Text      = "Estimated Points:  --";
            this.lblPoints.Location  = new Point(22, 284);
            this.lblPoints.AutoSize  = true;
            this.lblPoints.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblPoints.ForeColor = Color.FromArgb(34, 100, 34);

            
            this.btnOK.Text                      = "Submit";
            this.btnOK.Location                  = new Point(130, 322);
            this.btnOK.Size                      = new Size(120, 40);
            this.btnOK.BackColor                 = Color.FromArgb(34, 139, 34);
            this.btnOK.ForeColor                 = Color.White;
            this.btnOK.FlatStyle                 = FlatStyle.Flat;
            this.btnOK.Font                      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnOK.Cursor                    = Cursors.Hand;
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.Click                    += new System.EventHandler(this.btnOK_Click);

            this.btnCancel.Text                      = "Cancel";
            this.btnCancel.Location                  = new Point(260, 322);
            this.btnCancel.Size                      = new Size(100, 40);
            this.btnCancel.BackColor                 = Color.FromArgb(180, 50, 50);
            this.btnCancel.ForeColor                 = Color.White;
            this.btnCancel.FlatStyle                 = FlatStyle.Flat;
            this.btnCancel.Font                      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnCancel.Cursor                    = Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Click                    += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode       = AutoScaleMode.Font;
            this.Text                = "Submit Recyclable Item";
            this.ClientSize          = new Size(430, 380);
            this.StartPosition       = FormStartPosition.CenterParent;
            this.FormBorderStyle     = FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.BackColor           = Color.FromArgb(245, 250, 245);

            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.lblCat);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblWt);
            this.Controls.Add(this.nudWeight);
            this.Controls.Add(this.lblCond);
            this.Controls.Add(this.cmbCondition);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.lblPoints);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
