namespace GoodWheel
{
    partial class Cashier
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblWelcome;
        private Button btnLogout;
        private Panel headerPanel;
        private DataGridView dgvSales;
        private Button btnAddSale;
        private Button btnRemoveSale;
        private Label lblTotal;
        private TextBox txtTotal;
        private ComboBox cboProducts;
        private NumericUpDown numQuantity;
        private Label lblQuantity;
        private Button btnCheckout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            lblWelcome = new Label();
            btnLogout = new Button();
            headerPanel = new Panel();
            dgvSales = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            btnAddSale = new Button();
            btnRemoveSale = new Button();
            lblTotal = new Label();
            txtTotal = new TextBox();
            cboProducts = new ComboBox();
            numQuantity = new NumericUpDown();
            lblQuantity = new Label();
            btnCheckout = new Button();
            button1 = new Button();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(20, 15);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(244, 37);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome, Cashier";
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Firebrick;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(1292, 15);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 30);
            btnLogout.TabIndex = 1;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.FromArgb(128, 64, 64);
            headerPanel.Controls.Add(lblWelcome);
            headerPanel.Controls.Add(btnLogout);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1404, 60);
            headerPanel.TabIndex = 0;
            // 
            // dgvSales
            // 
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSales.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvSales.Location = new Point(20, 120);
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.RowHeadersVisible = false;
            dgvSales.RowHeadersWidth = 51;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(1372, 366);
            dgvSales.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Wheel ID";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Wheel Name";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Quantity";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Price";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Total";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // btnAddSale
            // 
            btnAddSale.BackColor = Color.SeaGreen;
            btnAddSale.FlatStyle = FlatStyle.Flat;
            btnAddSale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddSale.ForeColor = Color.White;
            btnAddSale.Location = new Point(598, 66);
            btnAddSale.Name = "btnAddSale";
            btnAddSale.Size = new Size(124, 40);
            btnAddSale.TabIndex = 3;
            btnAddSale.Text = "Add to Cart";
            btnAddSale.UseVisualStyleBackColor = false;
            btnAddSale.Click += btnAddSale_Click;
            // 
            // btnRemoveSale
            // 
            btnRemoveSale.BackColor = Color.OrangeRed;
            btnRemoveSale.FlatStyle = FlatStyle.Flat;
            btnRemoveSale.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemoveSale.ForeColor = Color.White;
            btnRemoveSale.Location = new Point(728, 66);
            btnRemoveSale.Name = "btnRemoveSale";
            btnRemoveSale.Size = new Size(130, 41);
            btnRemoveSale.TabIndex = 4;
            btnRemoveSale.Text = "Remove Sale";
            btnRemoveSale.UseVisualStyleBackColor = false;
            btnRemoveSale.Click += btnRemoveSale_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(907, 410);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 28);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total:";
            // 
            // txtTotal
            // 
            txtTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtTotal.Location = new Point(1242, 492);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(150, 34);
            txtTotal.TabIndex = 8;
            txtTotal.Text = "0.00";
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // cboProducts
            // 
            cboProducts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProducts.Location = new Point(27, 75);
            cboProducts.Name = "cboProducts";
            cboProducts.Size = new Size(350, 28);
            cboProducts.TabIndex = 5;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(424, 75);
            numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(70, 27);
            numQuantity.TabIndex = 6;
            numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.BackColor = Color.Transparent;
            lblQuantity.Font = new Font("Segoe UI", 10F);
            lblQuantity.ForeColor = Color.Black;
            lblQuantity.Location = new Point(500, 80);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 23);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Quantity:";
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = Color.RoyalBlue;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Location = new Point(1252, 532);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(140, 40);
            btnCheckout.TabIndex = 5;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 64);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(20, 532);
            button1.Name = "button1";
            button1.Size = new Size(124, 40);
            button1.TabIndex = 9;
            button1.Text = "Services";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnServices_Click;
            // 
            // Cashier
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1404, 604);
            Controls.Add(button1);
            Controls.Add(cboProducts);
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);
            Controls.Add(btnCheckout);
            Controls.Add(dgvSales);
            Controls.Add(btnAddSale);
            Controls.Add(btnRemoveSale);
            Controls.Add(lblTotal);
            Controls.Add(txtTotal);
            Controls.Add(headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Cashier";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cashier Dashboard";
            Load += Cashier_Load;
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private Button button1;
    }
}