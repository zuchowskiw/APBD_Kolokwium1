namespace APBD_Kolokwium.DTOs;

public class GetOrdersDto
{
    public int OrderId { get; set; }
    public DateOnly OrderDate { get; set; }
    public string Status { get; set; }
    public double TotalAmount  { get; set; }
    public string UserName { get; set; }
    public IEnumerable<GetPaymentsDto>  Payments { get; set; }
    public IEnumerable<GetOrderItemDto> OrderItems { get; set; }
}


public class GetPaymentsDto
{
    public int PaymentId { get; set; }
    public string PaymentMethod { get; set; }
    public double Amount { get; set; }
    public string PaymentStatus { get; set; }
}

public class GetOrderItemDto
{
    public GetProductDto Product { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
}

public class GetProductDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Description { get; set; }
    public double Price { get; set; }
    public int StockQuantity { get; set; }
}

