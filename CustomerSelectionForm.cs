using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
// --- ADDED ---
using System.Net;
using System.Net.Mail;

namespace GoodWheel
{
    public partial class CustomerSelectionForm : Form
    {
        private static string connectionString = "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";
        private List<Customer> customers = new List<Customer>();

        public int SelectedCustomerId { get; private set; } = -1;

        public CustomerSelectionForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            customers.Clear();
            cboExistingCustomers.Items.Clear();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    const string query = "SELECT CID, fn, ln, mn, Email FROM Customer ORDER BY ln, fn";
                    using (var command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var customer = new Customer
                                {
                                    CID = Convert.ToInt32(reader["CID"]),
                                    FirstName = reader["fn"].ToString(),
                                    LastName = reader["ln"].ToString(),
                                    MiddleName = reader["mn"].ToString(),
                                    Email = reader["Email"].ToString()
                                };
                                customers.Add(customer);
                                cboExistingCustomers.Items.Add(customer);
                            }
                        }
                    }
                }
                cboExistingCustomers.DisplayMember = "FullName";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            if (cboExistingCustomers.SelectedItem is Customer selectedCustomer)
            {
                var confirm = MessageBox.Show($"Select '{selectedCustomer.FullName}' as customer?", "Confirm Selection", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                SelectedCustomerId = selectedCustomer.CID;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Please select a customer from the list.", "Selection Required");
            }
        }

        private void btnCreateAndSelect_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First Name and Last Name are required to create a new customer.", "Input Required");
                return;
            }

            var confirmCreate = MessageBox.Show("Create new customer and select?", "Confirm Create", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmCreate != DialogResult.Yes) return;

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    const string query = "INSERT INTO Customer (fn, ln, mn, Email) VALUES (@fn, @ln, @mn, @Email); SELECT SCOPE_IDENTITY();";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        command.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        command.Parameters.AddWithValue("@mn", txtMiddleName.Text.Trim());
                        command.Parameters.AddWithValue("@Email", txtCustomerEmail.Text.Trim());

                        connection.Open();
                        SelectedCustomerId = Convert.ToInt32(command.ExecuteScalar());
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating new customer: " + ex.Message);
            }
        }

        private void btnContinueAsGuest_Click(object sender, EventArgs e)
        {
            var confirmGuest = MessageBox.Show("Continue as guest?", "Confirm Guest Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmGuest != DialogResult.Yes) return;

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // --- ADDED EMAIL SENDING METHOD ---
        public void SendFeedbackEmail(string customerEmail, string customerName)
        {
            try
            {
                string fromMail = "janssenkerk@gmail.com"; // Your App's Gmail
                string fromPassword = "eneoifixvblyvhru"; // Your App Password

                MailMessage message = new MailMessage();
                message.From = new MailAddress(fromMail);
                message.Subject = "Thank You from GoodWheel!";
                message.To.Add(new MailAddress(customerEmail));
                message.Body = $"<html><body><h2>We'd Love Your Feedback!</h2><p>Dear {customerName},</p><p>Thank you for choosing GoodWheel. We value your business and would love to hear your feedback on our services.</p><p>Sincerely,<br>The GoodWheel Team</p></body></html>";
                message.IsBodyHtml = true;

                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(fromMail, fromPassword),
                    EnableSsl = true,
                };

                smtpClient.Send(message);
                MessageBox.Show($"Feedback request sent to {customerName}.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not send feedback email. Error: " + ex.Message);
            }
        }
    }

    public class Customer
    {
        public int CID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string FullName => $"{LastName}, {FirstName} {MiddleName}".Trim();
    }
}