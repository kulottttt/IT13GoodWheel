namespace GoodWheel
{
    partial class ServiceSelectionForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            availableServicesListBox = new ListBox();
            selectedServicesListBox = new ListBox();
            addServiceButton = new Button();
            removeServiceButton = new Button();
            confirmButton = new Button();
            cancelButton = new Button();
            lblAvailableServices = new Label();
            lblSelectedServices = new Label();
            txtSearch = new TextBox();
            SuspendLayout();
            // 
            // availableServicesListBox
            // 
            availableServicesListBox.BackColor = Color.White;
            availableServicesListBox.FormattingEnabled = true;
            availableServicesListBox.Location = new Point(42, 96);
            availableServicesListBox.Name = "availableServicesListBox";
            availableServicesListBox.Size = new Size(348, 324);
            availableServicesListBox.TabIndex = 0;
            availableServicesListBox.SelectedIndexChanged += availableServicesListBox_SelectedIndexChanged;
            availableServicesListBox.DoubleClick += addServiceButton_Click;
            // 
            // selectedServicesListBox
            // 
            selectedServicesListBox.BackColor = Color.White;
            selectedServicesListBox.FormattingEnabled = true;
            selectedServicesListBox.Location = new Point(619, 66);
            selectedServicesListBox.Name = "selectedServicesListBox";
            selectedServicesListBox.Size = new Size(348, 364);
            selectedServicesListBox.TabIndex = 1;
            selectedServicesListBox.SelectedIndexChanged += selectedServicesListBox_SelectedIndexChanged;
            selectedServicesListBox.DoubleClick += removeServiceButton_Click;
            // 
            // addServiceButton
            // 
            addServiceButton.BackColor = Color.LightGray;
            addServiceButton.FlatAppearance.BorderColor = Color.IndianRed;
            addServiceButton.Location = new Point(281, 436);
            addServiceButton.Name = "addServiceButton";
            addServiceButton.Size = new Size(109, 29);
            addServiceButton.TabIndex = 2;
            addServiceButton.Text = "Add Service";
            addServiceButton.UseVisualStyleBackColor = false;
            addServiceButton.Click += addServiceButton_Click;
            // 
            // removeServiceButton
            // 
            removeServiceButton.BackColor = Color.LightGray;
            removeServiceButton.Location = new Point(619, 436);
            removeServiceButton.Name = "removeServiceButton";
            removeServiceButton.Size = new Size(136, 29);
            removeServiceButton.TabIndex = 3;
            removeServiceButton.Text = "Remove Service";
            removeServiceButton.UseVisualStyleBackColor = false;
            removeServiceButton.Click += removeServiceButton_Click;
            // 
            // confirmButton
            // 
            confirmButton.BackColor = Color.DodgerBlue;
            confirmButton.Location = new Point(429, 500);
            confirmButton.Name = "confirmButton";
            confirmButton.Size = new Size(81, 29);
            confirmButton.TabIndex = 4;
            confirmButton.Text = "Confirm";
            confirmButton.UseVisualStyleBackColor = false;
            confirmButton.Click += confirmButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.LightGray;
            cancelButton.Location = new Point(532, 500);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(81, 29);
            cancelButton.TabIndex = 5;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += cancelButton_Click;
            // 
            // lblAvailableServices
            // 
            lblAvailableServices.AutoSize = true;
            lblAvailableServices.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAvailableServices.Location = new Point(42, 36);
            lblAvailableServices.Name = "lblAvailableServices";
            lblAvailableServices.Size = new Size(154, 23);
            lblAvailableServices.TabIndex = 8;
            lblAvailableServices.Text = "Available Services";
            // 
            // lblSelectedServices
            // 
            lblSelectedServices.AutoSize = true;
            lblSelectedServices.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSelectedServices.Location = new Point(619, 36);
            lblSelectedServices.Name = "lblSelectedServices";
            lblSelectedServices.Size = new Size(148, 23);
            lblSelectedServices.TabIndex = 9;
            lblSelectedServices.Text = "Selected Services";
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.LightGray;
            txtSearch.Location = new Point(42, 66);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search services...";
            txtSearch.Size = new Size(348, 27);
            txtSearch.TabIndex = 10;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // ServiceSelectionForm
            // 
            AcceptButton = confirmButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(128, 64, 64);
            CancelButton = cancelButton;
            ClientSize = new Size(1069, 574);
            Controls.Add(txtSearch);
            Controls.Add(lblSelectedServices);
            Controls.Add(lblAvailableServices);
            Controls.Add(cancelButton);
            Controls.Add(confirmButton);
            Controls.Add(removeServiceButton);
            Controls.Add(addServiceButton);
            Controls.Add(selectedServicesListBox);
            Controls.Add(availableServicesListBox);
            Name = "ServiceSelectionForm";
            Text = "ServiceSelectionForm";
            Load += ServiceSelectionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox availableServicesListBox;
        private Button addServiceButton;
        private ListBox selectedServicesListBox;
        private Button removeServiceButton;
        private Button confirmButton;
        private Button cancelButton;
        private Label lblAvailableServices;
        private Label lblSelectedServices;
        private TextBox txtSearch;
    }
}