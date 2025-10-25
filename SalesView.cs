using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;

namespace GoodWheel
{
    public partial class SalesView : UserControl
    {
        private static string connectionString =
            "Data Source=LAPTOP-ID35CV4O\\SQLEXPRESS01;Initial Catalog=GoodwheelDB;Integrated Security=True;TrustServerCertificate=True";

        public SalesView()
        {
            InitializeComponent();
        }

        private void SalesView_Load(object sender, EventArgs e)
        {
            RefreshData();
        }

        public void RefreshData()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // ✅ Daily
                    lblDaily.Text = ExecuteScalar(connection, @"
                        SELECT ISNULL(SUM(d.Quantity * d.Price), 0)
                        FROM Sales s
                        INNER JOIN SaleDetails d ON s.SID = d.SID
                        WHERE CAST(s.Sdate AS DATE) = CAST(GETDATE() AS DATE);"
                    ).ToString("C");

                    // ✅ Weekly
                    lblWeekly.Text = ExecuteScalar(connection, @"
                        SELECT ISNULL(SUM(d.Quantity * d.Price), 0)
                        FROM Sales s
                        INNER JOIN SaleDetails d ON s.SID = d.SID
                        WHERE DATEPART(WEEK, s.Sdate) = DATEPART(WEEK, GETDATE())
                          AND DATEPART(YEAR, s.Sdate) = DATEPART(YEAR, GETDATE());"
                    ).ToString("C");

                    // ✅ Monthly — only *this month*
                    lblMonthly.Text = ExecuteScalar(connection, @"
                        SELECT ISNULL(SUM(d.Quantity * d.Price), 0)
                        FROM Sales s
                        INNER JOIN SaleDetails d ON s.SID = d.SID
                        WHERE MONTH(s.Sdate) = MONTH(GETDATE())
                          AND YEAR(s.Sdate) = YEAR(GETDATE());"
                    ).ToString("C");

                    // ✅ Annual — sum of all months in current year
                    lblAnnually.Text = ExecuteScalar(connection, @"
                        SELECT ISNULL(SUM(d.Quantity * d.Price), 0)
                        FROM Sales s
                        INNER JOIN SaleDetails d ON s.SID = d.SID
                        WHERE YEAR(s.Sdate) = YEAR(GETDATE());"
                    ).ToString("C");
                }

                // ✅ Load charts after updating labels
                LoadSalesCharts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales data: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal ExecuteScalar(SqlConnection connection, string query)
        {
            using (var cmd = new SqlCommand(query, connection))
            {
                object result = cmd.ExecuteScalar();
                return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
            }
        }

        // ✅ CHARTS (Monthly + Annual Trend)
        // ✅ CHARTS (Weekly + Annual Trend)
        // ✅ CHARTS (Weekly + Annual Trend)
        private void LoadSalesCharts()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // === SQL Query for Weekly Sales Chart ===
                    string weeklyQuery = @"
                SELECT 
                    DATENAME(WEEKDAY, s.Sdate) AS [DayOfWeek],
                    SUM(ISNULL(d.Quantity * d.Price, 0)) AS TotalSales
                FROM Sales s
                INNER JOIN SaleDetails d ON s.SID = d.SID
                WHERE DATEPART(WEEK, s.Sdate) = DATEPART(WEEK, GETDATE())
                  AND YEAR(s.Sdate) = YEAR(GETDATE())
                GROUP BY DATENAME(WEEKDAY, s.Sdate), DATEPART(WEEKDAY, s.Sdate)
                ORDER BY DATEPART(WEEKDAY, s.Sdate);";

                    // === SQL Query for Annual Sales Chart ===
                    string annualQuery = @"
                SELECT 
                    DATENAME(MONTH, s.Sdate) AS [Month],
                    MONTH(s.Sdate) AS [MonthNum],
                    SUM(ISNULL(d.Quantity * d.Price, 0)) AS TotalSales
                FROM Sales s
                INNER JOIN SaleDetails d ON s.SID = d.SID
                WHERE YEAR(s.Sdate) = YEAR(GETDATE())
                GROUP BY DATENAME(MONTH, s.Sdate), MONTH(s.Sdate)
                ORDER BY MONTH(s.Sdate);";

                    SqlDataAdapter weeklyAdapter = new SqlDataAdapter(weeklyQuery, connection);
                    DataTable weeklySalesTable = new DataTable();
                    weeklyAdapter.Fill(weeklySalesTable);

                    SqlDataAdapter annualAdapter = new SqlDataAdapter(annualQuery, connection);
                    DataTable annualSalesTable = new DataTable();
                    annualAdapter.Fill(annualSalesTable);

                    // 🧹 Remove existing charts
                    foreach (Control c in this.Controls)
                    {
                        if (c is Chart)
                            this.Controls.Remove(c);
                    }

                    // === Weekly Sales Bar Chart ===
                    Chart weeklyChart = new Chart
                    {
                        // MODIFIED: Increased dimensions
                        Width = 750,  // From 500
                        Height = 700, // From 300
                        Left = 100,
                        Top = lblAnnually.Bottom + 40
                    };

                    ChartArea area1 = new ChartArea
                    {
                        AxisX = { Title = "Day" },
                        AxisY = { Title = "Sales (₱)" }
                    };
                    weeklyChart.ChartAreas.Add(area1);

                    Series series1 = new Series("Weekly Sales")
                    {
                        ChartType = SeriesChartType.Column,
                        Color = Color.FromArgb(52, 152, 219),
                        IsValueShownAsLabel = true
                    };

                    foreach (DataRow row in weeklySalesTable.Rows)
                    {
                        series1.Points.AddXY(row["DayOfWeek"].ToString(), Convert.ToDecimal(row["TotalSales"]));
                    }

                    weeklyChart.Series.Add(series1);
                    weeklyChart.Titles.Add(new Title("Weekly Sales Overview",
                        Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), Color.Black));

                    this.Controls.Add(weeklyChart);

                    // === Annual Sales Line Chart (Trend) ===
                    Chart annualChart = new Chart
                    {
                        // MODIFIED: Increased dimensions
                        Width = 750,  // From 500
                        Height = 700, // From 300
                        Left = weeklyChart.Right + 50,
                        Top = lblAnnually.Bottom + 40
                    };

                    ChartArea area2 = new ChartArea
                    {
                        AxisX = { Title = "Month", Interval = 1 },
                        AxisY = { Title = "Sales (₱)" }
                    };
                    annualChart.ChartAreas.Add(area2);

                    Series series2 = new Series("Annual Trend")
                    {
                        ChartType = SeriesChartType.Line,
                        Color = Color.FromArgb(46, 204, 113),
                        BorderWidth = 3,
                        MarkerStyle = MarkerStyle.Circle,
                        MarkerSize = 8,
                        IsValueShownAsLabel = true
                    };

                    foreach (DataRow row in annualSalesTable.Rows)
                    {
                        series2.Points.AddXY(row["Month"].ToString(), Convert.ToDecimal(row["TotalSales"]));
                    }

                    annualChart.Series.Add(series2);
                    annualChart.Titles.Add(new Title("Annual Sales Trend (Current Year)",
                        Docking.Top, new Font("Segoe UI", 10, FontStyle.Bold), Color.Black));

                    this.Controls.Add(annualChart);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sales charts: " + ex.Message, "Chart Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblMonthly_Click(object sender, EventArgs e)
        {

        }

        private void lblMonthlyTitle_Click(object sender, EventArgs e)
        {

        }
    }
}