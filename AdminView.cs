using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GoodWheel
{
    public partial class AdminView : UserControl
    {
        private DataGridView dgvAccounts;
        private Label lblUsername, lblExpiryDate;
        private TextBox txtUsername;
        private DateTimePicker dtpExpiryDate;
        private Button btnUpdateStatus, btnDeactivate, btnActivate;
        private GroupBox grpAccountDetails;

        // Pagination controls
        private Panel paginationPanel;
        private Button btnPrev, btnNext;
        private Label lblPageInfo;

        private int currentPage = 1;
        private int pageSize = 8;
        private int totalRecords = 0;

        private string connectionString = "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        public AdminView()
        {
            InitializeComponent();
            InitializeHardcodedControls();
            LoadAccounts();
        }

        private void InitializeHardcodedControls()
        {
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));

            grpAccountDetails = new GroupBox()
            {
                Text = "Account Status",
                Width = 345,
                Dock = DockStyle.Left
            };

            dgvAccounts = new DataGridView()
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvAccounts.SelectionChanged += DgvAccounts_SelectionChanged;

            lblUsername = new Label() { Text = "Username:", Location = new Point(20, 40), AutoSize = true };
            lblExpiryDate = new Label() { Text = "Set Expiry Date:", Location = new Point(20, 75), AutoSize = true };
            txtUsername = new TextBox() { Location = new Point(130, 40), Size = new Size(180, 23), ReadOnly = true };
            dtpExpiryDate = new DateTimePicker() { Location = new Point(130, 75), Size = new Size(180, 23), Format = DateTimePickerFormat.Short };
            btnUpdateStatus = new Button() { Text = "Update Status", Location = new Point(130, 120), Size = new Size(180, 35) };
            btnDeactivate = new Button() { Text = "Deactivate", Location = new Point(25, 170), Size = new Size(135, 35), BackColor = Color.IndianRed, ForeColor = Color.White };
            btnActivate = new Button() { Text = "Activate", Location = new Point(175, 170), Size = new Size(135, 35), BackColor = Color.SeaGreen, ForeColor = Color.White };

            btnUpdateStatus.Click += BtnUpdateStatus_Click;
            btnDeactivate.Click += BtnDeactivate_Click;
            btnActivate.Click += BtnActivate_Click;

            grpAccountDetails.Controls.Add(lblUsername);
            grpAccountDetails.Controls.Add(txtUsername);
            grpAccountDetails.Controls.Add(lblExpiryDate);
            grpAccountDetails.Controls.Add(dtpExpiryDate);
            grpAccountDetails.Controls.Add(btnUpdateStatus);
            grpAccountDetails.Controls.Add(btnDeactivate);
            grpAccountDetails.Controls.Add(btnActivate);

            // Pagination controls panel
            paginationPanel = new Panel()
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.WhiteSmoke
            };

            btnPrev = new Button()
            {
                Text = "<<",
                Width = 40,
                Height = 25,
                Location = new Point(450, 8)
            };
            btnPrev.Click += BtnPrev_Click;

            lblPageInfo = new Label()
            {
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(500, 12)
            };

            btnNext = new Button()
            {
                Text = ">>",
                Width = 40,
                Height = 25,
                Location = new Point(560, 8)
            };
            btnNext.Click += BtnNext_Click;

            paginationPanel.Controls.Add(btnPrev);
            paginationPanel.Controls.Add(lblPageInfo);
            paginationPanel.Controls.Add(btnNext);

            this.Controls.Add(dgvAccounts);
            this.Controls.Add(paginationPanel);
            this.Controls.Add(grpAccountDetails);
        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            DateTime pastDate = DateTime.Now.AddDays(-1);
            UpdateAccountExpiryDate(pastDate);
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            DateTime futureDate = DateTime.Now.AddYears(1);
            UpdateAccountExpiryDate(futureDate);
        }

        private void BtnUpdateStatus_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dtpExpiryDate.Value;
            UpdateAccountExpiryDate(selectedDate);
        }

        private void UpdateAccountExpiryDate(DateTime newExpiryDate)
        {
            if (dgvAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an account from the list first.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int accountId = Convert.ToInt32(dgvAccounts.SelectedRows[0].Cells["AID"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE Accounts SET ExpiryDate = @ExpiryDate WHERE AID = @AID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ExpiryDate", newExpiryDate);
                    cmd.Parameters.AddWithValue("@AID", accountId);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Account status updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating account: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                LoadAccounts();
            }
        }

        private void LoadAccounts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM Accounts WHERE Aaccount_type != 'Admin'", conn);
                    totalRecords = (int)countCmd.ExecuteScalar();

                    int startIndex = (currentPage - 1) * pageSize;

                    string query = @"
                        SELECT AID, Ausername, Aaccount_type, ExpiryDate
                        FROM Accounts
                        WHERE Aaccount_type != 'Admin'
                        ORDER BY AID
                        OFFSET @Start ROWS
                        FETCH NEXT @PageSize ROWS ONLY";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@Start", startIndex);
                    da.SelectCommand.Parameters.AddWithValue("@PageSize", pageSize);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAccounts.DataSource = dt;

                    UpdatePaginationLabel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accounts: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePaginationLabel()
        {
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            lblPageInfo.Text = $"Page {currentPage} of {totalPages}";
            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void BtnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadAccounts();
            }
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadAccounts();
            }
        }

        private void DgvAccounts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvAccounts.SelectedRows[0];
                txtUsername.Text = selectedRow.Cells["Ausername"].Value.ToString();

                if (selectedRow.Cells["ExpiryDate"].Value != DBNull.Value)
                {
                    dtpExpiryDate.Value = Convert.ToDateTime(selectedRow.Cells["ExpiryDate"].Value);
                }
            }
            else
            {
                txtUsername.Clear();
                dtpExpiryDate.Value = DateTime.Now;
            }
        }
    }
}
