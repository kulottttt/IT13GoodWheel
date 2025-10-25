namespace GoodWheel
{
    partial class ServiceManagementView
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
            dgvServices = new DataGridView();
            btnAddService = new Button();
            btnRemoveService = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvServices).BeginInit();
            SuspendLayout();
            // 
            // dgvServices
            // 
            dgvServices.AllowUserToAddRows = false;
            dgvServices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvServices.Dock = DockStyle.Fill;
            dgvServices.Location = new Point(0, 0);
            dgvServices.Name = "dgvServices";
            dgvServices.RowHeadersWidth = 51;
            dgvServices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvServices.Size = new Size(1167, 450);
            dgvServices.TabIndex = 3;
            // 
            // btnAddService
            // 
            btnAddService.Location = new Point(382, 379);
            btnAddService.Name = "btnAddService";
            btnAddService.Size = new Size(118, 29);
            btnAddService.TabIndex = 4;
            btnAddService.Text = "Add Service";
            btnAddService.UseVisualStyleBackColor = true;
            btnAddService.Click += btnAddService_Click;
            // 
            // btnRemoveService
            // 
            btnRemoveService.Location = new Point(535, 379);
            btnRemoveService.Name = "btnRemoveService";
            btnRemoveService.Size = new Size(143, 29);
            btnRemoveService.TabIndex = 5;
            btnRemoveService.Text = "Remove Service";
            btnRemoveService.UseVisualStyleBackColor = true;
            btnRemoveService.Click += btnRemoveService_Click;
            // 
            // ServiceManagementView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnRemoveService);
            Controls.Add(btnAddService);
            Controls.Add(dgvServices);
            Name = "ServiceManagementView";
            Size = new Size(1167, 450);
            ((System.ComponentModel.ISupportInitialize)dgvServices).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvServices;
        private Button btnAddService;
        private Button btnRemoveService;
    }
}