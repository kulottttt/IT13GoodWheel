namespace GoodWheel
{
    partial class ReportView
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
            dgvSalesReport = new DataGridView();
            lblTotalLabel = new Label();
            lblGrandTotalValue = new Label();
            btnPrint = new Button();
            btnPrev = new Button();
            btnNext = new Button();
            lblPageInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvSalesReport).BeginInit();
            SuspendLayout();
            // 
            // dgvSalesReport
            // 
            dgvSalesReport.BackgroundColor = Color.White;
            dgvSalesReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSalesReport.Location = new Point(0, 3);
            dgvSalesReport.Name = "dgvSalesReport";
            dgvSalesReport.RowHeadersWidth = 51;
            dgvSalesReport.Size = new Size(1641, 933);
            dgvSalesReport.TabIndex = 0;
            // 
            // lblTotalLabel
            // 
            lblTotalLabel.AutoSize = true;
            lblTotalLabel.BackColor = Color.IndianRed;
            lblTotalLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalLabel.Location = new Point(1411, 956);
            lblTotalLabel.Name = "lblTotalLabel";
            lblTotalLabel.Size = new Size(124, 23);
            lblTotalLabel.TabIndex = 2;
            lblTotalLabel.Text = "GRAND TOTAL:";
            // 
            // lblGrandTotalValue
            // 
            lblGrandTotalValue.AutoSize = true;
            lblGrandTotalValue.BackColor = Color.IndianRed;
            lblGrandTotalValue.Font = new Font("Segoe UI", 11F);
            lblGrandTotalValue.Location = new Point(1566, 954);
            lblGrandTotalValue.Name = "lblGrandTotalValue";
            lblGrandTotalValue.Size = new Size(57, 25);
            lblGrandTotalValue.TabIndex = 2;
            lblGrandTotalValue.Text = "₱0.00";
            // 
            // btnPrint
            // 
            btnPrint.BackColor = SystemColors.MenuHighlight;
            btnPrint.ForeColor = SystemColors.ActiveCaptionText;
            btnPrint.Location = new Point(3, 958);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(115, 29);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "Print Report";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.LightGray;
            btnPrev.Location = new Point(130, 958);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(35, 29);
            btnPrev.TabIndex = 4;
            btnPrev.Text = "<";
            btnPrev.UseVisualStyleBackColor = false;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.LightGray;
            btnNext.Location = new Point(260, 958);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(35, 29);
            btnNext.TabIndex = 6;
            btnNext.Text = ">";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(171, 962);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(83, 20);
            lblPageInfo.TabIndex = 5;
            lblPageInfo.Text = "Page 1 of 1";
            // 
            // ReportView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(btnPrint);
            Controls.Add(lblGrandTotalValue);
            Controls.Add(lblTotalLabel);
            Controls.Add(dgvSalesReport);
            Controls.Add(btnPrev);
            Controls.Add(lblPageInfo);
            Controls.Add(btnNext);
            Name = "ReportView";
            Size = new Size(1679, 1065);
            Load += ReportView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSalesReport).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        // ✅ Added this to fix the missing event handler
        private void ReportView_Load(object sender, EventArgs e)
        {
            // This ensures the designer event compiles properly.
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSalesReport;
        private Label lblTotalLabel;
        private Label lblGrandTotalValue;
        private Button btnPrint;
        private Button btnPrev;
        private Button btnNext;
        private Label lblPageInfo;

    }
}
