using GoodWheel;

public class SaleItem
{
    public string WheelID { get; }
    public int? ServiceID { get; }
    public string Name { get; }
    public int Quantity { get; }
    public decimal Price { get; }
    public decimal Total => Quantity * Price;
    public bool IsService { get; }

    // Constructor for Products (Wheels)
    public SaleItem(WheelItem wheel, int quantity)
    {
        this.WheelID = wheel.WheelID;
        this.ServiceID = null;
        this.Name = $"{wheel.Brand} {wheel.Model}";
        this.Quantity = quantity;
        this.Price = wheel.Price;
        this.IsService = false;
    }

    // Constructor for Services
    public SaleItem(ServiceItem service)
    {
        this.WheelID = null;
        this.ServiceID = service.Id;
        this.Name = service.Name;
        this.Quantity = 1;
        this.Price = service.Price;
        this.IsService = true;
    }
}