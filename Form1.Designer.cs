namespace GoodWheel
{
    partial class Landing
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            Username = new TextBox();
            Password = new TextBox();
            label1 = new Label();
            btnlogin = new Button();
            label2 = new Label();
            labelSignupPrompt = new Label();
            linkLabel2 = new LinkLabel();
            labelUsername = new LinkLabel();
            txtPassword = new LinkLabel();
            labelEmail = new Label();
            txtEmail = new TextBox();
            btnSendCode = new Button();
            labelCode = new Label();
            txtCode = new TextBox();
            labelNewPassword = new Label();
            txtNewPassword = new TextBox();
            btnResetPassword = new Button();
            linkBackToLogin = new LinkLabel();
            linkForgotPassword = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.FRONT;
            pictureBox1.Location = new Point(448, 255);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(500, 457);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // Username
            // 
            Username.Location = new Point(1101, 353);
            Username.Multiline = true;
            Username.Name = "Username";
            Username.Size = new Size(252, 34);
            Username.TabIndex = 1;
            Username.TextChanged += Username_TextChanged;
            // 
            // Password
            // 
            Password.Location = new Point(1101, 411);
            Password.Name = "Password";
            Password.Size = new Size(252, 27);
            Password.TabIndex = 2;
            Password.UseSystemPasswordChar = true;
            Password.TextChanged += Password_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe Script", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(1128, 276);
            label1.Name = "label1";
            label1.Size = new Size(194, 38);
            label1.TabIndex = 3;
            label1.Text = "GOOD WHEEL";
            // 
            // btnlogin
            // 
            btnlogin.BackColor = Color.White;
            btnlogin.Cursor = Cursors.Hand;
            btnlogin.FlatAppearance.BorderSize = 0;
            btnlogin.FlatAppearance.MouseOverBackColor = Color.RoyalBlue;
            btnlogin.FlatStyle = FlatStyle.Flat;
            btnlogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnlogin.ForeColor = Color.Red;
            btnlogin.Location = new Point(1101, 479);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(252, 48);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(1111, 555);
            label2.Name = "label2";
            label2.Size = new Size(233, 20);
            label2.TabIndex = 5;
            label2.Text = "────────────────────────────";
            label2.Click += label2_Click;
            // 
            // labelSignupPrompt
            // 
            labelSignupPrompt.AutoSize = true;
            labelSignupPrompt.ForeColor = Color.White;
            labelSignupPrompt.Location = new Point(1116, 636);
            labelSignupPrompt.Name = "labelSignupPrompt";
            labelSignupPrompt.Size = new Size(163, 20);
            labelSignupPrompt.TabIndex = 7;
            labelSignupPrompt.Text = "Don't have an account?";
            // 
            // linkLabel2
            // 
            linkLabel2.AutoSize = true;
            linkLabel2.LinkBehavior = LinkBehavior.NeverUnderline;
            linkLabel2.Location = new Point(1276, 636);
            linkLabel2.Name = "linkLabel2";
            linkLabel2.Size = new Size(59, 20);
            linkLabel2.TabIndex = 8;
            linkLabel2.TabStop = true;
            linkLabel2.Text = "Sign up";
            linkLabel2.LinkClicked += linkLabel2_LinkClicked;
            // 
            // labelUsername
            // 
            labelUsername.AutoSize = true;
            labelUsername.LinkBehavior = LinkBehavior.HoverUnderline;
            labelUsername.LinkColor = Color.White;
            labelUsername.Location = new Point(1015, 363);
            labelUsername.Name = "labelUsername";
            labelUsername.Size = new Size(75, 20);
            labelUsername.TabIndex = 9;
            labelUsername.TabStop = true;
            labelUsername.Text = "Username";
            labelUsername.LinkClicked += linkLabel3_LinkClicked;
            // 
            // txtPassword
            // 
            txtPassword.AutoSize = true;
            txtPassword.LinkBehavior = LinkBehavior.HoverUnderline;
            txtPassword.LinkColor = Color.White;
            txtPassword.Location = new Point(1015, 414);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(70, 20);
            txtPassword.TabIndex = 10;
            txtPassword.TabStop = true;
            txtPassword.Text = "Password";
            txtPassword.LinkClicked += linkLabel4_LinkClicked;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.ForeColor = Color.White;
            labelEmail.Location = new Point(1035, 360);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(49, 20);
            labelEmail.TabIndex = 11;
            labelEmail.Text = "Email:";
            labelEmail.Visible = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(1101, 353);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 12;
            txtEmail.Visible = false;
            // 
            // btnSendCode
            // 
            btnSendCode.Location = new Point(1246, 346);
            btnSendCode.Name = "btnSendCode";
            btnSendCode.Size = new Size(94, 29);
            btnSendCode.TabIndex = 13;
            btnSendCode.Text = "Send Code";
            btnSendCode.UseVisualStyleBackColor = true;
            btnSendCode.Visible = false;
            btnSendCode.Click += btnSendCode_Click;
            // 
            // labelCode
            // 
            labelCode.AutoSize = true;
            labelCode.ForeColor = Color.White;
            labelCode.Location = new Point(997, 407);
            labelCode.Name = "labelCode";
            labelCode.Size = new Size(87, 20);
            labelCode.TabIndex = 14;
            labelCode.Text = "Reset Code:";
            labelCode.Visible = false;
            // 
            // txtCode
            // 
            txtCode.Location = new Point(1101, 404);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(125, 27);
            txtCode.TabIndex = 15;
            txtCode.Visible = false;
            // 
            // labelNewPassword
            // 
            labelNewPassword.AutoSize = true;
            labelNewPassword.ForeColor = Color.White;
            labelNewPassword.Location = new Point(977, 451);
            labelNewPassword.Name = "labelNewPassword";
            labelNewPassword.Size = new Size(107, 20);
            labelNewPassword.TabIndex = 16;
            labelNewPassword.Text = "New Password:";
            labelNewPassword.Visible = false;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Location = new Point(1101, 452);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.Size = new Size(125, 27);
            txtNewPassword.TabIndex = 17;
            txtNewPassword.Visible = false;
            // 
            // btnResetPassword
            // 
            btnResetPassword.Location = new Point(1246, 451);
            btnResetPassword.Name = "btnResetPassword";
            btnResetPassword.Size = new Size(130, 29);
            btnResetPassword.TabIndex = 18;
            btnResetPassword.Text = "Reset Password";
            btnResetPassword.UseVisualStyleBackColor = true;
            btnResetPassword.Visible = false;
            btnResetPassword.Click += btnResetPassword_Click;
            // 
            // linkBackToLogin
            // 
            linkBackToLogin.AutoSize = true;
            linkBackToLogin.Location = new Point(1115, 524);
            linkBackToLogin.Name = "linkBackToLogin";
            linkBackToLogin.Size = new Size(111, 20);
            linkBackToLogin.TabIndex = 19;
            linkBackToLogin.TabStop = true;
            linkBackToLogin.Text = "« Back to Login";
            linkBackToLogin.Visible = false;
            linkBackToLogin.LinkClicked += linkBackToLogin_LinkClicked;
            // 
            // linkForgotPassword
            // 
            linkForgotPassword.AutoSize = true;
            linkForgotPassword.Location = new Point(1165, 592);
            linkForgotPassword.Name = "linkForgotPassword";
            linkForgotPassword.Size = new Size(127, 20);
            linkForgotPassword.TabIndex = 20;
            linkForgotPassword.TabStop = true;
            linkForgotPassword.Text = "Forgot password?";
            linkForgotPassword.LinkClicked += linkForgotPassword_LinkClicked;
            // 
            // Landing
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.Black;
            ClientSize = new Size(1877, 756);
            Controls.Add(linkForgotPassword);
            Controls.Add(linkBackToLogin);
            Controls.Add(btnResetPassword);
            Controls.Add(txtNewPassword);
            Controls.Add(labelNewPassword);
            Controls.Add(txtCode);
            Controls.Add(labelCode);
            Controls.Add(btnSendCode);
            Controls.Add(txtEmail);
            Controls.Add(labelEmail);
            Controls.Add(txtPassword);
            Controls.Add(labelUsername);
            Controls.Add(linkLabel2);
            Controls.Add(labelSignupPrompt);
            Controls.Add(label2);
            Controls.Add(btnlogin);
            Controls.Add(label1);
            Controls.Add(Password);
            Controls.Add(Username);
            Controls.Add(pictureBox1);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.None;
            Name = "Landing";
            Text = "Landing";
            WindowState = FormWindowState.Maximized;
            Load += Landing_Load;
            KeyDown += Landing_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private PictureBox pictureBox1;
        private TextBox Username;
        private TextBox Password;
        private Label label1;
        private Button btnlogin;
        private Label label2;
        private Label labelSignupPrompt;
        private LinkLabel linkLabel2;
        private LinkLabel labelUsername;
        private LinkLabel txtPassword;
        private Label labelEmail;
        private TextBox txtEmail;
        private Button btnSendCode;
        private Label labelCode;
        private TextBox txtCode;
        private Label labelNewPassword;
        private TextBox txtNewPassword;
        private Button btnResetPassword;
        private LinkLabel linkBackToLogin;
        private LinkLabel linkForgotPassword;
    }
}