using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System;
using System.Windows.Forms;
using System.Linq;
using System.Net;
using System.Net.Mail;

#nullable disable

namespace GoodWheel
{
    public partial class Landing : Form
    {
        private static string connectionString = "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        public Landing()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }

        private void Landing_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
            // --- ADDED: Start by showing only the login controls ---
            ShowLoginView(true);
        }

        private void Landing_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }

        // Your original event handlers remain untouched
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SignupForm signup = new SignupForm();
            signup.Show();
            this.Hide();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string username = Username.Text.Trim();
            string password = Password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.");
                return;
            }

            if (password.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one uppercase letter.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least one number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                MessageBox.Show("Password must contain at least one special character (e.g., !, @, #, $).", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string hashedPassword = HashPassword(password);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT Aaccount_type FROM Accounts WHERE Ausername = @username AND Apassword = @password";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);
                        object result = await cmd.ExecuteScalarAsync();

                        if (result != null)
                        {
                            string role = result.ToString();
                            MessageBox.Show("Login successful!");
                            this.Hide();

                            if (role == "Admin") { new AdminForm().Show(); }
                            else if (role == "Cashier") { new Cashier().Show(); }
                            else if (role == "Inventory User") { new InventoryUser(role).Show(); }
                            else
                            {
                                MessageBox.Show("Unknown user role. Access denied.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                this.Show();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to the database: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- START: ADDED FORGOT PASSWORD LOGIC ---

        #region View Management

        private void ShowLoginView(bool show)
        {
            labelUsername.Visible = show;
            txtPassword.Visible = show;
            Username.Visible = show;
            Password.Visible = show;
            btnlogin.Visible = show; // Login button
            linkLabel2.Visible = show; // Signup link
                                       // Assuming original forgot password link is named 'linkForgotPassword'
                                       // and you have labels for username/password. Adjust names as needed.
                                       // labelUsername.Visible = show; 
                                       // labelPassword.Visible = show;
            labelSignupPrompt.Visible = show;
            labelSignupPrompt.Visible = show;
            linkForgotPassword.Visible = show;

            // Hide all password reset controls
            labelEmail.Visible = !show;
            txtEmail.Visible = !show;
            btnSendCode.Visible = !show;
            labelCode.Visible = !show;
            txtCode.Visible = !show;
            labelNewPassword.Visible = !show;
            txtNewPassword.Visible = !show;
            btnResetPassword.Visible = !show;
            linkBackToLogin.Visible = !show;
            // Also hide the new labels
            // labelEmail.Visible = !show;
            // labelCode.Visible = !show;
            // labelNewPassword.Visible = !show;
        }

        private void ShowRequestCodeView()
        {
            ShowLoginView(false);
            txtEmail.Visible = true;
            btnSendCode.Visible = true;
            linkBackToLogin.Visible = true;
        }

        private void ShowConfirmResetView()
        {
            ShowLoginView(false);
            labelEmail.Visible = true;
            txtEmail.ReadOnly = true;
            labelCode.Visible = true;
            txtCode.Visible = true;
            labelNewPassword.Visible = true;
            txtNewPassword.Visible = true;
            btnResetPassword.Visible = true;
            linkBackToLogin.Visible = true;
        }

        #endregion

        private void linkForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ShowRequestCodeView();
        }

        private void linkBackToLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            ShowLoginView(true);
        }

        private void btnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email)) { MessageBox.Show("Please enter your email address."); return; }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Accounts WHERE Email = @Email";
                    using (var checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", email);
                        if ((int)checkCmd.ExecuteScalar() == 0) { MessageBox.Show("No account found with that email address."); return; }
                    }

                    string resetCode = new Random().Next(100000, 999999).ToString();
                    DateTime expiryTime = DateTime.Now.AddMinutes(10);

                    string updateQuery = "UPDATE Accounts SET ResetCode = @Code, ResetCodeExpiry = @Expiry WHERE Email = @Email";
                    using (var updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@Code", resetCode);
                        updateCmd.Parameters.AddWithValue("@Expiry", expiryTime);
                        updateCmd.Parameters.AddWithValue("@Email", email);
                        updateCmd.ExecuteNonQuery();
                    }

                    // --- START: LOGIC FIX ---
                    // Now we check if the email was sent before proceeding.
                    bool emailWasSent = SendResetEmail(email, resetCode);

                    if (emailWasSent)
                    {
                        MessageBox.Show("A password reset code has been sent to your email address.", "Email Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ShowConfirmResetView();
                    }
                    // If emailWasSent is false, the error is already shown, and we do nothing else.
                    // --- END: LOGIC FIX ---
                }
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }
        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string code = txtCode.Text.Trim();
            string newPassword = txtNewPassword.Text;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(newPassword)) { MessageBox.Show("Please fill in the code and a new password."); return; }
            if (newPassword.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!newPassword.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one uppercase letter.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!newPassword.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least one number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!newPassword.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                MessageBox.Show("Password must contain at least one special character (e.g., !, @, #, $).", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string selectQuery = "SELECT ResetCode, ResetCodeExpiry FROM Accounts WHERE Email = @Email";
                    string dbCode = null;
                    DateTime? dbExpiry = null;

                    using (var selectCmd = new SqlCommand(selectQuery, connection))
                    {
                        selectCmd.Parameters.AddWithValue("@Email", email);
                        using (var reader = selectCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                dbCode = reader["ResetCode"]?.ToString();
                                if (reader["ResetCodeExpiry"] != DBNull.Value) dbExpiry = Convert.ToDateTime(reader["ResetCodeExpiry"]);
                            }
                        }
                    }

                    if (dbCode != code) { MessageBox.Show("The reset code is incorrect."); return; }
                    if (dbExpiry == null || DateTime.Now > dbExpiry) { MessageBox.Show("The reset code has expired."); ShowRequestCodeView(); return; }

                    string newHashedPassword = HashPassword(newPassword);
                    string updateQuery = "UPDATE Accounts SET Apassword = @Password, ResetCode = NULL, ResetCodeExpiry = NULL WHERE Email = @Email";
                    using (var updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.AddWithValue("@Password", newHashedPassword);
                        updateCmd.Parameters.AddWithValue("@Email", email);
                        updateCmd.ExecuteNonQuery();

                        MessageBox.Show("Your password has been reset successfully!");
                        ShowLoginView(true);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Database error: " + ex.Message); }
        }
        private bool SendResetEmail(string recipientEmail, string resetCode)
        {
            try
            {
                
                string fromMail = "janssenkerk@gmail.com";
                string fromPassword = "eneoifixvblyvhru"; 

                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromMail);
                message.Subject = "GoodWheel - Password Reset Code";
                message.To.Add(new MailAddress(recipientEmail));
                message.Body = $"<html><body><h1>Password Reset</h1><p>Your password reset code is: <strong>{resetCode}</strong></p><p>This code will expire in 10 minutes.</p></body></html>";
                message.IsBodyHtml = true;

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(fromMail, fromPassword),
                    EnableSsl = true,
                };

                smtpClient.Send(message);
                return true; // Success!
            }
            catch (Exception ex)
            {
                // This will show us the REAL reason the email is failing.
                MessageBox.Show("The email failed to send. Here is the detailed error: \n\n" + ex.ToString());
                return false; // Failure!
            }
        }

        // --- END: ADDED FORGOT PASSWORD LOGIC ---


        // Your original empty event handlers are untouched
        private void label2_Click(object sender, EventArgs e) { }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        private void Password_TextChanged(object sender, EventArgs e) { }
        private void Username_TextChanged(object sender, EventArgs e) { }
        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }
        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { }

        private void linkBackToLogin_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}