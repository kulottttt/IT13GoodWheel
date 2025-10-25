namespace GoodWheel
{
    partial class DashboardView
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlStock = new Panel();
            lblLowStockValue = new Label();
            lblLowStockTitle = new Label();
            pnlCustomers = new Panel();
            lblNewCustomersValue = new Label();
            lblNewCustomersTitle = new Label();
            pnlSales = new Panel();
            lblTodaysSalesValue = new Label();
            lblTodaysSalesTitle = new Label();
            pnlOrders = new Panel();
            lblOpenOrdersValue = new Label();
            lblOpenOrdersTitle = new Label();
            panel3 = new Panel();
            label2 = new Label();
            label1 = new Label();
            pnlChartContainer = new Panel();
            listViewTodaysSales = new ListView();
            label3 = new Label();
            pnlStock.SuspendLayout();
            pnlCustomers.SuspendLayout();
            pnlSales.SuspendLayout();
            pnlOrders.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // pnlStock
            // 
            pnlStock.BackColor = Color.FromArgb(128, 64, 64);
            pnlStock.Controls.Add(lblLowStockValue);
            pnlStock.Controls.Add(lblLowStockTitle);
            pnlStock.Location = new Point(1140, 64);
            pnlStock.Name = "pnlStock";
            pnlStock.Size = new Size(250, 151);
            pnlStock.TabIndex = 12;
            // 
            // lblLowStockValue
            // 
            lblLowStockValue.AutoSize = true;
            lblLowStockValue.ForeColor = Color.White;
            lblLowStockValue.Location = new Point(14, 55);
            lblLowStockValue.Name = "lblLowStockValue";
            lblLowStockValue.Size = new Size(58, 20);
            lblLowStockValue.TabIndex = 4;
            lblLowStockValue.Text = "label10";
            // 
            // lblLowStockTitle
            // 
            lblLowStockTitle.AutoSize = true;
            lblLowStockTitle.ForeColor = Color.White;
            lblLowStockTitle.Location = new Point(14, 10);
            lblLowStockTitle.Name = "lblLowStockTitle";
            lblLowStockTitle.Size = new Size(53, 20);
            lblLowStockTitle.TabIndex = 0;
            lblLowStockTitle.Text = "STOCK";
            // 
            // pnlCustomers
            // 
            pnlCustomers.BackColor = Color.FromArgb(128, 64, 64);
            pnlCustomers.Controls.Add(lblNewCustomersValue);
            pnlCustomers.Controls.Add(lblNewCustomersTitle);
            pnlCustomers.Location = new Point(756, 64);
            pnlCustomers.Name = "pnlCustomers";
            pnlCustomers.Size = new Size(250, 151);
            pnlCustomers.TabIndex = 11;
            // 
            // lblNewCustomersValue
            // 
            lblNewCustomersValue.AutoSize = true;
            lblNewCustomersValue.ForeColor = Color.White;
            lblNewCustomersValue.Location = new Point(14, 55);
            lblNewCustomersValue.Name = "lblNewCustomersValue";
            lblNewCustomersValue.Size = new Size(50, 20);
            lblNewCustomersValue.TabIndex = 3;
            lblNewCustomersValue.Text = "label9";
            // 
            // lblNewCustomersTitle
            // 
            lblNewCustomersTitle.AutoSize = true;
            lblNewCustomersTitle.ForeColor = Color.White;
            lblNewCustomersTitle.Location = new Point(14, 10);
            lblNewCustomersTitle.Name = "lblNewCustomersTitle";
            lblNewCustomersTitle.Size = new Size(121, 20);
            lblNewCustomersTitle.TabIndex = 0;
            lblNewCustomersTitle.Text = "NEW CUSTOMER";
            // 
            // pnlSales
            // 
            pnlSales.BackColor = Color.FromArgb(128, 64, 64);
            pnlSales.Controls.Add(lblTodaysSalesValue);
            pnlSales.Controls.Add(lblTodaysSalesTitle);
            pnlSales.Location = new Point(375, 64);
            pnlSales.Name = "pnlSales";
            pnlSales.Size = new Size(250, 151);
            pnlSales.TabIndex = 10;
            // 
            // lblTodaysSalesValue
            // 
            lblTodaysSalesValue.AutoSize = true;
            lblTodaysSalesValue.ForeColor = Color.White;
            lblTodaysSalesValue.Location = new Point(14, 55);
            lblTodaysSalesValue.Name = "lblTodaysSalesValue";
            lblTodaysSalesValue.Size = new Size(50, 20);
            lblTodaysSalesValue.TabIndex = 2;
            lblTodaysSalesValue.Text = "label8";
            lblTodaysSalesValue.Click += lblTodaysSalesValue_Click;
            // 
            // lblTodaysSalesTitle
            // 
            lblTodaysSalesTitle.AutoSize = true;
            lblTodaysSalesTitle.ForeColor = Color.White;
            lblTodaysSalesTitle.Location = new Point(14, 10);
            lblTodaysSalesTitle.Name = "lblTodaysSalesTitle";
            lblTodaysSalesTitle.Size = new Size(111, 20);
            lblTodaysSalesTitle.TabIndex = 0;
            lblTodaysSalesTitle.Text = "TODAY'S SALES";
            // 
            // pnlOrders
            // 
            pnlOrders.BackColor = Color.FromArgb(128, 64, 64);
            pnlOrders.Controls.Add(lblOpenOrdersValue);
            pnlOrders.Controls.Add(lblOpenOrdersTitle);
            pnlOrders.Location = new Point(4, 64);
            pnlOrders.Name = "pnlOrders";
            pnlOrders.Size = new Size(250, 151);
            pnlOrders.TabIndex = 9;
            // 
            // lblOpenOrdersValue
            // 
            lblOpenOrdersValue.AutoSize = true;
            lblOpenOrdersValue.ForeColor = Color.White;
            lblOpenOrdersValue.Location = new Point(14, 55);
            lblOpenOrdersValue.Name = "lblOpenOrdersValue";
            lblOpenOrdersValue.Size = new Size(50, 20);
            lblOpenOrdersValue.TabIndex = 1;
            lblOpenOrdersValue.Text = "label7";
            // 
            // lblOpenOrdersTitle
            // 
            lblOpenOrdersTitle.AutoSize = true;
            lblOpenOrdersTitle.ForeColor = Color.White;
            lblOpenOrdersTitle.Location = new Point(14, 10);
            lblOpenOrdersTitle.Name = "lblOpenOrdersTitle";
            lblOpenOrdersTitle.Size = new Size(65, 20);
            lblOpenOrdersTitle.TabIndex = 0;
            lblOpenOrdersTitle.Text = "ORDERS";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1637, 48);
            panel3.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F);
            label2.Location = new Point(1465, 10);
            label2.Name = "label2";
            label2.Size = new Size(156, 23);
            label2.TabIndex = 1;
            label2.Text = "Home / Dashboard";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label1.Location = new Point(6, 10);
            label1.Name = "label1";
            label1.Size = new Size(114, 28);
            label1.TabIndex = 0;
            label1.Text = "Dashboard";
            // 
            // pnlChartContainer
            // 
            pnlChartContainer.BorderStyle = BorderStyle.FixedSingle;
            pnlChartContainer.Location = new Point(60, 267);
            pnlChartContainer.Name = "pnlChartContainer";
            pnlChartContainer.Size = new Size(712, 582);
            pnlChartContainer.TabIndex = 13;
            // 
            // listViewTodaysSales
            // 
            listViewTodaysSales.GridLines = true;
            listViewTodaysSales.Location = new Point(895, 267);
            listViewTodaysSales.Name = "listViewTodaysSales";
            listViewTodaysSales.Size = new Size(495, 582);
            listViewTodaysSales.TabIndex = 14;
            listViewTodaysSales.UseCompatibleStateImageBehavior = false;
            listViewTodaysSales.View = View.Details;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(895, 244);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 15;
            label3.Text = "Orders";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label3);
            Controls.Add(listViewTodaysSales);
            Controls.Add(pnlChartContainer);
            Controls.Add(pnlStock);
            Controls.Add(pnlCustomers);
            Controls.Add(pnlSales);
            Controls.Add(pnlOrders);
            Controls.Add(panel3);
            Name = "DashboardView";
            Size = new Size(1637, 855);
            Load += DashboardView_Load;
            pnlStock.ResumeLayout(false);
            pnlStock.PerformLayout();
            pnlCustomers.ResumeLayout(false);
            pnlCustomers.PerformLayout();
            pnlSales.ResumeLayout(false);
            pnlSales.PerformLayout();
            pnlOrders.ResumeLayout(false);
            pnlOrders.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlStock;
        private Label lblLowStockTitle;
        private Panel pnlCustomers;
        private Label lblNewCustomersTitle;
        private Panel pnlSales;
        private Label lblTodaysSalesTitle;
        private Panel pnlOrders;
        private Label lblOpenOrdersTitle;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private Label lblLowStockValue;
        private Label lblNewCustomersValue;
        private Label lblTodaysSalesValue;
        private Label lblOpenOrdersValue;
        private Panel pnlChartContainer;
        private ListView listViewTodaysSales;
        private Label label3;
    }
}
