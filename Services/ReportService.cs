using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;

namespace SalesReportingPortal.Services;

public record ProductSales(string Sku, string Name, int UnitsSold, decimal Revenue);
public record DashboardSummary(int ProductCount, int CustomerCount, int OrderCount,
                               decimal TotalRevenue, int LowStockCount);

public class ReportService
{
    private readonly AppDbContext _db;
    public ReportService(AppDbContext db) => _db = db;

    public async Task<DashboardSummary> GetDashboardAsync() => new(
        await _db.Products.CountAsync(),
        await _db.Customers.CountAsync(),
        await _db.Orders.CountAsync(),
        await _db.OrderItems.SumAsync(i => (decimal?)i.Quantity * i.UnitPrice) ?? 0m,
        await _db.Products.CountAsync(p => p.StockQuantity <= 10));

    public async Task<List<ProductSales>> SalesByProductAsync() =>
        await _db.OrderItems
            .GroupBy(i => new { i.Product!.Sku, i.Product.Name })
            .Select(g => new ProductSales(g.Key.Sku, g.Key.Name,
                g.Sum(i => i.Quantity),
                g.Sum(i => i.Quantity * i.UnitPrice)))
            .OrderByDescending(s => s.Revenue)
            .ToListAsync();
}
