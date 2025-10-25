using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace GoodWheel; // File-scoped namespace

#nullable disable

public partial class ServiceSelectionForm : Form
{
    private static string ConnectionString =>
        ConfigurationManager.ConnectionStrings["GoodwheelDB"]?.ConnectionString ??
        throw new InvalidOperationException("Connection string 'GoodwheelDB' not found.");

    private readonly List<ServiceItem> _allServices = new();

    public List<ServiceItem> SelectedServices { get; private set; }

    public ServiceSelectionForm()
    {
        InitializeComponent();
        SelectedServices = new List<ServiceItem>();

        // Enable owner draw to right-align prices
        availableServicesListBox.DrawMode = DrawMode.OwnerDrawFixed;
        availableServicesListBox.DrawItem += AvailableServicesListBox_DrawItem;
    }


    private async void ServiceSelectionForm_Load(object sender, EventArgs e)
    {
        await LoadAvailableServicesAsync();
    }

    private async Task LoadAvailableServicesAsync()
    {
        availableServicesListBox.Items.Clear();
        _allServices.Clear();

        try
        {
            await using var connection = new SqlConnection(ConnectionString);
            await connection.OpenAsync();
            const string query = "SELECT ServiceID, ServiceName, Price FROM Services ORDER BY ServiceName";

            await using var command = new SqlCommand(query, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var item = new ServiceItem
                {
                    Id = reader.GetInt32(reader.GetOrdinal("ServiceID")),
                    Name = reader.GetString(reader.GetOrdinal("ServiceName")),
                    Price = reader.GetDecimal(reader.GetOrdinal("Price"))
                };
                _allServices.Add(item);
            }

            RenderAvailableServices(txtSearch?.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading services: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RenderAvailableServices(string filter)
    {
        availableServicesListBox.BeginUpdate();
        availableServicesListBox.Items.Clear();

        IEnumerable<ServiceItem> items = _allServices;

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var lowerFilter = filter.Trim().ToLower();
            items = _allServices.Where(s => (s.Name ?? string.Empty).ToLower().Contains(lowerFilter));
        }

        foreach (var item in items)
            availableServicesListBox.Items.Add(item);

        availableServicesListBox.EndUpdate();
    }

    private void txtSearch_TextChanged(object sender, EventArgs e)
    {
        RenderAvailableServices(txtSearch.Text);
    }

    private void addServiceButton_Click(object sender, EventArgs e)
    {
        if (availableServicesListBox.SelectedItem is not ServiceItem selectedItem) return;

        bool alreadyExists = selectedServicesListBox.Items
                                    .Cast<ServiceItem>()
                                    .Any(item => item.Id == selectedItem.Id);

        if (alreadyExists)
        {
            MessageBox.Show("This service has already been added.", "Duplicate Service", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            selectedServicesListBox.Items.Add(selectedItem);
        }
    }

    private void removeServiceButton_Click(object sender, EventArgs e)
    {
        if (selectedServicesListBox.SelectedItem is not ServiceItem selectedItem) return;

        var confirm = MessageBox.Show(
            // NEW MESSAGE: Asking explicitly if they want to proceed.
            $"Are you sure you want to remove '{selectedItem.Name}' from your list of selected services?",
            "Confirm Service Removal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning); // Changed icon to Warning for emphasis

        if (confirm == DialogResult.Yes)
        {
            selectedServicesListBox.Items.Remove(selectedItem);
        }
    }

    private void confirmButton_Click(object sender, EventArgs e)
    {
        if (selectedServicesListBox.Items.Count == 0)
        {
            MessageBox.Show("Please add at least one service.", "No Services Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var confirm = MessageBox.Show("Confirm selected services and continue?", "Confirm Selection", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm == DialogResult.Yes)
        {
            SelectedServices = selectedServicesListBox.Items.Cast<ServiceItem>().ToList();
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
    private void AvailableServicesListBox_DrawItem(object sender, DrawItemEventArgs e)
    {
        if (e.Index < 0) return;

        var listBox = (ListBox)sender;
        var item = (ServiceItem)listBox.Items[e.Index];

        e.DrawBackground();

       
        Color backColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
            ? Color.FromArgb(128, 0, 0) 
            : Color.White;

        Color textColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
            ? Color.White
            : Color.Black;

        using (SolidBrush backgroundBrush = new SolidBrush(backColor))
        {
            e.Graphics.FillRectangle(backgroundBrush, e.Bounds);
        }

      
        int padding = 6;
        int priceWidth = 100;

        Rectangle nameRect = new Rectangle(
            e.Bounds.X + padding,
            e.Bounds.Y,
            e.Bounds.Width - priceWidth - (padding * 2),
            e.Bounds.Height);

        Rectangle priceRect = new Rectangle(
            e.Bounds.Right - priceWidth - padding,
            e.Bounds.Y,
            priceWidth,
            e.Bounds.Height);

       
        TextRenderer.DrawText(
            e.Graphics,
            item.Name,
            e.Font,
            nameRect,
            textColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        
        TextRenderer.DrawText(
            e.Graphics,
            item.Price.ToString("C", CultureInfo.GetCultureInfo("en-PH")),
            e.Font,
            priceRect,
            textColor,
            TextFormatFlags.Right | TextFormatFlags.VerticalCenter);

        e.DrawFocusRectangle();
    }

    private void cancelButton_Click(object sender, EventArgs e)
    {
        this.DialogResult = DialogResult.Cancel;
        this.Close();
    }

    private void selectedServicesListBox_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    private void availableServicesListBox_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}

public class ServiceItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }

    /// <summary>
    /// Overrides ToString() to display the service name and price with pseudo-aligned spacing.
    /// </summary>
    public override string ToString()
    {
        string priceText = Price.ToString("C", CultureInfo.GetCultureInfo("en-PH"));

        // Adjust this number (e.g., 40, 50, 60) until the price aligns neatly
        // near the right edge of your ListBox.
        const int totalLength = 50;

        int spacesNeeded = totalLength - Name.Length - priceText.Length;

        // Use spaces for alignment if possible, otherwise use a small gap.
        if (spacesNeeded < 1)
        {
            return $"{Name}   {priceText}";
        }

        string alignmentSpaces = new string(' ', spacesNeeded);

        // This creates the separation and alignment
        return $"{Name}{alignmentSpaces}{priceText}";
    }
}