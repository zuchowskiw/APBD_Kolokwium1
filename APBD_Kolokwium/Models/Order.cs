namespace APBD_Kolokwium.Models;

public class Order
{
    public int OrderID { get; set; }
    public DateOnly OrderDate { get; set; }
    public string Status { get; set; }
    public double TotalAmount  { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }

    public IEnumerable<OrderItem> OrderItems { get; set; } = [];
    public IEnumerable<Payment> Payments { get; set; } = [];
}