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
using System.Configuration; // Add this
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Diagnostics;

#nullable disable

namespace GoodWheel
{
    public partial class TransactionView : UserControl
    {
        // UPDATED: Reads the connection string from App.config
        private static string connectionString = ConfigurationManager.ConnectionStrings["GoodwheelDB"].ConnectionString;

        public TransactionView()
        {
            InitializeComponent();
        }

        private void TransactionView_Load(object sender, EventArgs e)
        {
            dtpEndDate.Value = DateTime.Now;
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            LoadAllTransactions();
            pnlDetails.Visible = false;
        }

        private void LoadAllTransactions()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    const string query = "SELECT TID, Tdate, Ttotal FROM [Transaction] ORDER BY Tdate DESC;";
                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTransactions.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvTransactions_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count > 0)
            {
                string selectedTID = dgvTransactions.SelectedRows[0].Cells["TID"].Value.ToString();
                LoadTransactionDetails(selectedTID);
                pnlDetails.Visible = true;
            }
        }

        // --- THIS IS THE ONLY METHOD THAT HAS BEEN CHANGED ---
        private void LoadTransactionDetails(string tid)
        {
            DataGridViewRow selectedRow = dgvTransactions.SelectedRows[0];
            lblDetailTID.Text = tid;
            lblDetailDate.Text = Convert.ToDateTime(selectedRow.Cells["Tdate"].Value).ToString("yyyy-MM-dd HH:mm:ss");
            lblDetailTotal.Text = Convert.ToDecimal(selectedRow.Cells["Ttotal"].Value).ToString("C", System.Globalization.CultureInfo.GetCultureInfo("en-PH"));

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    const string query = @"
                        SELECT 
                            COALESCE(w.Brand + ' ' + w.Model, serv.ServiceName, d.ItemName) AS [Item],
                            d.Quantity, 
                            d.Price, 
                            (d.Quantity * d.Price) AS [LineTotal]
                        FROM SaleDetails d
                        INNER JOIN Sales s ON d.SID = s.SID
                        LEFT JOIN Wheels w ON d.WheelID = w.WheelID
                        LEFT JOIN Services serv ON d.ServiceID = serv.ServiceID
                        WHERE s.TID = @SelectedTID;";

                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@SelectedTID", tid);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTransactionDetails.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction details: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var queryBuilder = new StringBuilder("SELECT TID, Tdate, Ttotal FROM [Transaction] WHERE 1=1");
                    var parameters = new List<SqlParameter>();

                    if (!string.IsNullOrWhiteSpace(txtSearchTID.Text))
                    {
                        queryBuilder.Append(" AND TID = @TID");
                        parameters.Add(new SqlParameter("@TID", txtSearchTID.Text));
                    }

                    queryBuilder.Append(" AND Tdate BETWEEN @StartDate AND @EndDate");
                    parameters.Add(new SqlParameter("@StartDate", dtpStartDate.Value.Date));
                    parameters.Add(new SqlParameter("@EndDate", dtpEndDate.Value.Date.AddDays(1).AddTicks(-1)));

                    queryBuilder.Append(" ORDER BY Tdate DESC;");

                    using (var adapter = new SqlDataAdapter(queryBuilder.ToString(), connection))
                    {
                        adapter.SelectCommand.Parameters.AddRange(parameters.ToArray());
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvTransactions.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error filtering transactions: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            var confirmReset = MessageBox.Show("Reset filters and hide details?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmReset != DialogResult.Yes) return;

            txtSearchTID.Clear();
            dtpEndDate.Value = DateTime.Now;
            dtpStartDate.Value = DateTime.Now.AddMonths(-1);
            LoadAllTransactions();
            pnlDetails.Visible = false;
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (dgvTransactionDetails.Rows.Count == 0)
            {
                MessageBox.Show("No items to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show("Show receipt preview?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            StringBuilder sb = new StringBuilder();

            Func<string, string> Center = s =>
            {
                int width = 40;
                if (s.Length >= width) return s.Substring(0, width);
                int left = (width - s.Length) / 2;
                return new string(' ', left) + s;
            };

            // HEADER
            sb.AppendLine(Center("GOODWHEEL"));
            sb.AppendLine(Center("Matina Aplaya, Davao City"));
            sb.AppendLine(Center("Tel. No.: (+63) 956 798 8840"));
            sb.AppendLine(new string('=', 40));

            string tid = string.IsNullOrWhiteSpace(lblDetailTID.Text) ? "N/A" : lblDetailTID.Text;
            string date = string.IsNullOrWhiteSpace(lblDetailDate.Text) ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") : lblDetailDate.Text;
            string totalText = string.IsNullOrWhiteSpace(lblDetailTotal.Text) ? "₱0.00" : lblDetailTotal.Text;

            sb.AppendLine($"Transaction ID : {tid}");
            sb.AppendLine($"Date           : {date}");
            sb.AppendLine(new string('-', 40));
            sb.AppendLine($"{"Item",-17}{"Qty",5}{"Price",9}{"Total",9}");
            sb.AppendLine(new string('-', 40));

            foreach (DataGridViewRow row in dgvTransactionDetails.Rows)
            {
                if (row.IsNewRow) continue;

                string item = row.Cells["Item"].Value?.ToString() ?? "N/A";
                int qty = Convert.ToInt32(row.Cells["Quantity"].Value ?? 0);
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value ?? 0);
                decimal total = Convert.ToDecimal(row.Cells["LineTotal"].Value ?? 0);

                if (item.Length > 17)
                    item = item.Substring(0, 17);

                sb.AppendLine($"{item,-17}{qty,5}{price,9:N2}{total,9:N2}");
            }

            sb.AppendLine(new string('-', 40));
            sb.AppendLine($"{"TOTAL:",-10}{totalText.PadLeft(30)}");
            sb.AppendLine(new string('=', 40));
            sb.AppendLine();
            sb.AppendLine(Center("Thank you for your purchase!"));
            sb.AppendLine(Center("Please come again soon!"));
            sb.AppendLine(new string('=', 40));
            sb.AppendLine($"Printed: {DateTime.Now:yyyy-MM-dd HH:mm}");

            // Receipt Preview Form (Clean Dialog Style)
            Form preview = new Form()
            {
                Text = "Transaction Receipt",
                StartPosition = FormStartPosition.CenterParent,
                BackColor = System.Drawing.Color.White,
                Size = new System.Drawing.Size(475, 549),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MinimizeBox = false,
                MaximizeBox = false
            };

            PictureBox icon = new PictureBox()
            {
                Image = SystemIcons.Information.ToBitmap(),
                Size = new System.Drawing.Size(48, 48),
                Location = new Point(20, 20)
            };

            Label lblTitle = new Label()
            {
                Text = "GOODWHEEL",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(80, 22),
                AutoSize = true
            };

            Label lblSubtitle = new Label()
            {
                Text = "Matina Aplaya, Davao City\nTel. No.: (+63) 956 798 8840",
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Location = new Point(80, 48),
                AutoSize = true
            };

            TextBox txtReceipt = new TextBox()
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10, FontStyle.Regular),
                BorderStyle = BorderStyle.None,
                BackColor = System.Drawing.Color.White,
                Location = new Point(20, 100),
                Size = new System.Drawing.Size(420, 370),
                Text = sb.ToString()
            };

            Button ok = new Button()
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                Size = new System.Drawing.Size(100, 32),
                Location = new Point(preview.ClientSize.Width - 120, preview.ClientSize.Height - 60),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            preview.Controls.Add(icon);
            preview.Controls.Add(lblTitle);
            preview.Controls.Add(lblSubtitle);
            preview.Controls.Add(txtReceipt);
            preview.Controls.Add(ok);
            preview.AcceptButton = ok;
            preview.ShowDialog(this);
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a transaction to export.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvTransactions.SelectedRows[0];
            string transactionID = selectedRow.Cells["TID"].Value?.ToString() ?? "N/A";
            string date = selectedRow.Cells["Tdate"].Value?.ToString() ?? "N/A";
            string total = selectedRow.Cells["Ttotal"].Value?.ToString() ?? "₱0.00";

            QuestPDF.Settings.License = LicenseType.Community;

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf";
            saveFileDialog.Title = "Save Transaction Report";
            saveFileDialog.FileName = $"GoodWheel_Transaction_{transactionID}.pdf";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                try
                {
                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Margin(40);
                            page.DefaultTextStyle(x => x.FontSize(11));

                            page.Header()
                                .AlignCenter()
                                .Column(header =>
                                {
                                    header.Item().Text("Goodwheel Sales Receipt")
                                        .SemiBold().FontSize(20).FontColor("#8B3232");
                                    header.Item().Text("Matina Aplaya, Davao City").FontSize(10);
                                    header.Item().Text("Tel. No.: (+63) 956 798 8840").FontSize(10);
                                    header.Item().PaddingTop(5).LineHorizontal(1);
                                });

                            page.Content().Column(column =>
                            {
                                column.Spacing(10);

                                column.Item().Text($"Transaction ID: {transactionID}").SemiBold();
                                column.Item().Text($"Date: {date}");
                                column.Item().Text($"Total Amount: ₱{total}");

                                column.Item().PaddingVertical(10).LineHorizontal(0.5f);

                                column.Item().PaddingTop(10).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(5);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Text("Item").SemiBold();
                                        header.Cell().Text("Quantity").SemiBold();
                                        header.Cell().Text("Price").SemiBold();
                                        header.Cell().Text("Line Total").SemiBold();
                                    });

                                    foreach (DataGridViewRow itemRow in dgvTransactionDetails.Rows)
                                    {
                                        if (itemRow.IsNewRow) continue;

                                        string item = itemRow.Cells["Item"].Value?.ToString() ?? "";
                                        string qty = itemRow.Cells["Quantity"].Value?.ToString() ?? "0";
                                        string price = itemRow.Cells["Price"].Value?.ToString() ?? "0.00";
                                        string lineTotal = itemRow.Cells["LineTotal"].Value?.ToString() ?? "0.00";

                                        table.Cell().Text(item);
                                        table.Cell().Text(qty);
                                        table.Cell().Text($"₱{price}");
                                        table.Cell().Text($"₱{lineTotal}");
                                    }
                                });

                                column.Item().PaddingVertical(10).LineHorizontal(0.5f);
                                column.Item().AlignRight().Text($"Total Amount: ₱{total}").SemiBold().FontSize(13);
                            });

                            page.Footer().AlignCenter().Text(x =>
                            {
                                x.Span("Thank you for your purchase! ").FontSize(10);
                                x.Span($"Printed on {DateTime.Now:yyyy-MM-dd HH:mm}");
                            });
                        });
                    }).GeneratePdf(filePath);

                    MessageBox.Show("Transaction report printed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while creating the PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblDetailTotalLabel_Click(object sender, EventArgs e) { }
        private void dgvTransactionDetails_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dgvTransactions_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
