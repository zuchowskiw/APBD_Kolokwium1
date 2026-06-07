using APBD_Kolokwium.DTOs;
using APBD_Kolokwium.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace APBD_Kolokwium.Services;
using APBD_Kolokwium.Data;

public class DbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetOrdersDto> GetOrders(int id)
    {
        var order = await _dbContext.Orders
            .FirstOrDefaultAsync(o => o.OrderID == id);
        if (order == null)
        {
            throw new NotFoundException("Order not found");
        }

        var user = await _dbContext.Users.FirstOrDefaultAsync(e => e.UserId == order.UserId);
        if (user == null)
        {
            throw new NotFoundException("User not found");
        }
        var query = await _dbContext
            .Orders
            .Where(o => o.OrderID == id)
            .Select(o => new GetOrdersDto
            {
                OrderDate = o.OrderDate,
                OrderId = o.OrderID,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                UserName = user.UserName,
                Payments = o.Payments.Select(p => new GetPaymentsDto
                {
                    Amount = p.Amount,
                    PaymentId = p.PaymentId,
                    PaymentMethod = p.PaymentMethod,
                    PaymentStatus = p.PaymentStatus,
                }),
                OrderItems = o.OrderItems.Select(oi => new GetOrderItemDto
                {
                    Quantity = oi.Quantity,
                    Price = oi.Price,
                    Product = new GetProductDto
                    {
                        Description = oi.Product.Description,
                        Price = oi.Product.Price,
                        ProductId = oi.Product.ProductId,
                        ProductName = oi.Product.Name,
                        StockQuantity = oi.Product.StockQuantity
                    }
                })
            }).FirstOrDefaultAsync();
        if (query == null)
        {
            throw new NotFoundException("Failed to find order information");
        }

        return query;
    }
}