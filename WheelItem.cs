namespace GoodWheel
{
    /// <summary>
    /// Represents a single type of wheel in the inventory.
    /// This class is the central "blueprint" for a wheel item,
    /// used by all forms that need to interact with wheel data.
    /// </summary>
    public class WheelItem
    {
        // Public properties to hold the data for a wheel item.
        public string WheelID { get; set; }
        public string Supplier { get; set; } 
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }

        /// <summary>
        /// Constructor to create a new instance of a WheelItem.
        /// </summary>
        /// <param name="id">The unique identifier for the wheel (e.g., "W001").</param>
        /// <param name="supplier">The name of the supplier.</param> // <-- 2. ADD THIS PARAMETER DESCRIPTION
        /// <param name="brand">The brand of the wheel (e.g., "Alloy Wheel").</param>
        /// <param name="model">The model or description of the wheel (e.g., "16" Model A").</param>
        /// <param name="stock">The current number of units in stock.</param>
        /// <param name="price">The price of a single unit.</param>

        // MODIFIED: Added 'string supplier' to the constructor parameters
        public WheelItem(string id, string supplier, string brand, string model, int stock, decimal price)
        {
            WheelID = id;
            Supplier = supplier;
            Brand = brand;
            Model = model;
            Stock = stock;
            Price = price;
        }
    }
}