using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic; // Required for the InputBox
using System;
using System.Data;
using System.Windows.Forms;

#nullable disable

namespace GoodWheel
{
    // This can be a UserControl or a Form
    public partial class ServiceManagementView : UserControl
    {
        private static string connectionString = "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        public ServiceManagementView()
        {
            InitializeComponent();
        }

        private void ServiceManagementView_Load(object sender, EventArgs e)
        {
            LoadServicesData();
        }

        // --- READ Operation ---
        // Loads all services from the database into the DataGridView
        private void LoadServicesData()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    const string query = "SELECT ServiceID, ServiceName, Price FROM Services ORDER BY ServiceName";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvServices.DataSource = dt;

                    // Customize the grid columns
                    if (dgvServices.Columns.Count > 0)
                    {
                        dgvServices.Columns["ServiceID"].Visible = false;
                        dgvServices.Columns["ServiceName"].HeaderText = "Service Name";
                        dgvServices.Columns["Price"].DefaultCellStyle.Format = "N2";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading services: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- CREATE Operation ---
        // Runs when the "Add Service" button is clicked
        private void btnAddService_Click(object sender, EventArgs e)
        {
            string serviceName = Interaction.InputBox("Enter the new service name:", "Add New Service", "");
            if (string.IsNullOrWhiteSpace(serviceName)) return;

            string priceStr = Interaction.InputBox($"Enter the price for {serviceName}:", "Add New Service", "0.00");
            if (!decimal.TryParse(priceStr, out decimal price) || price < 0)
            {
                MessageBox.Show("Invalid price entered.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    const string query = "INSERT INTO Services (ServiceName, Price) VALUES (@ServiceName, @Price)";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ServiceName", serviceName);
                        command.Parameters.AddWithValue("@Price", price);
                        command.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Service added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadServicesData(); // Refresh the grid
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding service: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- DELETE Operation ---
        // Runs when the "Remove Service" button is clicked
        private void btnRemoveService_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a service to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int serviceId = Convert.ToInt32(dgvServices.SelectedRows[0].Cells["ServiceID"].Value);
            string serviceName = dgvServices.SelectedRows[0].Cells["ServiceName"].Value.ToString();

            var confirmResult = MessageBox.Show($"Are you sure you want to delete '{serviceName}'?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    using (var connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        const string query = "DELETE FROM Services WHERE ServiceID = @ServiceID";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ServiceID", serviceId);
                            command.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Service removed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadServicesData(); // Refresh the grid
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error removing service: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}