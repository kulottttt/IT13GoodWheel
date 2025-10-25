namespace GoodWheel
{
    partial class SignupForm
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            txtEmail = new TextBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            signup = new Button();
            label3 = new Label();
            login = new LinkLabel();
            cmbRole = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(257, 214);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(315, 34);
            txtUsername.TabIndex = 0;
            txtUsername.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(257, 263);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(315, 34);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.TextChanged += textBox2_TextChanged;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(257, 312);
            txtConfirmPassword.Multiline = true;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(315, 34);
            txtConfirmPassword.TabIndex = 2;
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.TextChanged += confirmpassword_TextChanged;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(257, 361);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(315, 34);
            txtEmail.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.SMOL;
            pictureBox1.Location = new Point(250, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(333, 187);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(250, 469);
            label1.Name = "label1";
            label1.Size = new Size(322, 20);
            label1.TabIndex = 5;
            label1.Text = "People who use our service may have uploaded";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.Control;
            label2.Location = new Point(269, 489);
            label2.Name = "label2";
            label2.Size = new Size(281, 20);
            label2.TabIndex = 6;
            label2.Text = "your contact information to Good Wheel.";
            label2.Click += label2_Click;
            // 
            // signup
            // 
            signup.Cursor = Cursors.Hand;
            signup.ForeColor = Color.Red;
            signup.Location = new Point(250, 529);
            signup.Name = "signup";
            signup.Size = new Size(333, 40);
            signup.TabIndex = 7;
            signup.Text = "Sign Up";
            signup.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.Control;
            label3.Location = new Point(298, 577);
            label3.Name = "label3";
            label3.Size = new Size(126, 20);
            label3.TabIndex = 8;
            label3.Text = "Have an account?";
            // 
            // login
            // 
            login.AutoSize = true;
            login.LinkBehavior = LinkBehavior.NeverUnderline;
            login.Location = new Point(430, 577);
            login.Name = "login";
            login.Size = new Size(46, 20);
            login.TabIndex = 9;
            login.TabStop = true;
            login.Text = "Login";
            login.LinkClicked += login_LinkClicked;
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Cashier", "Inventory User" });
            cmbRole.Location = new Point(257, 410);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(315, 28);
            cmbRole.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(163, 217);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 12;
            label4.Text = "Username:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(403, 315);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(168, 266);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 14;
            label6.Text = "Password:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = SystemColors.ButtonFace;
            label7.Location = new Point(111, 312);
            label7.Name = "label7";
            label7.Size = new Size(130, 20);
            label7.TabIndex = 15;
            label7.Text = "Confirm Password:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(192, 361);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 16;
            label8.Text = "Email:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = SystemColors.ButtonFace;
            label9.Location = new Point(192, 410);
            label9.Name = "label9";
            label9.Size = new Size(42, 20);
            label9.TabIndex = 17;
            label9.Text = "Role:";
            // 
            // SignupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            ClientSize = new Size(857, 650);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cmbRole);
            Controls.Add(login);
            Controls.Add(label3);
            Controls.Add(signup);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(txtEmail);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "SignupForm";
            Text = "Signup";
            Load += SignupForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtEmail;
        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Button signup;
        private Label label3;
        private LinkLabel login;
        private ComboBox cmbRole;   // ✅ Added ComboBox
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}
