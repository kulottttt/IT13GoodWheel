using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Diagnostics;

namespace GoodWheel
{
    public partial class ReportView : UserControl
    {
        private static string connectionString =
            "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        private int currentPage = 1;
        private int pageSize = 10;
        private DataTable allData;

        public ReportView()
        {
            InitializeComponent();
            LoadSalesReport();
        }

        private void LoadSalesReport()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            s.SID AS [Sale ID], 
                            s.Sdate AS [Date],
                            d.ItemName AS [Item],
                            d.Quantity,
                            d.Price,
                            (d.Quantity * d.Price) AS [Total]
                        FROM Sales s
                        INNER JOIN SaleDetails d ON s.SID = d.SID
                        ORDER BY s.Sdate DESC;";

                    using (var adapter = new SqlDataAdapter(query, connection))
                    {
                        allData = new DataTable();
                        adapter.Fill(allData);
                        DisplayPage(currentPage);
                        CalculateAndDisplayTotal(allData);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales report: " + ex.Message);
            }
        }

        private void DisplayPage(int pageNumber)
        {
            if (allData == null || allData.Rows.Count == 0)
                return;

            int startIndex = (pageNumber - 1) * pageSize;
            int endIndex = Math.Min(startIndex + pageSize, allData.Rows.Count);

            DataTable pageTable = allData.Clone();

            for (int i = startIndex; i < endIndex; i++)
            {
                pageTable.ImportRow(allData.Rows[i]);
            }

            dgvSalesReport.DataSource = pageTable;
            lblPageInfo.Text = $"Page {currentPage} of {Math.Ceiling((double)allData.Rows.Count / pageSize)}";
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayPage(currentPage);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int maxPage = (int)Math.Ceiling((double)allData.Rows.Count / pageSize);
            if (currentPage < maxPage)
            {
                currentPage++;
                DisplayPage(currentPage);
            }
        }

        private void CalculateAndDisplayTotal(DataTable dt)
        {
            if (dt.Rows.Count == 0)
            {
                lblGrandTotalValue.Text = "₱0.00";
                return;
            }

            decimal grandTotal = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Total"] != DBNull.Value)
                {
                    grandTotal += Convert.ToDecimal(row["Total"]);
                }
            }

            lblGrandTotalValue.Text = grandTotal.ToString("C");
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF file (*.pdf)|*.pdf";
            saveFileDialog.Title = "Save Sales Report";
            saveFileDialog.FileName = $"GoodWheel_SalesReport_{DateTime.Now:yyyy-MM-dd}.pdf";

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
                            page.DefaultTextStyle(style => style.FontSize(10));

                            // ===== HEADER =====
                            page.Header().AlignCenter().Text("Goodwheel Sales Report")
                                .Bold().FontSize(22).FontColor("#8B3232");

                            // ===== CONTENT =====
                            page.Content().Column(column =>
                            {
                                column.Spacing(5);

                                // === TABLE ===
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                    });

                                    // === HEADER ROW ===
                                    table.Header(header =>
                                    {
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Sale ID").Bold();
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Date").Bold();
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Item").Bold();
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Qty").Bold();
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Price").Bold();
                                        header.Cell().BorderBottom(1).BorderColor("#8B3232").Text("Total").Bold();
                                    });

                                    // === DATA ROWS ===
                                    foreach (DataGridViewRow row in dgvSalesReport.Rows)
                                    {
                                        if (row.IsNewRow) continue;

                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(row.Cells["Sale ID"].Value?.ToString());
                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(Convert.ToDateTime(row.Cells["Date"].Value).ToString("yyyy-MM-dd"));
                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(row.Cells["Item"].Value?.ToString());
                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(row.Cells["Quantity"].Value?.ToString());
                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(Convert.ToDecimal(row.Cells["Price"].Value).ToString("N2"));
                                        table.Cell().BorderBottom(0.5f).BorderColor("#CCCCCC").Text(Convert.ToDecimal(row.Cells["Total"].Value).ToString("N2"));
                                    }
                                });

                                // === GRAND TOTAL ===
                                column.Item().AlignRight().PaddingTop(15).Text($"Grand Total: {lblGrandTotalValue.Text}")
                                    .Bold().FontSize(14).FontColor("#8B3232");
                            });

                            // ===== FOOTER =====
                            page.Footer().AlignCenter().Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                        });
                    })
                    .GeneratePdf(filePath);

                    MessageBox.Show("Report saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred while creating the PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
