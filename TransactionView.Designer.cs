namespace GoodWheel
{
    partial class TransactionView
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
            dgvTransactions = new DataGridView();
            pnlFilters = new Panel();
            btnReset = new Button();
            btnFilter = new Button();
            dtpEndDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblStartDate = new Label();
            txtSearchTID = new TextBox();
            lblSearch = new Label();
            pnlDetails = new Panel();
            dgvTransactionDetails = new DataGridView();
            pnlDetailHeader = new Panel();
            btnExportPdf = new Button();
            btnPrintReceipt = new Button();
            lblDetailTotal = new Label();
            lblDetailDate = new Label();
            lblDetailTID = new Label();
            lblDetailTotalLabel = new Label();
            lblDetailDateLabel = new Label();
            lblDetailTIDLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            pnlFilters.SuspendLayout();
            pnlDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTransactionDetails).BeginInit();
            pnlDetailHeader.SuspendLayout();
            SuspendLayout();
            // 
            // dgvTransactions
            // 
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.AllowUserToDeleteRows = false;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(0, 66);
            dgvTransactions.Margin = new Padding(3, 4, 3, 4);
            dgvTransactions.MultiSelect = false;
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.ReadOnly = true;
            dgvTransactions.RowHeadersWidth = 51;
            dgvTransactions.RowTemplate.Height = 25;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.Size = new Size(1285, 1013);
            dgvTransactions.TabIndex = 0;
            dgvTransactions.CellContentClick += dgvTransactions_CellContentClick;
            dgvTransactions.SelectionChanged += dgvTransactions_SelectionChanged;
            // 
            // pnlFilters
            // 
            pnlFilters.Controls.Add(btnReset);
            pnlFilters.Controls.Add(btnFilter);
            pnlFilters.Controls.Add(dtpEndDate);
            pnlFilters.Controls.Add(lblEndDate);
            pnlFilters.Controls.Add(dtpStartDate);
            pnlFilters.Controls.Add(lblStartDate);
            pnlFilters.Controls.Add(txtSearchTID);
            pnlFilters.Controls.Add(lblSearch);
            pnlFilters.Location = new Point(0, 0);
            pnlFilters.Margin = new Padding(3, 4, 3, 4);
            pnlFilters.Name = "pnlFilters";
            pnlFilters.Size = new Size(1749, 57);
            pnlFilters.TabIndex = 1;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(964, 12);
            btnReset.Margin = new Padding(3, 4, 3, 4);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(103, 40);
            btnReset.TabIndex = 7;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(823, 13);
            btnFilter.Margin = new Padding(3, 4, 3, 4);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(103, 40);
            btnFilter.TabIndex = 6;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(663, 19);
            dtpEndDate.Margin = new Padding(3, 4, 3, 4);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(137, 27);
            dtpEndDate.TabIndex = 5;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(589, 24);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(73, 20);
            lblEndDate.TabIndex = 4;
            lblEndDate.Text = "End Date:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(434, 19);
            dtpStartDate.Margin = new Padding(3, 4, 3, 4);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(137, 27);
            dtpStartDate.TabIndex = 3;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(354, 24);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(79, 20);
            lblStartDate.TabIndex = 2;
            lblStartDate.Text = "Start Date:";
            // 
            // txtSearchTID
            // 
            txtSearchTID.Location = new Point(114, 19);
            txtSearchTID.Margin = new Padding(3, 4, 3, 4);
            txtSearchTID.Name = "txtSearchTID";
            txtSearchTID.Size = new Size(228, 27);
            txtSearchTID.TabIndex = 1;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(11, 24);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(103, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search by TID:";
            // 
            // pnlDetails
            // 
            pnlDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlDetails.Controls.Add(dgvTransactionDetails);
            pnlDetails.Controls.Add(pnlDetailHeader);
            pnlDetails.Location = new Point(1273, 65);
            pnlDetails.Margin = new Padding(3, 4, 3, 4);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(402, 1014);
            pnlDetails.TabIndex = 2;
            // 
            // dgvTransactionDetails
            // 
            dgvTransactionDetails.AllowUserToAddRows = false;
            dgvTransactionDetails.AllowUserToDeleteRows = false;
            dgvTransactionDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactionDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactionDetails.Dock = DockStyle.Bottom;
            dgvTransactionDetails.Location = new Point(0, 218);
            dgvTransactionDetails.Margin = new Padding(3, 4, 3, 4);
            dgvTransactionDetails.Name = "dgvTransactionDetails";
            dgvTransactionDetails.ReadOnly = true;
            dgvTransactionDetails.RowHeadersWidth = 51;
            dgvTransactionDetails.RowTemplate.Height = 25;
            dgvTransactionDetails.Size = new Size(400, 794);
            dgvTransactionDetails.TabIndex = 1;
            dgvTransactionDetails.CellContentClick += dgvTransactionDetails_CellContentClick;
            // 
            // pnlDetailHeader
            // 
            pnlDetailHeader.Controls.Add(btnExportPdf);
            pnlDetailHeader.Controls.Add(btnPrintReceipt);
            pnlDetailHeader.Controls.Add(lblDetailTotal);
            pnlDetailHeader.Controls.Add(lblDetailDate);
            pnlDetailHeader.Controls.Add(lblDetailTID);
            pnlDetailHeader.Controls.Add(lblDetailTotalLabel);
            pnlDetailHeader.Controls.Add(lblDetailDateLabel);
            pnlDetailHeader.Controls.Add(lblDetailTIDLabel);
            pnlDetailHeader.Location = new Point(1, 4);
            pnlDetailHeader.Margin = new Padding(3, 4, 3, 4);
            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Size = new Size(403, 627);
            pnlDetailHeader.TabIndex = 0;
            // 
            // btnExportPdf
            // 
            btnExportPdf.Location = new Point(168, 113);
            btnExportPdf.Margin = new Padding(3, 4, 3, 4);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Size = new Size(114, 40);
            btnExportPdf.TabIndex = 7;
            btnExportPdf.Text = "Print Report";
            btnExportPdf.UseVisualStyleBackColor = true;
            btnExportPdf.Click += btnExportPdf_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Location = new Point(17, 113);
            btnPrintReceipt.Margin = new Padding(3, 4, 3, 4);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(135, 40);
            btnPrintReceipt.TabIndex = 6;
            btnPrintReceipt.Text = "Preview Receipt";
            btnPrintReceipt.UseVisualStyleBackColor = true;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // lblDetailTotal
            // 
            lblDetailTotal.AutoSize = true;
            lblDetailTotal.Location = new Point(137, 80);
            lblDetailTotal.Name = "lblDetailTotal";
            lblDetailTotal.Size = new Size(15, 20);
            lblDetailTotal.TabIndex = 5;
            lblDetailTotal.Text = "-";
            // 
            // lblDetailDate
            // 
            lblDetailDate.AutoSize = true;
            lblDetailDate.Location = new Point(137, 47);
            lblDetailDate.Name = "lblDetailDate";
            lblDetailDate.Size = new Size(15, 20);
            lblDetailDate.TabIndex = 4;
            lblDetailDate.Text = "-";
            // 
            // lblDetailTID
            // 
            lblDetailTID.AutoSize = true;
            lblDetailTID.Location = new Point(137, 13);
            lblDetailTID.Name = "lblDetailTID";
            lblDetailTID.Size = new Size(15, 20);
            lblDetailTID.TabIndex = 3;
            lblDetailTID.Text = "-";
            // 
            // lblDetailTotalLabel
            // 
            lblDetailTotalLabel.AutoSize = true;
            lblDetailTotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTotalLabel.Location = new Point(17, 80);
            lblDetailTotalLabel.Name = "lblDetailTotalLabel";
            lblDetailTotalLabel.Size = new Size(110, 20);
            lblDetailTotalLabel.TabIndex = 2;
            lblDetailTotalLabel.Text = "Total Amount:";
            lblDetailTotalLabel.Click += lblDetailTotalLabel_Click;
            // 
            // lblDetailDateLabel
            // 
            lblDetailDateLabel.AutoSize = true;
            lblDetailDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailDateLabel.Location = new Point(17, 47);
            lblDetailDateLabel.Name = "lblDetailDateLabel";
            lblDetailDateLabel.Size = new Size(46, 20);
            lblDetailDateLabel.TabIndex = 1;
            lblDetailDateLabel.Text = "Date:";
            // 
            // lblDetailTIDLabel
            // 
            lblDetailTIDLabel.AutoSize = true;
            lblDetailTIDLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDetailTIDLabel.Location = new Point(17, 13);
            lblDetailTIDLabel.Name = "lblDetailTIDLabel";
            lblDetailTIDLabel.Size = new Size(114, 20);
            lblDetailTIDLabel.TabIndex = 0;
            lblDetailTIDLabel.Text = "Transaction ID:";
            // 
            // TransactionView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlDetails);
            Controls.Add(pnlFilters);
            Controls.Add(dgvTransactions);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TransactionView";
            Size = new Size(1685, 1075);
            Load += TransactionView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            pnlFilters.ResumeLayout(false);
            pnlFilters.PerformLayout();
            pnlDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTransactionDetails).EndInit();
            pnlDetailHeader.ResumeLayout(false);
            pnlDetailHeader.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.TextBox txtSearchTID;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlDetails;
        private System.Windows.Forms.DataGridView dgvTransactionDetails;
        private System.Windows.Forms.Panel pnlDetailHeader;
        private System.Windows.Forms.Label lblDetailTotal;
        private System.Windows.Forms.Label lblDetailDate;
        private System.Windows.Forms.Label lblDetailTID;
        private System.Windows.Forms.Label lblDetailTotalLabel;
        private System.Windows.Forms.Label lblDetailDateLabel;
        private System.Windows.Forms.Label lblDetailTIDLabel;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Button btnExportPdf;
    }
}