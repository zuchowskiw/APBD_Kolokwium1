namespace APBD_Kolokwium.Models;

public class Product
{
    public int ProductId  { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public int StockQuantity { get; set; }
    public IEnumerable<OrderItem> OrderItems { get; set; } = [];
}