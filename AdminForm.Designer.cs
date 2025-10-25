namespace GoodWheel
{
    partial class AdminForm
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
            panel1 = new Panel();
            bell = new Button();
            mail = new Button();
            button2 = new Button();
            button1 = new Button();
            AdminDashboard = new Label();
            pnlContent = new Panel();
            panel2 = new Panel();
            pictureBox6 = new PictureBox();
            button8 = new Button();
            pictureBox5 = new PictureBox();
            button7 = new Button();
            pictureBox4 = new PictureBox();
            button6 = new Button();
            pictureBox3 = new PictureBox();
            button5 = new Button();
            pictureBox2 = new PictureBox();
            button4 = new Button();
            button3 = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 64, 64);
            panel1.Controls.Add(bell);
            panel1.Controls.Add(mail);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(AdminDashboard);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1366, 70);
            panel1.TabIndex = 0;
            // 
            // bell
            // 
            bell.BackgroundImage = Properties.Resources.bell_icon_16;
            bell.BackgroundImageLayout = ImageLayout.Stretch;
            bell.FlatAppearance.BorderSize = 0;
            bell.FlatStyle = FlatStyle.Flat;
            bell.Location = new Point(1202, 12);
            bell.Name = "bell";
            bell.Size = new Size(40, 40);
            bell.TabIndex = 5;
            bell.UseVisualStyleBackColor = true;
            bell.Visible = false;
            // 
            // mail
            // 
            mail.BackgroundImage = Properties.Resources.mail;
            mail.BackgroundImageLayout = ImageLayout.Stretch;
            mail.FlatAppearance.BorderSize = 0;
            mail.FlatStyle = FlatStyle.Flat;
            mail.Location = new Point(1248, 8);
            mail.Name = "mail";
            mail.Size = new Size(60, 41);
            mail.TabIndex = 4;
            mail.UseVisualStyleBackColor = true;
            mail.Visible = false;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.HotTrack;
            button2.BackgroundImage = Properties.Resources.profile;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(1314, 9);
            button2.Name = "button2";
            button2.Size = new Size(40, 40);
            button2.TabIndex = 3;
            button2.UseVisualStyleBackColor = false;
            button2.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 64, 64);
            button1.BackgroundImage = Properties.Resources.BURGER_LINE;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(243, 9);
            button1.Name = "button1";
            button1.Size = new Size(40, 40);
            button1.TabIndex = 1;
            button1.UseVisualStyleBackColor = false;
            // 
            // AdminDashboard
            // 
            AdminDashboard.AutoSize = true;
            AdminDashboard.BackColor = Color.FromArgb(128, 64, 64);
            AdminDashboard.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            AdminDashboard.ForeColor = Color.White;
            AdminDashboard.Location = new Point(12, 18);
            AdminDashboard.Name = "AdminDashboard";
            AdminDashboard.Size = new Size(221, 32);
            AdminDashboard.TabIndex = 0;
            AdminDashboard.Text = "Admin Dashboard";
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(243, 70);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1123, 605);
            pnlContent.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Gray;
            panel2.Controls.Add(pictureBox6);
            panel2.Controls.Add(button8);
            panel2.Controls.Add(pictureBox5);
            panel2.Controls.Add(button7);
            panel2.Controls.Add(pictureBox4);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(pictureBox3);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(button3);
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 70);
            panel2.Name = "panel2";
            panel2.Size = new Size(243, 605);
            panel2.TabIndex = 1;
            // 
            // pictureBox6
            // 
            pictureBox6.Location = new Point(12, 305);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(40, 40);
            pictureBox6.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox6.TabIndex = 11;
            pictureBox6.TabStop = false;
            // 
            // button8
            // 
            button8.BackColor = Color.FromArgb(192, 64, 0);
            button8.Dock = DockStyle.Bottom;
            button8.FlatAppearance.BorderSize = 0;
            button8.FlatStyle = FlatStyle.Flat;
            button8.Font = new Font("Segoe UI", 12F);
            button8.ForeColor = SystemColors.ControlLight;
            button8.Location = new Point(0, 565);
            button8.Name = "button8";
            button8.Size = new Size(243, 40);
            button8.TabIndex = 10;
            button8.Text = "Logout";
            button8.TextAlign = ContentAlignment.MiddleLeft;
            button8.UseVisualStyleBackColor = false;
            button8.Click += btnLogout_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Location = new Point(12, 245);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(40, 40);
            pictureBox5.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox5.TabIndex = 9;
            pictureBox5.TabStop = false;
            // 
            // button7
            // 
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 12F);
            button7.ForeColor = SystemColors.ControlLight;
            button7.Location = new Point(58, 245);
            button7.Name = "button7";
            button7.Size = new Size(153, 40);
            button7.TabIndex = 8;
            button7.Text = "Transactions";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = false;
            button7.Click += btnTransactions_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(12, 186);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(40, 40);
            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.TabIndex = 7;
            pictureBox4.TabStop = false;
            // 
            // button6
            // 
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 12F);
            button6.ForeColor = SystemColors.ControlLight;
            button6.Location = new Point(58, 186);
            button6.Name = "button6";
            button6.Size = new Size(153, 40);
            button6.TabIndex = 6;
            button6.Text = "Report";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += btnReport_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Location = new Point(12, 124);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(40, 40);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 5;
            pictureBox3.TabStop = false;
            // 
            // button5
            // 
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 12F);
            button5.ForeColor = SystemColors.ControlLight;
            button5.Location = new Point(58, 124);
            button5.Name = "button5";
            button5.Size = new Size(153, 40);
            button5.TabIndex = 4;
            button5.Text = "Admin";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += btnAdmin_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Location = new Point(12, 68);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(40, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // button4
            // 
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 12F);
            button4.ForeColor = SystemColors.ControlLight;
            button4.Location = new Point(58, 68);
            button4.Name = "button4";
            button4.Size = new Size(153, 40);
            button4.TabIndex = 2;
            button4.Text = "Sales";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnSales_Click;
            // 
            // button3
            // 
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 12F);
            button3.ForeColor = SystemColors.ControlLight;
            button3.Location = new Point(58, 15);
            button3.Name = "button3";
            button3.Size = new Size(153, 40);
            button3.TabIndex = 1;
            button3.Text = "Dashboard";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnDashboard_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(40, 40);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // AdminForm
            // 
            ClientSize = new Size(1366, 675);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminForm";
            Text = "AdminForm";
            WindowState = FormWindowState.Maximized;
            Load += AdminForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button bell;
        private Button mail;
        private Button button2;
        private Button button1;
        private Label AdminDashboard;
        private Panel panel2;
        private PictureBox pictureBox6;
        private Button button8;
        private PictureBox pictureBox5;
        private Button button7;
        private PictureBox pictureBox4;
        private Button button6;
        private PictureBox pictureBox3;
        private Button button5;
        private PictureBox pictureBox2;
        private Button button4;
        private Button button3;
        private PictureBox pictureBox1;
        private Panel pnlContent;
    }
}