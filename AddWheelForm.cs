using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; // ADDED: For database access
using System.Collections.Generic; // ADDED: For lists

#nullable disable

namespace GoodWheel
{
    public partial class AddWheelForm : Form
    {
        #region Properties and Fields

        // ADDED: Database connection string
        private static string connectionString = "data source=LAPTOP-ID35CV4O\\SQLEXPRESS01; database=GoodwheelDB; integrated security=True;TrustServerCertificate=True";

        public WheelItem NewWheel { get; private set; }

        private TextBox txtWheelID;
        private TextBox txtBrand;
        private TextBox txtModel;
        private NumericUpDown numStock;
        private NumericUpDown numPrice;
        private Button btnSave;
        private Button btnCancel;
        private Label lblWheelID;
        private Label lblBrand;
        private Label lblModel;
        private Label lblStock;
        private Label lblPrice;
        private Label label1; // Supplier Label

        // MODIFIED: Replaced TextBox with ComboBox and an Add button
        private ComboBox cmbSupplier;
        private Button btnAddSupplier;

        #endregion

        #region Constructors

        public AddWheelForm()
        {
            InitializeComponent();
            LoadSuppliers(); // ADDED: Load suppliers on form creation
            this.Text = "Add New Wheel";
        }

        public AddWheelForm(WheelItem wheelToEdit)
        {
            InitializeComponent();
            LoadSuppliers(); // ADDED: Load suppliers on form creation
            this.Text = "Edit Wheel";

            txtWheelID.Text = wheelToEdit.WheelID;
            cmbSupplier.Text = wheelToEdit.Supplier; // MODIFIED: Set supplier dropdown
            txtBrand.Text = wheelToEdit.Brand;
            txtModel.Text = wheelToEdit.Model;
            numStock.Value = wheelToEdit.Stock;
            numPrice.Value = wheelToEdit.Price;

            txtWheelID.ReadOnly = true;
        }

        #endregion

        #region Public Methods

        public void SetNextWheelId(string id)
        {
            txtWheelID.Text = id;
            txtWheelID.ReadOnly = true;
        }

        #endregion

        #region UI Initialization

        private void InitializeComponent()
        {
            txtWheelID = new TextBox();
            txtBrand = new TextBox();
            txtModel = new TextBox();
            numStock = new NumericUpDown();
            numPrice = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            lblWheelID = new Label();
            lblBrand = new Label();
            lblModel = new Label();
            lblStock = new Label();
            lblPrice = new Label();
            label1 = new Label();
            cmbSupplier = new ComboBox();
            btnAddSupplier = new Button();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
            SuspendLayout();
            // 
            // txtWheelID
            // 
            txtWheelID.Location = new Point(114, 29);
            txtWheelID.Name = "txtWheelID";
            txtWheelID.Size = new Size(220, 27);
            txtWheelID.TabIndex = 1;
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(114, 115);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(220, 27);
            txtBrand.TabIndex = 4;
            // 
            // txtModel
            // 
            txtModel.Location = new Point(114, 155);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(220, 27);
            txtModel.TabIndex = 5;
            // 
            // numStock
            // 
            numStock.Location = new Point(114, 195);
            numStock.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new Size(220, 27);
            numStock.TabIndex = 6;
            // 
            // numPrice
            // 
            numPrice.DecimalPlaces = 2;
            numPrice.Location = new Point(114, 235);
            numPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numPrice.Name = "numPrice";
            numPrice.Size = new Size(220, 27);
            numPrice.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(114, 285);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(234, 285);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblWheelID
            // 
            lblWheelID.AutoSize = true;
            lblWheelID.ForeColor = Color.White;
            lblWheelID.Location = new Point(24, 32);
            lblWheelID.Name = "lblWheelID";
            lblWheelID.Size = new Size(73, 20);
            lblWheelID.TabIndex = 0;
            lblWheelID.Text = "Wheel ID:";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.ForeColor = Color.White;
            lblBrand.Location = new Point(24, 118);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(51, 20);
            lblBrand.TabIndex = 2;
            lblBrand.Text = "Brand:";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.ForeColor = Color.White;
            lblModel.Location = new Point(24, 158);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(55, 20);
            lblModel.TabIndex = 4;
            lblModel.Text = "Model:";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.ForeColor = Color.White;
            lblStock.Location = new Point(24, 198);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(48, 20);
            lblStock.TabIndex = 6;
            lblStock.Text = "Stock:";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.ForeColor = Color.White;
            lblPrice.Location = new Point(24, 238);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(67, 20);
            lblPrice.TabIndex = 8;
            lblPrice.Text = "Price (₱):";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(24, 74);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 13;
            label1.Text = "Supplier:";
            // 
            // cmbSupplier
            // 
            cmbSupplier.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSupplier.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(114, 71);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(180, 28);
            cmbSupplier.TabIndex = 2;
            // 
            // btnAddSupplier
            // 
            btnAddSupplier.BackColor = Color.FromArgb(0, 122, 204);
            btnAddSupplier.FlatStyle = FlatStyle.Flat;
            btnAddSupplier.ForeColor = Color.White;
            btnAddSupplier.Location = new Point(300, 71);
            btnAddSupplier.Name = "btnAddSupplier";
            btnAddSupplier.Size = new Size(34, 28);
            btnAddSupplier.TabIndex = 3;
            btnAddSupplier.Text = "+";
            btnAddSupplier.UseVisualStyleBackColor = false;
            btnAddSupplier.Click += btnAddSupplier_Click;
            // 
            // AddWheelForm
            // 
            BackColor = Color.FromArgb(128, 64, 64);
            ClientSize = new Size(382, 352);
            Controls.Add(label1);
            Controls.Add(cmbSupplier);
            Controls.Add(btnAddSupplier);
            Controls.Add(lblWheelID);
            Controls.Add(txtWheelID);
            Controls.Add(lblBrand);
            Controls.Add(txtBrand);
            Controls.Add(lblModel);
            Controls.Add(txtModel);
            Controls.Add(lblStock);
            Controls.Add(numStock);
            Controls.Add(lblPrice);
            Controls.Add(numPrice);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddWheelForm";
            StartPosition = FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        #region Event Handlers

        private void btnSave_Click(object sender, EventArgs e)
        {
            // MODIFIED: Added validation for supplier
            if (string.IsNullOrWhiteSpace(cmbSupplier.Text) || string.IsNullOrWhiteSpace(txtBrand.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Supplier, Brand, and Model cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // MODIFIED: Create the new WheelItem with supplier
            NewWheel = new WheelItem(
                txtWheelID.Text,
                cmbSupplier.Text, // Pass the supplier name
                txtBrand.Text,
                txtModel.Text,
                (int)numStock.Value,
                numPrice.Value
            );

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        // In AddWheelForm.cs
        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            // This now calls our new, detailed form
            using (var supplierForm = new AddSupplierForm())
            {
                if (supplierForm.ShowDialog() == DialogResult.OK)
                {
                    SupplierData newSupplier = supplierForm.NewSupplier;
                    try
                    {
                        using (var connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            string query = "INSERT INTO Supplier (Sname, Scontact_name, Scontact_num) VALUES (@Sname, @ContactName, @ContactNum)";
                            using (var cmd = new SqlCommand(query, connection))
                            {
                                cmd.Parameters.AddWithValue("@Sname", newSupplier.Name);
                                cmd.Parameters.AddWithValue("@ContactName", newSupplier.ContactName);
                                cmd.Parameters.AddWithValue("@ContactNum", newSupplier.ContactNumber);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                        cmbSupplier.Text = newSupplier.Name;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed to add supplier: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        #endregion

        #region Data Loading and Helpers (ALL ADDED)

        private void LoadSuppliers()
        {
            var suppliers = new List<string>();
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Sname FROM Supplier ORDER BY Sname";
                    using (var cmd = new SqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(reader["Sname"].ToString());
                        }
                    }
                }
                cmbSupplier.DataSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load suppliers: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       

        #endregion
    }
}