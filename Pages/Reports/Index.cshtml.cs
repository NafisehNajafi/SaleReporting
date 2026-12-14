using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;
using SalesReportingPortal.Models;
using SalesReportingPortal.Services;

namespace SalesReportingPortal.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly ReportService _reports;
    public IndexModel(AppDbContext db, ReportService reports) { _db = db; _reports = reports; }
    public List<ProductSales> Sales { get; private set; } = new();
    public List<Product> LowStock { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Sales = await _reports.SalesByProductAsync();
        LowStock = await _db.Products.Where(p => p.StockQuantity <= 10)
            .OrderBy(p => p.StockQuantity).ToListAsync();
    }
}
