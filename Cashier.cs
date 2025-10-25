using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Drawing;
using System.Text;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Configuration; // Added for App.config
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Diagnostics;

#nullable disable

namespace GoodWheel
{
    public partial class Cashier : Form
    {
        #region Fields
        public event EventHandler OrderCompleted;

        private List<WheelItem> availableWheels = new List<WheelItem>();
        private List<SaleItem> currentSale = new List<SaleItem>();
        // UPDATED: Reads from App.config for consistency
        private static string connectionString = ConfigurationManager.ConnectionStrings["GoodWheelDB"].ConnectionString;

        #endregion

        #region Constructor and Form Load

        public Cashier()
        {
            InitializeComponent();
        }

        private void Cashier_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "🛞 GoodWheel Cashier System";
            txtTotal.Text = "0.00";

            LoadInventoryData();
            PopulateProductsComboBox();

            numQuantity.Minimum = 1;
            numQuantity.Maximum = 100;
            numQuantity.Value = 1;

            btnCheckout.Click += BtnCheckout_Click;
        }

        #endregion

        #region Event Handlers

        private void btnAddSale_Click(object sender, EventArgs e)
        {
            if (cboProducts.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a product.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WheelItem selectedWheel = availableWheels[cboProducts.SelectedIndex];
            int quantity = (int)numQuantity.Value;

            if (selectedWheel.Stock < quantity)
            {
                MessageBox.Show($"Not enough stock. Only {selectedWheel.Stock} units available.", "Insufficient Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- UPDATED PART ---
            // Create a SaleItem using the new constructor for products
            var saleItem = new SaleItem(selectedWheel, quantity);
            currentSale.Add(saleItem);

            dgvSales.Rows.Add(saleItem.WheelID, saleItem.Name, saleItem.Quantity, saleItem.Price.ToString("N2"), saleItem.Total.ToString("N2"));

            UpdateTotal();
            numQuantity.Value = 1;
        }

        private void btnRemoveSale_Click(object sender, EventArgs e)
        {
            // Check if a row is actually selected
            if (dgvSales.SelectedRows.Count > 0)
            {
                // 1. Display the confirmation message box
                DialogResult confirmation = MessageBox.Show(
                    "Are you sure you want to remove this item from the cart?", // The message text
                    "Confirm Removal",                                         // The window title
                    MessageBoxButtons.YesNo,                                   // Show Yes and No buttons
                    MessageBoxIcon.Question);                                  // Show a question mark icon

                // 2. Check if the user clicked the "Yes" button
                if (confirmation == DialogResult.Yes)
                {
                    // If yes, proceed with the original removal logic
                    int selectedIndex = dgvSales.SelectedRows[0].Index;
                    if (selectedIndex < currentSale.Count)
                    {
                        currentSale.RemoveAt(selectedIndex);
                        dgvSales.Rows.RemoveAt(selectedIndex);
                        UpdateTotal();
                    }
                }
                // If the user clicks "No", the code inside the 'if' block is skipped and nothing happens.
            }
            else
            {
                // This part remains the same: warn the user if no row is selected.
                MessageBox.Show("Please select a row to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // --- UPDATED PART ---
        // Your old "button1_Click" is now properly named and uses the new SaleItem constructor.
        // Connect this to your "Services" button in the designer.
        private void btnServices_Click(object sender, EventArgs e)
        {
            using (ServiceSelectionForm selectionForm = new ServiceSelectionForm())
            {
                if (selectionForm.ShowDialog() == DialogResult.OK)
                {
                    List<ServiceItem> servicesToAdd = selectionForm.SelectedServices;
                    foreach (var service in servicesToAdd)
                    {
                        // Create a SaleItem using the new constructor for services
                        var saleItem = new SaleItem(service);
                        currentSale.Add(saleItem);
                        dgvSales.Rows.Add("SERVICE", saleItem.Name, saleItem.Quantity, saleItem.Price.ToString("N2"), saleItem.Total.ToString("N2"));
                    }
                    UpdateTotal();
                }
            }
        }

        private void BtnCheckout_Click(object sender, EventArgs e)
        {
            if (!currentSale.Any())
            {
                MessageBox.Show("Please add items to the sale first.", "Empty Sale", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm checkout
            var proceed = MessageBox.Show("Proceed to finalize checkout?", "Confirm Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (proceed != DialogResult.Yes)
                return;

            int customerId = -1;
            using (var customerForm = new CustomerSelectionForm())
            {
                var result = customerForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    customerId = customerForm.SelectedCustomerId;
                }
                else
                {
                    var guestConfirm = MessageBox.Show("No customer selected. Continue as a guest?", "Guest Checkout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (guestConfirm == DialogResult.No)
                    {
                        return;
                    }
                    // customerId remains -1 for guests
                }
            }

            decimal totalAmount = currentSale.Sum(item => item.Total);
            int transactionId = RecordSaleInDatabase(currentSale, totalAmount, customerId);

            if (transactionId > 0)
            {
                if (UpdateInventoryInDatabase())
                {
                    // 🧾 On-screen simple receipt (restyled)
                    // 🧾 On-screen simple receipt (restyled + aligned)
                    // 🧾 On-screen simple receipt (perfectly aligned)
                    var sb = new StringBuilder();
                    sb.AppendLine("                🛞 GOODWHEEL SALES RECEIPT 🛞");
                    sb.AppendLine("       Matina Aplaya, Davao City | (+63) 956 798 8840");
                    sb.AppendLine("                janssenkerk@gmail.com");
                    sb.AppendLine(new string('=', 65));
                    sb.AppendLine();
                    sb.AppendLine($"Transaction ID : {transactionId}");
                    sb.AppendLine($"Date           : {DateTime.Now:MMMM dd, yyyy hh:mm tt}");
                    sb.AppendLine(new string('-', 65));
                    sb.AppendLine($"{"Item",-32} {"Qty",5} {"Price",13} {"Total",13}");
                    sb.AppendLine(new string('-', 65));

                    foreach (var item in currentSale)
                    {
                        string name = item.Name.Length > 32 ? item.Name.Substring(0, 32) : item.Name;
                        sb.AppendLine($"{name,-32} {item.Quantity,5} {item.Price,13:N2} {item.Total,13:N2}");
                    }

                    sb.AppendLine(new string('-', 65));
                    decimal vat = totalAmount * 0.12m;
                    sb.AppendLine($"{"Subtotal:",-50}{(totalAmount - vat),15:N2}");
                    sb.AppendLine($"{"VAT (12%):",-50}{vat,15:N2}");
                    sb.AppendLine($"{"GRAND TOTAL:",-50}{totalAmount,15:N2}");
                    sb.AppendLine(new string('=', 65));
                    sb.AppendLine();
                    sb.AppendLine("           Thank you for your purchase!");
                    sb.AppendLine("            Please come again soon! 😊");

                    MessageBox.Show(sb.ToString(), "Checkout Complete - Receipt", MessageBoxButtons.OK, MessageBoxIcon.Information);




                    // === Auto-save PDF receipt ===
                    try
                    {
                        string defaultDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "GoodWheel", "Receipts");
                        Directory.CreateDirectory(defaultDir);
                        string fileName = $"Receipt_{transactionId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                        string fullPath = Path.Combine(defaultDir, fileName);

                        // ✅ Correct call
                        GenerateReceiptPdf(fullPath, currentSale, totalAmount, transactionId.ToString(), DateTime.Now);

                        var ask = MessageBox.Show($"Receipt PDF saved to:\n{fullPath}\n\nDo you want to save another copy to a custom location?", "Receipt Saved", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (ask == DialogResult.Yes)
                        {
                            using (var sfd = new SaveFileDialog()
                            {
                                Filter = "PDF Files|*.pdf",
                                FileName = fileName
                            })
                            {
                                if (sfd.ShowDialog() == DialogResult.OK)
                                {
                                    GenerateReceiptPdf(sfd.FileName, currentSale, totalAmount, transactionId.ToString(), DateTime.Now);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Could not create PDF receipt: {ex.Message}", "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    // --- SEND FEEDBACK EMAIL LOGIC ---
                    if (customerId != -1)
                    {
                        string customerEmail = "";
                        string customerName = "";

                        try
                        {
                            const string query = "SELECT Email, fn, ln FROM Customer WHERE CID = @CustomerId";
                            using (var connection = new SqlConnection(connectionString))
                            using (var command = new SqlCommand(query, connection))
                            {
                                command.Parameters.AddWithValue("@CustomerId", customerId);
                                connection.Open();
                                using (var reader = command.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        customerEmail = reader["Email"]?.ToString();
                                        customerName = $"{reader["fn"]} {reader["ln"]}";
                                    }
                                }
                            }

                            if (!string.IsNullOrEmpty(customerEmail))
                            {
                                CustomerSelectionForm emailHelper = new CustomerSelectionForm();
                                emailHelper.SendFeedbackEmail(customerEmail, customerName);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Could not send feedback email. Error: " + ex.Message);
                        }
                    }

                    dgvSales.Rows.Clear();
                    currentSale.Clear();
                    UpdateTotal();
                    LoadInventoryData();
                    PopulateProductsComboBox();
                }
            }
        }



        private void btnLogout_Click(object sender, EventArgs e)
        {
            Landing login = new Landing();
            login.Show();
            this.Close();
        }

        #endregion

        #region Helper Methods (No changes here)

        private void PopulateProductsComboBox()
        {
            cboProducts.Items.Clear();
            foreach (var wheel in availableWheels)
            {
                cboProducts.Items.Add($"{wheel.WheelID} - {wheel.Brand} {wheel.Model} (₱{wheel.Price:N2})");
            }

            if (cboProducts.Items.Count > 0)
                cboProducts.SelectedIndex = 0;
        }

        private void UpdateTotal()
        {
            decimal sum = currentSale.Sum(item => item.Total);
            txtTotal.Text = sum.ToString("N2");
        }

        private void GenerateReceiptPdf(string filePath, List<SaleItem> items, decimal totalAmount, string transactionId, DateTime date)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            try
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(40);
                        page.DefaultTextStyle(x => x.FontSize(11));

                        // HEADER
                        page.Header().AlignCenter().Column(header =>
                        {
                            header.Item().Text("GOODWHEEL SALES RECEIPT")
                                .SemiBold().FontSize(18).FontColor("#8B3232");
                            header.Item().Text("Matina Aplaya, Davao City").FontSize(10);
                            header.Item().Text("Tel. No.: (+63) 956 798 8840 | janssenkerk@gmail.com")
                                .FontSize(9).FontColor("#555");
                            header.Item().PaddingTop(6).LineHorizontal(1).LineColor("#8B3232");
                        });

                        // CONTENT
                        page.Content().PaddingTop(10).Column(content =>
                        {
                            // Transaction Info
                            content.Item().Row(row =>
                            {
                                row.RelativeColumn().Column(col =>
                                {
                                    col.Item().Text($"Transaction ID: {transactionId}").Bold();
                                    col.Item().Text($"Date: {date:MMMM dd, yyyy HH:mm}");
                                });

                                row.ConstantColumn(180).Column(col =>
                                {
                                    col.Item().Text($"Cashier: {Environment.UserName}");
                                    col.Item().Text("Payment Method: Cash");
                                });
                            });

                            content.Item().PaddingVertical(8).LineHorizontal(0.5f).LineColor("#CCC");

                            // ITEMS TABLE
                            content.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(6);  // Item
                                    columns.RelativeColumn(1);  // Qty
                                    columns.RelativeColumn(2);  // Price
                                    columns.RelativeColumn(2);  // Total
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Item Description").SemiBold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Qty").SemiBold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Price").SemiBold();
                                    header.Cell().Element(CellStyle).AlignRight().Text("Total").SemiBold();
                                });

                                foreach (var item in items)
                                {
                                    table.Cell().Element(CellStyle).Text(item.Name);
                                    table.Cell().Element(CellStyle).AlignRight().Text(item.Quantity.ToString());
                                    table.Cell().Element(CellStyle).AlignRight().Text($"₱{item.Price:N2}");
                                    table.Cell().Element(CellStyle).AlignRight().Text($"₱{item.Total:N2}");
                                }

                                static IContainer CellStyle(IContainer c) => c.PaddingVertical(3).PaddingHorizontal(2);
                            });

                            content.Item().PaddingTop(8).LineHorizontal(0.5f).LineColor("#CCC");

                            // TOTALS SECTION (Properly aligned with monospace layout)
                            decimal subtotal = items.Sum(i => i.Total);
                            decimal vat = Math.Round(subtotal * 0.12m, 2);
                            decimal grandTotal = subtotal + vat;

                            content.Item().PaddingTop(10).AlignRight().Text(text =>
                            {
                                text.DefaultTextStyle(x => x.FontFamily("Consolas").FontSize(11));

                                text.Line($"{"Subtotal:",-15}₱{subtotal,10:N2}");
                                text.Line($"{"VAT (12%):",-15}₱{vat,10:N2}");
                                text.Line($"{"",-15}{"",-10}");
                                text.Line($"{"GRAND TOTAL:",-15}₱{grandTotal,10:N2}")
                                    .SemiBold().FontColor("#8B3232").FontSize(12);
                            });

                            // FOOTER
                            content.Item().PaddingTop(25).AlignCenter().Column(footer =>
                            {
                                footer.Item().Text("Thank you for your purchase!").FontSize(11);
                                footer.Item().Text("Please come again soon!").FontSize(10).FontColor("#555");
                            });

                            content.Item().PaddingTop(10).AlignCenter()
                                .Text($"Printed: {DateTime.Now:yyyy-MM-dd HH:mm}");
                        });

                        // PAGE FOOTER
                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Page ");
                            x.CurrentPageNumber();
                        });
                    });
                }).GeneratePdf(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate receipt PDF: {ex.Message}", "PDF Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }









        #endregion

        #region Data Access

        private void LoadInventoryData()
        {
            availableWheels.Clear();
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // ✅ Updated query: join with Supplier to get SName as Supplier
                    const string query = @"
                SELECT 
                    w.WheelID, 
                    s.SName AS Supplier,
                    w.Brand, 
                    w.Model, 
                    w.Stock, 
                    w.Price
                FROM Wheels w
                INNER JOIN Supplier s ON w.SID = s.SID
                WHERE w.Stock > 0";

                    using (var command = new SqlCommand(query, connection))
                    {
                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                availableWheels.Add(new WheelItem(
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
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading inventory from database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool UpdateInventoryInDatabase()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // This now correctly only updates stock for products
                    foreach (var saleItem in currentSale.Where(item => !item.IsService))
                    {
                        const string query = "UPDATE Wheels SET Stock = Stock - @Quantity WHERE WheelID = @WheelID";
                        using (var command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Quantity", saleItem.Quantity);
                            command.Parameters.AddWithValue("@WheelID", saleItem.WheelID);
                            command.ExecuteNonQuery();
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update inventory: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // --- UPDATED PART ---
        private int RecordSaleInDatabase(List<SaleItem> items, decimal totalAmount, int customerId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    const string transactionQuery = "INSERT INTO [Transaction] (Ttotal, Tdate, CID) VALUES (@Ttotal, @Tdate, @CID); SELECT SCOPE_IDENTITY();";
                    int newTransactionId;
                    using (var transactionCommand = new SqlCommand(transactionQuery, connection, transaction))
                    {
                        transactionCommand.Parameters.AddWithValue("@Ttotal", totalAmount);
                        transactionCommand.Parameters.AddWithValue("@Tdate", DateTime.Now);
                        transactionCommand.Parameters.AddWithValue("@CID", customerId == -1 ? (object)DBNull.Value : customerId);
                        newTransactionId = Convert.ToInt32(transactionCommand.ExecuteScalar());
                    }

                    const string saleQuery = "INSERT INTO Sales (TID, Sdate) VALUES (@TID, @Sdate); SELECT SCOPE_IDENTITY();";
                    int saleId;
                    using (var saleCommand = new SqlCommand(saleQuery, connection, transaction))
                    {
                        saleCommand.Parameters.AddWithValue("@TID", newTransactionId);
                        saleCommand.Parameters.AddWithValue("@Sdate", DateTime.Now);
                        saleId = Convert.ToInt32(saleCommand.ExecuteScalar());
                    }

                    // This loop now handles saving both products and services correctly
                    foreach (var item in items)
                    {
                        const string detailQuery = "INSERT INTO SaleDetails (SID, ItemName, Quantity, Price, WheelID, ServiceID) VALUES (@SID, @ItemName, @Quantity, @Price, @WheelID, @ServiceID);";
                        using (var detailCommand = new SqlCommand(detailQuery, connection, transaction))
                        {
                            detailCommand.Parameters.AddWithValue("@SID", saleId);
                            detailCommand.Parameters.AddWithValue("@ItemName", item.Name);
                            detailCommand.Parameters.AddWithValue("@Quantity", item.Quantity);
                            detailCommand.Parameters.AddWithValue("@Price", item.Price);

                            if (item.IsService)
                            {
                                detailCommand.Parameters.AddWithValue("@ServiceID", item.ServiceID);
                                detailCommand.Parameters.AddWithValue("@WheelID", DBNull.Value);
                            }
                            else
                            {
                                detailCommand.Parameters.AddWithValue("@ServiceID", DBNull.Value);
                                detailCommand.Parameters.AddWithValue("@WheelID", item.WheelID);
                            }
                            detailCommand.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    return newTransactionId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Failed to record sale in database: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return -1;
                }

            }
        }
        #endregion
    }
}