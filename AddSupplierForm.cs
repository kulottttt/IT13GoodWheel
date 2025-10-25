using System;
using System.Drawing;
using System.Windows.Forms;

#nullable disable

namespace GoodWheel
{
    // A simple class to hold the data returned by the form
    public class SupplierData
    {
        public string Name { get; set; }
        public string ContactName { get; set; }
        public string ContactNumber { get; set; }
    }

    public partial class AddSupplierForm : Form
    {
        // Public property to get the result
        public SupplierData NewSupplier { get; private set; }

        // Controls
        private TextBox txtName;
        private TextBox txtContactName;
        private TextBox txtContactNum;
        private Button btnSave;
        private Button btnCancel;

        public AddSupplierForm()
        {
            // This line calls the hidden designer code first.
            InitializeComponent();

            // --- All setup logic is now moved here ---

            // Initialize Controls
            txtName = new TextBox { Size = new Size(220, 27) };
            txtContactName = new TextBox { Size = new Size(220, 27) };
            txtContactNum = new TextBox { Size = new Size(220, 27) };
            btnSave = new Button { Text = "Save", Size = new Size(100, 30), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCancel = new Button { Text = "Cancel", Size = new Size(100, 30), BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            Label lblName = new Label { Text = "Supplier Name:", AutoSize = true, ForeColor = Color.White };
            Label lblContactName = new Label { Text = "Contact Name:", AutoSize = true, ForeColor = Color.White };
            Label lblContactNum = new Label { Text = "Contact No.:", AutoSize = true, ForeColor = Color.White };

            // Positioning
            lblName.Location = new Point(24, 32);
            txtName.Location = new Point(130, 29);

            lblContactName.Location = new Point(24, 72);
            txtContactName.Location = new Point(130, 69);

            lblContactNum.Location = new Point(24, 112);
            txtContactNum.Location = new Point(130, 109);

            btnSave.Location = new Point(130, 155);
            btnCancel.Location = new Point(250, 155);

            // Add Event Handlers
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            // Form Properties
            this.Text = "Add New Supplier";
            this.BackColor = Color.FromArgb(45, 45, 50);
            this.ClientSize = new Size(382, 210);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Clear any designer controls and add our own
            this.Controls.Clear();
            this.Controls.AddRange(new Control[] {
                lblName, txtName,
                lblContactName, txtContactName,
                lblContactNum, txtContactNum,
                btnSave, btnCancel
            });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Supplier Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NewSupplier = new SupplierData
            {
                Name = txtName.Text,
                ContactName = txtContactName.Text,
                ContactNumber = txtContactNum.Text
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}