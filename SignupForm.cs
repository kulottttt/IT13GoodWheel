using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq; 
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GoodWheel
{
    public partial class SignupForm : Form
    {
        public SignupForm()
        {
            InitializeComponent();
            this.signup.Click += new EventHandler(this.signup_Click);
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

        private void signup_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // --- 1. GET EMAIL FROM THE FORM ---
            // (Assuming your email textbox is named 'txtEmail')
            string email = txtEmail.Text.Trim();

            string accountType = cmbRole.SelectedItem?.ToString() ?? "Cashier";

            // --- 2. UPDATE VALIDATION TO INCLUDE EMAIL ---
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please fill out all the required fields.");
                return;
            }

         
            if (password.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(char.IsUpper))
            {
                MessageBox.Show("Password must contain at least one uppercase letter.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least one number.", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                MessageBox.Show("Password must contain at least one special character (e.g., !, @, #, $).", "Invalid Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // --- END of Password Code ---

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match. Please try again.");
                return;
            }

            string hashedPassword = HashPassword(password);

            try
            {
                using (SqlConnection con = new SqlConnection(
                    "data source=LAPTOP-ID35CV4O\\SQLEXPRESS01; database=GoodwheelDB; integrated security=True;TrustServerCertificate=True"))
                {
                    con.Open();

                    // --- 3. CHECK FOR EXISTING USERNAME OR EMAIL ---
                    string checkQuery = "SELECT COUNT(*) FROM Accounts WHERE Ausername = @username OR Email = @email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        checkCmd.Parameters.AddWithValue("@email", email); // Add email to the check
                        int userExists = (int)checkCmd.ExecuteScalar();

                        if (userExists > 0)
                        {
                            MessageBox.Show("Username or Email already exists. Please choose another.");
                            return;
                        }
                    }

                    // --- 4. UPDATE SQL QUERY TO INSERT THE EMAIL ---
                    string insertQuery =
                        "INSERT INTO Accounts (Ausername, Apassword, Aaccount_type, Adate, Acreated_by, Email) " +
                        "VALUES (@username, @password, @Aaccount_type, @date, @created_by, @email)";

                    using (SqlCommand command = new SqlCommand(insertQuery, con))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", hashedPassword);
                        command.Parameters.AddWithValue("@Aaccount_type", accountType);
                        command.Parameters.AddWithValue("@date", DateTime.Now);
                        command.Parameters.AddWithValue("@created_by", "User");
                        command.Parameters.AddWithValue("@email", email); // Add the email parameter

                        int result = command.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Sign Up Successful!");
                            txtUsername.Clear();
                            txtPassword.Clear();
                            txtConfirmPassword.Clear();
                            txtEmail.Clear(); // Clear the email box too
                        }
                        else
                        {
                            MessageBox.Show("Sign Up Failed. Please try again.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("A database error occurred: " + ex.Message);
            }
        }

       

        private void login_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Landing loginForm = new Landing();
            loginForm.Show();
            this.Hide();
        }

        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void confirmpassword_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void SignupForm_Load(object sender, EventArgs e) { }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}