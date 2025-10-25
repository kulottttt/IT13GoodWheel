using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq; // Required for the chart's .Max() function
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GoodWheel
{
    public partial class DashboardView : UserControl
    {
        private static string connectionString =
            "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        public DashboardView()
        {
            InitializeComponent();
        }

        private void DashboardView_Load(object sender, EventArgs e)
        {
            InitializeUI();
            RefreshData();
        }

        public void RefreshData()
        {
            string kpiQuery = @"
                SELECT
                    (SELECT ISNULL(SUM(d.Quantity * d.Price), 0) FROM Sales s INNER JOIN SaleDetails d ON s.SID = d.SID WHERE CAST(s.Sdate AS DATE) = CAST(GETDATE() AS DATE)) AS TodaysSales,
                    (SELECT ISNULL(COUNT(DISTINCT SID), 0) FROM Sales WHERE CAST(Sdate AS DATE) = CAST(GETDATE() AS DATE)) AS TodaysOrders;";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new SqlCommand(kpiQuery, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblTodaysSalesValue.Text = ((decimal)reader["TodaysSales"]).ToString("C");
                                lblOpenOrdersValue.Text = ((int)reader["TodaysOrders"]).ToString();
                                // TODO: Add your queries for these KPIs
                                lblNewCustomersValue.Text = "0";
                                lblLowStockValue.Text = "5";
                            }
                        }
                    }
                }
                // Call both methods to update the chart AND the list
                CreateManualBarChart();
                PopulateTodaysSalesList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load dashboard data. Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeUI()
        {
            // Set static KPI titles
            lblTodaysSalesTitle.Text = "Today's Sales";
            lblOpenOrdersValue.Text = "Today's Orders";
            lblNewCustomersValue.Text = "New Customers";
            lblLowStockValue.Text = "Low Stock";

            // Configure the ListView columns
            listViewTodaysSales.View = View.Details;
            listViewTodaysSales.GridLines = true;
            listViewTodaysSales.Columns.Clear();
            listViewTodaysSales.Columns.Add("Invoice #", 100);
            listViewTodaysSales.Columns.Add("Total Amount", 150, HorizontalAlignment.Right);
            listViewTodaysSales.Columns.Add("Time", 120, HorizontalAlignment.Center);
        }

        private void CreateManualBarChart()
        {
            // This chart uses sample data for the weekly trend
            var dailySales = new Dictionary<string, double>
            {
                { "Mon", 1200 }, { "Tue", 1800 }, { "Wed", 1500 },
                { "Thu", 2100 }, { "Fri", 2500 }, { "Sat", 3200 }, { "Sun", 1900 }
            };

            pnlChartContainer.Controls.Clear();
            int barWidth = 35;
            int barSpacing = 15;
            double maxValue = dailySales.Values.Any() ? dailySales.Values.Max() : 1;

            int currentX = barSpacing;
            foreach (var day in dailySales)
            {
                double percent = day.Value / maxValue;
                int barHeight = Math.Max(1, (int)(pnlChartContainer.Height * percent * 0.85));

                Panel bar = new Panel
                {
                    Size = new Size(barWidth, barHeight),
                    Location = new Point(currentX, pnlChartContainer.Height - barHeight - 20),
                    BackColor = Color.FromArgb(139, 50, 50),
                    Enabled = true // Ensures the color is bright
                };
                Label dayLabel = new Label
                {
                    Text = day.Key,
                    Location = new Point(currentX, pnlChartContainer.Height - 20),
                    Size = new Size(barWidth, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                pnlChartContainer.Controls.Add(bar);
                pnlChartContainer.Controls.Add(dayLabel);
                currentX += barWidth + barSpacing;
            }
        }

        private void PopulateTodaysSalesList()
        {
            listViewTodaysSales.Items.Clear();
            string query = @"
                SELECT TOP 10 s.SID, s.Sdate, 
                               (SELECT SUM(sd.Quantity * sd.Price) FROM SaleDetails sd WHERE sd.SID = s.SID) as TotalAmount
                FROM Sales s
                WHERE CAST(s.Sdate AS DATE) = CAST(GETDATE() AS DATE)
                ORDER BY s.Sdate DESC;";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var cmd = new SqlCommand(query, connection))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var item = new ListViewItem(reader["SID"].ToString());
                                item.SubItems.Add(((decimal)reader["TotalAmount"]).ToString("C"));
                                item.SubItems.Add(((DateTime)reader["Sdate"]).ToString("hh:mm tt"));
                                listViewTodaysSales.Items.Add(item);
                            }
                        }
                    }
                }
            }
            catch (Exception) { /* Main error is handled in RefreshData() */ }
        }

        private void lblTodaysSalesValue_Click(object sender, EventArgs e)
        {

        }
    }
}