namespace GoodWheel
{
    partial class SalesView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code
        private void InitializeComponent()
        {
            panelDaily = new Panel();
            lblDailyTitle = new Label();
            lblDaily = new Label();
            panelWeekly = new Panel();
            lblWeeklyTitle = new Label();
            lblWeekly = new Label();
            panelMonthly = new Panel();
            lblMonthlyTitle = new Label();
            lblMonthly = new Label();
            panelAnnually = new Panel();
            lblAnnuallyTitle = new Label();
            lblAnnually = new Label();
            panelDaily.SuspendLayout();
            panelWeekly.SuspendLayout();
            panelMonthly.SuspendLayout();
            panelAnnually.SuspendLayout();
            SuspendLayout();
            // 
            // panelDaily
            // 
            panelDaily.BackColor = Color.FromArgb(128, 64, 64);
            panelDaily.Controls.Add(lblDailyTitle);
            panelDaily.Controls.Add(lblDaily);
            panelDaily.Location = new Point(16, 13);
            panelDaily.Name = "panelDaily";
            panelDaily.Size = new Size(221, 102);
            panelDaily.TabIndex = 0;
            // 
            // lblDailyTitle
            // 
            lblDailyTitle.AutoSize = true;
            lblDailyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDailyTitle.ForeColor = Color.White;
            lblDailyTitle.Location = new Point(14, 10);
            lblDailyTitle.Name = "lblDailyTitle";
            lblDailyTitle.Size = new Size(113, 23);
            lblDailyTitle.TabIndex = 0;
            lblDailyTitle.Text = "DAILY SALES";
            // 
            // lblDaily
            // 
            lblDaily.AutoSize = true;
            lblDaily.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDaily.ForeColor = Color.White;
            lblDaily.Location = new Point(14, 45);
            lblDaily.Name = "lblDaily";
            lblDaily.Size = new Size(89, 37);
            lblDaily.TabIndex = 1;
            lblDaily.Text = "₱0.00";
            // 
            // panelWeekly
            // 
            panelWeekly.BackColor = Color.FromArgb(128, 64, 64);
            panelWeekly.Controls.Add(lblWeeklyTitle);
            panelWeekly.Controls.Add(lblWeekly);
            panelWeekly.Location = new Point(447, 13);
            panelWeekly.Name = "panelWeekly";
            panelWeekly.Size = new Size(226, 102);
            panelWeekly.TabIndex = 1;
            // 
            // lblWeeklyTitle
            // 
            lblWeeklyTitle.AutoSize = true;
            lblWeeklyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblWeeklyTitle.ForeColor = Color.White;
            lblWeeklyTitle.Location = new Point(20, 10);
            lblWeeklyTitle.Name = "lblWeeklyTitle";
            lblWeeklyTitle.Size = new Size(129, 23);
            lblWeeklyTitle.TabIndex = 0;
            lblWeeklyTitle.Text = "WEEKLY SALES";
            // 
            // lblWeekly
            // 
            lblWeekly.AutoSize = true;
            lblWeekly.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblWeekly.ForeColor = Color.White;
            lblWeekly.Location = new Point(20, 45);
            lblWeekly.Name = "lblWeekly";
            lblWeekly.Size = new Size(89, 37);
            lblWeekly.TabIndex = 1;
            lblWeekly.Text = "₱0.00";
            // 
            // panelMonthly
            // 
            panelMonthly.BackColor = Color.FromArgb(128, 64, 64);
            panelMonthly.Controls.Add(lblMonthlyTitle);
            panelMonthly.Controls.Add(lblMonthly);
            panelMonthly.Location = new Point(924, 13);
            panelMonthly.Name = "panelMonthly";
            panelMonthly.Size = new Size(236, 102);
            panelMonthly.TabIndex = 2;
            // 
            // lblMonthlyTitle
            // 
            lblMonthlyTitle.AutoSize = true;
            lblMonthlyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMonthlyTitle.ForeColor = Color.White;
            lblMonthlyTitle.Location = new Point(18, 10);
            lblMonthlyTitle.Name = "lblMonthlyTitle";
            lblMonthlyTitle.Size = new Size(148, 23);
            lblMonthlyTitle.TabIndex = 0;
            lblMonthlyTitle.Text = "MONTHLY SALES";
            lblMonthlyTitle.Click += lblMonthlyTitle_Click;
            // 
            // lblMonthly
            // 
            lblMonthly.AutoSize = true;
            lblMonthly.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblMonthly.ForeColor = Color.White;
            lblMonthly.Location = new Point(18, 45);
            lblMonthly.Name = "lblMonthly";
            lblMonthly.Size = new Size(89, 37);
            lblMonthly.TabIndex = 1;
            lblMonthly.Text = "₱0.00";
            lblMonthly.Click += lblMonthly_Click;
            // 
            // panelAnnually
            // 
            panelAnnually.BackColor = Color.FromArgb(128, 64, 64);
            panelAnnually.Controls.Add(lblAnnuallyTitle);
            panelAnnually.Controls.Add(lblAnnually);
            panelAnnually.Location = new Point(1366, 13);
            panelAnnually.Name = "panelAnnually";
            panelAnnually.Size = new Size(233, 102);
            panelAnnually.TabIndex = 3;
            // 
            // lblAnnuallyTitle
            // 
            lblAnnuallyTitle.AutoSize = true;
            lblAnnuallyTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAnnuallyTitle.ForeColor = Color.White;
            lblAnnuallyTitle.Location = new Point(23, 10);
            lblAnnuallyTitle.Name = "lblAnnuallyTitle";
            lblAnnuallyTitle.Size = new Size(136, 23);
            lblAnnuallyTitle.TabIndex = 0;
            lblAnnuallyTitle.Text = "ANNUAL SALES";
            // 
            // lblAnnually
            // 
            lblAnnually.AutoSize = true;
            lblAnnually.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAnnually.ForeColor = Color.White;
            lblAnnually.Location = new Point(23, 45);
            lblAnnually.Name = "lblAnnually";
            lblAnnually.Size = new Size(89, 37);
            lblAnnually.TabIndex = 1;
            lblAnnually.Text = "₱0.00";
            // 
            // SalesView
            // 
            BackColor = Color.WhiteSmoke;
            Controls.Add(panelMonthly);
            Controls.Add(panelWeekly);
            Controls.Add(panelDaily);
            Controls.Add(panelAnnually);
            Name = "SalesView";
            Size = new Size(1622, 550);
            Load += SalesView_Load;
            panelDaily.ResumeLayout(false);
            panelDaily.PerformLayout();
            panelWeekly.ResumeLayout(false);
            panelWeekly.PerformLayout();
            panelMonthly.ResumeLayout(false);
            panelMonthly.PerformLayout();
            panelAnnually.ResumeLayout(false);
            panelAnnually.PerformLayout();
            ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartSales;
        private System.Windows.Forms.Panel panelDaily;
        private System.Windows.Forms.Panel panelWeekly;
        private System.Windows.Forms.Panel panelMonthly;
        private System.Windows.Forms.Panel panelAnnually;
        private System.Windows.Forms.Label lblDailyTitle;
        private System.Windows.Forms.Label lblWeeklyTitle;
        private System.Windows.Forms.Label lblMonthlyTitle;
        private System.Windows.Forms.Label lblAnnuallyTitle;
        private System.Windows.Forms.Label lblDaily;
        private System.Windows.Forms.Label lblWeekly;
        private System.Windows.Forms.Label lblMonthly;
        private System.Windows.Forms.Label lblAnnually;
    }
}
