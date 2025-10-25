using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoodWheel
{
    partial class InventoryUser
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Button btnLogout;
        private Panel headerPanel;
        private DataGridView dgvInventory;
        private TextBox txtSearch;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnRefresh;
        private Label lblSearch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblWelcome = new Label();
            btnLogout = new Button();
            headerPanel = new Panel();
            dgvInventory = new DataGridView();
            txtSearch = new TextBox();
            lblSearch = new Label();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            SuspendLayout();

           
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = Color.FromArgb(128, 64, 64);
            headerPanel.Controls.Add(lblWelcome);

          
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(20, 15);
            lblWelcome.Text = "Wheel Inventory Dashboard";

         
            btnLogout.BackColor = Color.Firebrick;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogout.Location = new Point(680, 15);
            btnLogout.Size = new Size(100, 30);
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            headerPanel.Controls.Add(btnLogout);

            // Search label
            lblSearch.AutoSize = true;
            lblSearch.ForeColor = Color.White;
            lblSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblSearch.Location = new Point(20, 80);
            lblSearch.Text = "Search:";

            // Search textbox
            txtSearch.Location = new Point(90, 78);
            txtSearch.Width = 200;
            txtSearch.PlaceholderText = "Search wheels...";

            // DataGridView setup
            dgvInventory.Location = new Point(20, 120);
            dgvInventory.Size = new Size(760, 350);
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.ReadOnly = true;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInventory.RowHeadersVisible = false;

            // Columns
            dgvInventory.Columns.Clear();

            // WheelID Column
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "WheelID",
                HeaderText = "Wheel ID",
                FillWeight = 15,
                ValueType = typeof(string)
            });

            // Brand Column
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Brand",
                HeaderText = "Brand",
                FillWeight = 25,
                ValueType = typeof(string)
            });

          
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Model",
                HeaderText = "Model",
                FillWeight = 25,
                ValueType = typeof(string)
            });

            
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Stock",
                HeaderText = "Stock",
                FillWeight = 15,
                ValueType = typeof(int),
                DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Price",
                HeaderText = "Price",
                FillWeight = 20,
                ValueType = typeof(decimal),
                DefaultCellStyle =
        {
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Format = "₱#,##0.00"
        }
            });

           
            btnAdd.Text = "Add";
            btnAdd.BackColor = Color.ForestGreen;
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(20, 490);
            btnAdd.Size = new Size(90, 35);

            btnUpdate.Text = "Update";
            btnUpdate.BackColor = Color.DodgerBlue;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(120, 490);
            btnUpdate.Size = new Size(90, 35);

            btnDelete.Text = "Delete";
            btnDelete.BackColor = Color.Firebrick;
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(220, 490);
            btnDelete.Size = new Size(90, 35);

            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = Color.Gray;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(320, 490);
            btnRefresh.Size = new Size(90, 35);

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 64, 64);
            ClientSize = new Size(800, 550);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dgvInventory);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(headerPanel);
            Text = "Inventory Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Load += InventoryUser_Load;

            ResumeLayout(false);
            PerformLayout();
        }

    }
}
