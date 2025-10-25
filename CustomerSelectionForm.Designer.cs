namespace GoodWheel
{
    partial class CustomerSelectionForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnSelectCustomer = new Button();
            cboExistingCustomers = new ComboBox();
            groupBox2 = new GroupBox();
            btnCreateAndSelect = new Button();
            txtMiddleName = new TextBox();
            label3 = new Label();
            txtLastName = new TextBox();
            label2 = new Label();
            txtFirstName = new TextBox();
            label1 = new Label();
            btnContinueAsGuest = new Button();
            txtCustomerEmail = new TextBox();
            label4 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSelectCustomer);
            groupBox1.Controls.Add(cboExistingCustomers);
            groupBox1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox1.Location = new Point(14, 16);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(411, 133);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select Existing Customer";
            // 
            // btnSelectCustomer
            // 
            btnSelectCustomer.Font = new Font("Segoe UI", 9F);
            btnSelectCustomer.Location = new Point(274, 73);
            btnSelectCustomer.Margin = new Padding(3, 4, 3, 4);
            btnSelectCustomer.Name = "btnSelectCustomer";
            btnSelectCustomer.Size = new Size(126, 40);
            btnSelectCustomer.TabIndex = 1;
            btnSelectCustomer.Text = "Select Customer";
            btnSelectCustomer.UseVisualStyleBackColor = true;
            btnSelectCustomer.Click += btnSelectCustomer_Click;
            // 
            // cboExistingCustomers
            // 
            cboExistingCustomers.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboExistingCustomers.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboExistingCustomers.Font = new Font("Segoe UI", 9F);
            cboExistingCustomers.FormattingEnabled = true;
            cboExistingCustomers.Location = new Point(17, 33);
            cboExistingCustomers.Margin = new Padding(3, 4, 3, 4);
            cboExistingCustomers.Name = "cboExistingCustomers";
            cboExistingCustomers.Size = new Size(382, 28);
            cboExistingCustomers.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtCustomerEmail);
            groupBox2.Controls.Add(btnCreateAndSelect);
            groupBox2.Controls.Add(txtMiddleName);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtLastName);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(txtFirstName);
            groupBox2.Controls.Add(label1);
            groupBox2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            groupBox2.Location = new Point(14, 167);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(411, 251);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Or, Create New Customer";
            // 
            // btnCreateAndSelect
            // 
            btnCreateAndSelect.Font = new Font("Segoe UI", 9F);
            btnCreateAndSelect.Location = new Point(216, 194);
            btnCreateAndSelect.Margin = new Padding(3, 4, 3, 4);
            btnCreateAndSelect.Name = "btnCreateAndSelect";
            btnCreateAndSelect.Size = new Size(183, 40);
            btnCreateAndSelect.TabIndex = 6;
            btnCreateAndSelect.Text = "Create and Select";
            btnCreateAndSelect.UseVisualStyleBackColor = true;
            btnCreateAndSelect.Click += btnCreateAndSelect_Click;
            // 
            // txtMiddleName
            // 
            txtMiddleName.Font = new Font("Segoe UI", 9F);
            txtMiddleName.Location = new Point(126, 113);
            txtMiddleName.Margin = new Padding(3, 4, 3, 4);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(274, 27);
            txtMiddleName.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(17, 117);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 4;
            label3.Text = "Middle Name:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 9F);
            txtLastName.Location = new Point(126, 73);
            txtLastName.Margin = new Padding(3, 4, 3, 4);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(274, 27);
            txtLastName.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(38, 76);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 2;
            label2.Text = "Last Name:";
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 9F);
            txtFirstName.Location = new Point(126, 33);
            txtFirstName.Margin = new Padding(3, 4, 3, 4);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(274, 27);
            txtFirstName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(37, 36);
            label1.Name = "label1";
            label1.Size = new Size(83, 20);
            label1.TabIndex = 0;
            label1.Text = "First Name:";
            // 
            // btnContinueAsGuest
            // 
            btnContinueAsGuest.Location = new Point(12, 439);
            btnContinueAsGuest.Margin = new Padding(3, 4, 3, 4);
            btnContinueAsGuest.Name = "btnContinueAsGuest";
            btnContinueAsGuest.Size = new Size(171, 40);
            btnContinueAsGuest.TabIndex = 2;
            btnContinueAsGuest.Text = "Continue as Guest";
            btnContinueAsGuest.UseVisualStyleBackColor = true;
            btnContinueAsGuest.Click += btnContinueAsGuest_Click;
            // 
            // txtCustomerEmail
            // 
            txtCustomerEmail.Font = new Font("Segoe UI", 9F);
            txtCustomerEmail.Location = new Point(126, 159);
            txtCustomerEmail.Margin = new Padding(3, 4, 3, 4);
            txtCustomerEmail.Name = "txtCustomerEmail";
            txtCustomerEmail.Size = new Size(274, 27);
            txtCustomerEmail.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(71, 159);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 8;
            label4.Text = "Email:";
            // 
            // CustomerSelectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 503);
            Controls.Add(btnContinueAsGuest);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CustomerSelectionForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select or Create Customer";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSelectCustomer;
        private System.Windows.Forms.ComboBox cboExistingCustomers;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnCreateAndSelect;
        private System.Windows.Forms.TextBox txtMiddleName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnContinueAsGuest;
        private Label label4;
        private TextBox textBox1;
        private TextBox txtCustomerEmail;
    }
}