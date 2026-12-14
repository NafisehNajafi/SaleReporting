using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;
using SalesReportingPortal.Models;

namespace SalesReportingPortal.Services;

public class OrderService
{
    private readonly AppDbContext _db;
    public OrderService(AppDbContext db) => _db = db;

    /// <summary>Creates an order and decrements stock in one transaction.</summary>
    public async Task<Order> CreateOrderAsync(int customerId, int productId, int quantity)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();
        var product = await _db.Products.FindAsync(productId)
            ?? throw new InvalidOperationException("Product not found.");
        if (quantity <= 0) throw new InvalidOperationException("Quantity must be positive.");
        if (product.StockQuantity < quantity)
            throw new InvalidOperationException($"Not enough stock for {product.Name}.");

        product.StockQuantity -= quantity;
        var order = new Order
        {
            CustomerId = customerId,
            Items = { new OrderItem { ProductId = productId, Quantity = quantity, UnitPrice = product.Price } }
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return order;
    }
}
