using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using System.Data;
using System.ComponentModel;

#nullable disable

namespace GoodWheel
{
    public partial class InventoryUser : Form
    {
        #region Fields and Class Variables

        private string currentRole;
        private List<WheelItem> inventory = new List<WheelItem>();
        private static string connectionString = "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        private Label totalValueLabel;
        private Label statusLabel;

        private bool isViewingStockOut = false;

        // Programmatic buttons
        private Button btnDashboard = new Button();
        private Button btnStockOut = new Button();

        #endregion

        #region Constructor and Form Load

        public InventoryUser(string role)
        {
            InitializeComponent();
            currentRole = role;
            OrganizeModernLayout();
            this.Load += new System.EventHandler(this.InventoryUser_Load);
        }

        private void InventoryUser_Load(object sender, EventArgs e)
        {
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.AutoGenerateColumns = false;

            if (dgvInventory.Columns.Count == 0)
            {
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "WheelID", HeaderText = "Wheel ID", DataPropertyName = "WheelID", Width = 120 });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Brand", HeaderText = "Brand", DataPropertyName = "Brand", Width = 200 });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Model", HeaderText = "Model", DataPropertyName = "Model", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", DataPropertyName = "Stock", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", DataPropertyName = "Price", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight } });
            }

            // Load inventory into memory and display
            LoadInventoryData();
            RefreshInventoryDisplay();

            // Wire events
            txtSearch.TextChanged += TxtSearch_TextChanged;
            btnStockOut.Click += BtnStockOut_Click;
            btnDashboard.Click += BtnDashboard_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnLogout.Click += btnLogout_Click;

            ApplyPermissions();
        }

        #endregion

        #region Modern UI Layout & Styling

        private void OrganizeModernLayout()
        {
            // === WINDOW SETTINGS ===
            this.Text = "GoodWheel - Inventory Dashboard";
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Size = new Size(1280, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // === MAIN PANELS ===
            Panel sidebarPanel = new Panel { Dock = DockStyle.Left, Width = 230, BackColor = Color.FromArgb(45, 45, 48) };
            Panel topBarPanel = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(62, 62, 66) };
            Panel mainContentPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            Panel statusPanel = new Panel { Dock = DockStyle.Bottom, Height = 30, BackColor = Color.FromArgb(0, 122, 204) };

            // === LABELS ===
            Label titleLabel = new Label
            {
                Text = "🛞 Wheel Inventory Dashboard",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Left,
                Padding = new Padding(15, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            totalValueLabel = new Label
            {
                // --- Corrected Positioning ---
                Size = new Size(250, 40),                      // Give it a fixed size
                Anchor = AnchorStyles.Top | AnchorStyles.Right, // Pin it to the top-right corner
                Location = new Point(this.Width - 280, 10),     // Position it near the corner

                // --- Your Original Styling ---
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Padding = new Padding(0, 0, 20, 0),
                TextAlign = ContentAlignment.MiddleRight,
                Text = "Total Value: ₱0.00"
            };

            statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            // === SIDEBAR HEADER (BLUE BAR AT BOTTOM) ===
            Label sidebarHeader = new Label
            {
                Text = "INVENTORY ACTIONS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Bottom,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(0, 122, 204)
            };

            // === DATAGRID & SEARCH ===
            mainContentPanel.Controls.Add(this.dgvInventory);
            mainContentPanel.Controls.Add(this.txtSearch);
            this.dgvInventory.Dock = DockStyle.Fill;
            this.txtSearch.Dock = DockStyle.Top;
            this.txtSearch.Font = new Font("Segoe UI", 12F);
            this.txtSearch.Height = 40;

            // === SIDEBAR BUTTON STYLING ===
            StyleSidebarButton(this.btnDashboard, "🏠  Dashboard");
            StyleSidebarButton(this.btnAdd, "➕  Add New");
            StyleSidebarButton(this.btnUpdate, "🔄  Update Selected");
            StyleSidebarButton(this.btnDelete, "❌  Remove Selected");
            StyleSidebarButton(this.btnStockOut, "📦  Stock Out");
            StyleSidebarButton(this.btnLogout, "🚪  Logout");

            // === BUTTON ORDER ===
            // Dashboard on top, then Add, Update, Delete, Stock Out
            sidebarPanel.Controls.Add(this.btnLogout);
            this.btnLogout.Dock = DockStyle.Bottom;
            sidebarPanel.Controls.Add(sidebarHeader); // blue label stays at bottom

            // Add the buttons from bottom-up for correct stacking
            sidebarPanel.Controls.Add(this.btnStockOut);
            sidebarPanel.Controls.Add(this.btnDelete);
            sidebarPanel.Controls.Add(this.btnUpdate);
            sidebarPanel.Controls.Add(this.btnAdd);
            sidebarPanel.Controls.Add(this.btnDashboard);

            // === ADD TO FORM ===
            topBarPanel.Controls.Add(titleLabel);
            topBarPanel.Controls.Add(totalValueLabel);
            statusPanel.Controls.Add(statusLabel);

            this.Controls.Clear();
            this.Controls.Add(mainContentPanel);
            this.Controls.Add(topBarPanel);
            this.Controls.Add(sidebarPanel);
            this.Controls.Add(statusPanel);
        }


        private void StyleSidebarButton(Button button, string text)
        {
            if (button == null) return;
            button.Text = text;
            button.Dock = DockStyle.Top;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.FromArgb(45, 45, 48);
            button.ForeColor = Color.Gainsboro;
            button.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            button.Height = 50;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(20, 0, 0, 0);

            Color hoverColor = Color.FromArgb(62, 62, 66);
            button.MouseEnter += (s, e) => button.BackColor = hoverColor;
            button.MouseLeave += (s, e) => button.BackColor = Color.FromArgb(45, 45, 48);
        }

        #endregion

        #region Data Management

        private void LoadInventoryData()
        {
            try
            {
                inventory.Clear();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT 
                    w.WheelID, 
                    s.Sname AS Supplier, 
                    w.Brand, 
                    w.Model, 
                    w.Stock, 
                    w.Price 
                FROM 
                    Wheels w
                INNER JOIN 
                    Supplier s ON w.SID = s.SID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            inventory.Add(new WheelItem(
                                reader["WheelID"].ToString(),
                                reader["Supplier"].ToString(),
                                reader["Brand"].ToString(),
                                reader["Model"].ToString(),
                                Convert.ToInt32(reader["Stock"]),
                                Convert.ToDecimal(reader["Price"])
                            ));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory from database:\n{ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SaveInventoryData()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new SqlCommand("TRUNCATE TABLE Wheels", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    foreach (var item in inventory)
                    {
                        const string query = "INSERT INTO Wheels (WheelID, Brand, Model, Stock, Price) VALUES (@WheelID, @Brand, @Model, @Stock, @Price)";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@WheelID", item.WheelID);
                            command.Parameters.AddWithValue("@Brand", item.Brand);
                            command.Parameters.AddWithValue("@Model", item.Model);
                            command.Parameters.AddWithValue("@Stock", item.Stock);
                            command.Parameters.AddWithValue("@Price", item.Price);
                            command.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving initial data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureDatabaseSetup()
        {
            // Your DB setup logic if needed.
        }

      
        
          private void LoadSampleInventory()
        {
            // Add a sample supplier name (the 2nd argument) to each new WheelItem.
            inventory.Add(new WheelItem("W001", "Supplier A", "Alloy Wheel", "16\" Model A", 50, 3500.00m));
            inventory.Add(new WheelItem("W002", "Supplier B", "Steel Wheel", "15\" Model B", 30, 2000.00m));
            inventory.Add(new WheelItem("W003", "Supplier A", "Off-Road Wheel", "17\" Model X", 20, 4800.00m));
            inventory.Add(new WheelItem("W004", "Supplier C", "Chrome Wheel", "18\" Luxury", 15, 6500.00m));
            inventory.Add(new WheelItem("W005", "Supplier B", "Sport Wheel", "19\" Performance", 25, 5200.00m));
        }
        

        #endregion

        #region Event Handlers

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (isViewingStockOut) return;
            RefreshInventoryDisplay();
        }

        private void BtnStockOut_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string q = "SELECT StockOutID, WheelID, Brand, Model, Quantity, Price, DateOut FROM StockOut ORDER BY DateOut DESC";
                    using (SqlDataAdapter da = new SqlDataAdapter(q, con))
                    {
                        da.Fill(dt);
                    }
                }

                // Bind DataTable directly so columns match DB
                dgvInventory.DataSource = null;
                dgvInventory.AutoGenerateColumns = true;
                dgvInventory.DataSource = dt;
                // v-- ADD THIS CODE BLOCK RIGHT HERE --v
                if (dgvInventory.Columns.Contains("DateOut"))
                {
                    dgvInventory.Columns["DateOut"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                }
                // ^-- END OF ADDED CODE --^

                isViewingStockOut = true;
                statusLabel.Text = $"Displaying {dt.Rows.Count} stock out records.";

                // Update total value for stock-out records
                decimal total = 0m;
                foreach (DataRow r in dt.Rows)
                {
                    if (r["Quantity"] != DBNull.Value && r["Price"] != DBNull.Value)
                    {
                        if (int.TryParse(r["Quantity"].ToString(), out int qty) && decimal.TryParse(r["Price"].ToString(), out decimal pr))
                            total += qty * pr;
                    }
                }
                totalValueLabel.Text = $"Total Value: {total:C2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading Stock Out data: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDashboard_Click(object sender, EventArgs e)
        {
            // When switching back to dashboard (inventory), remove any DataSource binding and restore manual inventory view
            if (isViewingStockOut)
            {
                dgvInventory.DataSource = null;
                dgvInventory.AutoGenerateColumns = false;

                // Rebuild columns (same as initial)
                dgvInventory.Columns.Clear();
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "WheelID", HeaderText = "Wheel ID", DataPropertyName = "WheelID", Width = 120 });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Brand", HeaderText = "Brand", DataPropertyName = "Brand", Width = 200 });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Model", HeaderText = "Model", DataPropertyName = "Model", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Stock", HeaderText = "Stock", DataPropertyName = "Stock", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter } });
                dgvInventory.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", HeaderText = "Price", DataPropertyName = "Price", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "C2", Alignment = DataGridViewContentAlignment.MiddleRight } });

                LoadInventoryData();
                RefreshInventoryDisplay();
                isViewingStockOut = false;
            }
            else
            {
                // If already in inventory, simply refresh
                LoadInventoryData();
                RefreshInventoryDisplay();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var login = new Landing();
            login.Show();
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (AddWheelForm addForm = new AddWheelForm())
            {
                addForm.SetNextWheelId(GenerateUniqueWheelId());
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    WheelItem newWheel = addForm.NewWheel;
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();

                            // First, we get the Supplier's ID from its name
                            int supplierId = 0;
                            string getSidQuery = "SELECT SID FROM Supplier WHERE Sname = @Sname";
                            using (SqlCommand getSidCmd = new SqlCommand(getSidQuery, connection))
                            {
                                getSidCmd.Parameters.AddWithValue("@Sname", newWheel.Supplier);
                                object result = getSidCmd.ExecuteScalar();
                                if (result != null)
                                {
                                    supplierId = Convert.ToInt32(result);
                                }
                                else
                                {
                                    MessageBox.Show("Critical error: Supplier could not be found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                    return; // Stop if the supplier doesn't exist
                                }
                            }

                            // This is the SQL query that will run
                            string wheelQuery = "INSERT INTO Wheels (WheelID, SID, Brand, Model, Stock, Price) VALUES (@WheelID, @SID, @Brand, @Model, @Stock, @Price)";

                            using (SqlCommand command = new SqlCommand(wheelQuery, connection))
                            {
                                // THE CRITICAL PART: We must supply a value for every single parameter in the query above.
                                // The error happens when one of these lines is missing.
                                command.Parameters.AddWithValue("@WheelID", newWheel.WheelID);
                                command.Parameters.AddWithValue("@SID", supplierId);
                                command.Parameters.AddWithValue("@Brand", newWheel.Brand);
                                command.Parameters.AddWithValue("@Model", newWheel.Model);
                                command.Parameters.AddWithValue("@Stock", newWheel.Stock);
                                command.Parameters.AddWithValue("@Price", newWheel.Price);

                                command.ExecuteNonQuery();
                            }

                            inventory.Add(newWheel);
                            RefreshInventoryDisplay();
                            MessageBox.Show("New wheel added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to add wheel: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (isViewingStockOut)
            {
                MessageBox.Show("Switch back to Inventory view to update items.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a wheel to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedId = dgvInventory.SelectedRows[0].Cells["WheelID"].Value?.ToString();
            if (string.IsNullOrEmpty(selectedId)) { return; }

            WheelItem wheelToEdit = inventory.FirstOrDefault(w => w.WheelID == selectedId);
            if (wheelToEdit == null) return;

            using (AddWheelForm editForm = new AddWheelForm(wheelToEdit))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    WheelItem updatedWheel = editForm.NewWheel;
                    try
                    {
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {
                            connection.Open();
                            int supplierId = -1;
                            string getSidQuery = "SELECT SID FROM Supplier WHERE Sname = @Sname";
                            using (SqlCommand getSidCmd = new SqlCommand(getSidQuery, connection))
                            {
                                getSidCmd.Parameters.AddWithValue("@Sname", updatedWheel.Supplier);
                                object result = getSidCmd.ExecuteScalar();
                                if (result != null)
                                {
                                    supplierId = Convert.ToInt32(result);
                                }
                                else
                                {
                                    MessageBox.Show("Selected supplier not found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }

                            string query = "UPDATE Wheels SET SID = @SID, Brand = @Brand, Model = @Model, Stock = @Stock, Price = @Price WHERE WheelID = @WheelID";
                            using (SqlCommand command = new SqlCommand(query, connection))
                            {
                                // Ensure all parameters for the UPDATE query are supplied
                                command.Parameters.AddWithValue("@SID", supplierId);
                                command.Parameters.AddWithValue("@Brand", updatedWheel.Brand);
                                command.Parameters.AddWithValue("@Model", updatedWheel.Model);
                                command.Parameters.AddWithValue("@Stock", updatedWheel.Stock);
                                command.Parameters.AddWithValue("@Price", updatedWheel.Price);
                                command.Parameters.AddWithValue("@WheelID", updatedWheel.WheelID);
                                command.ExecuteNonQuery();
                            }
                        }

                        wheelToEdit.Supplier = updatedWheel.Supplier;
                        wheelToEdit.Brand = updatedWheel.Brand;
                        wheelToEdit.Model = updatedWheel.Model;
                        wheelToEdit.Stock = updatedWheel.Stock;
                        wheelToEdit.Price = updatedWheel.Price;

                        RefreshInventoryDisplay();
                        MessageBox.Show("Wheel updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to update wheel: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (isViewingStockOut)
            {
                MessageBox.Show("You're viewing Stock Out records. Switch back to Inventory to remove items.", "Action Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a wheel to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedId = dgvInventory.SelectedRows[0].Cells["WheelID"].Value?.ToString();
            if (string.IsNullOrEmpty(selectedId)) { return; }

            string brand = dgvInventory.SelectedRows[0].Cells["Brand"].Value?.ToString();
            string model = dgvInventory.SelectedRows[0].Cells["Model"].Value?.ToString();

            if (MessageBox.Show($"Are you sure you want to remove {brand} ({model})? This will move it to Stock Out.", "Confirm Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();

                        string logQuery = @"INSERT INTO StockOut (WheelID, Brand, Model, Quantity, Price, DateOut)
                                            SELECT WheelID, Brand, Model, Stock, Price, GETDATE()
                                            FROM Wheels WHERE WheelID = @WheelID";
                        using (SqlCommand logCmd = new SqlCommand(logQuery, connection))
                        {
                            logCmd.Parameters.AddWithValue("@WheelID", selectedId);
                            logCmd.ExecuteNonQuery();
                        }

                        string deleteQuery = "DELETE FROM Wheels WHERE WheelID = @WheelID";
                        using (SqlCommand delCmd = new SqlCommand(deleteQuery, connection))
                        {
                            delCmd.Parameters.AddWithValue("@WheelID", selectedId);
                            int rowsAffected = delCmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                inventory.RemoveAll(w => w.WheelID == selectedId);
                                RefreshInventoryDisplay();

                                // Immediately load and show StockOut records so user sees the moved item
                                DataTable dt = new DataTable();
                                using (SqlConnection con2 = new SqlConnection(connectionString))
                                {
                                    con2.Open();
                                    string q = "SELECT StockOutID, WheelID, Brand, Model, Quantity, Price, DateOut FROM StockOut ORDER BY DateOut DESC";
                                    using (SqlDataAdapter da = new SqlDataAdapter(q, con2))
                                    {
                                        da.Fill(dt);
                                    }
                                }
                                dgvInventory.DataSource = null;
                                dgvInventory.AutoGenerateColumns = true;
                                dgvInventory.DataSource = dt;

                                isViewingStockOut = true;
                                statusLabel.Text = $"Displaying {dt.Rows.Count} stock out records.";
                                decimal totalValue = 0m;
                                foreach (DataRow r in dt.Rows)
                                {
                                    if (r["Quantity"] != DBNull.Value && r["Price"] != DBNull.Value)
                                    {
                                        if (int.TryParse(r["Quantity"].ToString(), out int q) && decimal.TryParse(r["Price"].ToString(), out decimal p))
                                        {
                                            totalValue += q * p;
                                        }
                                    }
                                }
                                totalValueLabel.Text = $"Total Value: {totalValue:C2}";

                                MessageBox.Show($"Wheel {brand} ({model}) has been moved to Stock Out.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to remove wheel: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Helper Methods

        private void RefreshInventoryDisplay()
        {
            if (isViewingStockOut) return;

            string searchTerm = txtSearch.Text?.ToLower() ?? "";
            if (txtSearch.ForeColor == Color.Gray) { searchTerm = ""; }

            var filteredList = string.IsNullOrWhiteSpace(searchTerm)
                ? inventory
                : inventory.Where(item =>
                    item.WheelID.ToLower().Contains(searchTerm) ||
                    item.Brand.ToLower().Contains(searchTerm) ||
                    item.Model.ToLower().Contains(searchTerm)
                ).ToList();

            var sortedList = filteredList.OrderBy(w => w.WheelID).ToList();

            dgvInventory.SuspendLayout();
            dgvInventory.Rows.Clear();

            foreach (var item in sortedList)
            {
                dgvInventory.Rows.Add(item.WheelID, item.Brand, item.Model, item.Stock, item.Price);
            }

            dgvInventory.ResumeLayout();

            UpdateStatusInfo();
        }

        private void UpdateStatusInfo()
        {
            if (isViewingStockOut)
            {
                if (statusLabel != null)
                    statusLabel.Text = $"Displaying {dgvInventory.Rows.Count} stock out records.";
                return;
            }

            decimal totalValue = inventory.Sum(w => w.Stock * w.Price);
            int uniqueItems = inventory.Count;
            if (totalValueLabel != null)
                totalValueLabel.Text = $"Total Value: {totalValue:C2}";
            if (statusLabel != null)
                statusLabel.Text = $"Displaying {dgvInventory.Rows.Count} of {uniqueItems} total products.";
        }

        private void ApplyPermissions()
        {
            if (currentRole == "User")
            {
                if (btnAdd != null) btnAdd.Enabled = false;
                if (btnUpdate != null) btnUpdate.Enabled = false;
                if (btnDelete != null) btnDelete.Enabled = false;
            }
        }

      
        

        

        private string GenerateUniqueWheelId()
        {
            if (!inventory.Any()) return "W001";
            int maxId = inventory.Select(i => int.Parse(i.WheelID.Substring(1))).Max();
            return "W" + (maxId + 1).ToString("000");
        }

        #endregion
    }


}

