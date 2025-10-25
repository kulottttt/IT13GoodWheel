using System;
using System.Drawing;
using System.Windows.Forms;

namespace GoodWheel
{
    public partial class AdminForm : Form
    {
        // --- ADDED: Create one persistent instance of each of your views ---
        private DashboardView dashboardView;
        private SalesView salesView;
        private AdminView adminView;
        private ReportView reportView;
        private TransactionView transactionView;
        // The Cashier is a separate Form, so we don't create an instance here.

        public AdminForm()
        {
            // This single line runs all the UI code from the hidden designer file.
            InitializeComponent();

            // --- ADDED: Initialize the view instances once ---
            dashboardView = new DashboardView();
            salesView = new SalesView();
            adminView = new AdminView();
            reportView = new ReportView();
            transactionView = new TransactionView();
        }

        /// <summary>
        /// This method connects the Cashier's "OrderCompleted" signal to our refresh logic.
        /// </summary>
        private void LinkCashierEvents(Cashier cashierForm)
        {
            cashierForm.OrderCompleted += HandleOrderCompleted;
        }

        /// <summary>
        /// This method runs whenever the Cashier signals that a sale is complete.
        /// </summary>
        private void HandleOrderCompleted(object sender, EventArgs e)
        {
            // Command the dashboard and sales views to refresh their data
            dashboardView?.RefreshData();
            salesView?.RefreshData(); // Ensure SalesView has a public RefreshData() method
        }

        /// <summary>
        /// A helper method to show a specific view in the main content panel.
        /// </summary>
        private void ShowControl(Control control)
        {
            // Make sure the panel on your AdminForm designer is named 'pnlContent'.
            pnlContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(control);
        }

        // --- Event Handlers for UI Controls ---

        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Show the dashboard by default when the application starts
            ShowControl(dashboardView);
        }

        // Sidebar button to show the Dashboard (button3)
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowControl(dashboardView);
        }

        // Sidebar button to show the Sales view (button4)
        private void btnSales_Click(object sender, EventArgs e)
        {
            ShowControl(salesView);
        }

        // Sidebar button to show the Admin/User Management view (button5)
        private void btnAdmin_Click(object sender, EventArgs e)
        {
            ShowControl(adminView);
        }

        // Sidebar button to show the Reports view (button6)
        private void btnReport_Click(object sender, EventArgs e)
        {
            ShowControl(reportView);
        }

        // Sidebar button to show the Transactions view (button7)
        private void btnTransactions_Click(object sender, EventArgs e)
        {
            ShowControl(transactionView);
        }

        // Example button to open the Cashier. You can connect this to a button in your UI.
        private void btnOpenCashier_Click(object sender, EventArgs e)
        {
            // Create a new instance of the Cashier form
            Cashier cashierForm = new Cashier();

            // IMPORTANT: Link the events before showing the form
            LinkCashierEvents(cashierForm);

            cashierForm.Show();
        }

        // Logout button (button8)
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            Landing landing = new Landing(); // Assuming 'Landing' is your login form
            landing.Show();
        }
    }
}