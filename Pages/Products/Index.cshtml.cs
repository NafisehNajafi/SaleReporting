using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;
using SalesReportingPortal.Models;

namespace SalesReportingPortal.Pages.Products;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;
    public List<Product> Products { get; private set; } = new();
    [BindProperty] public Product NewProduct { get; set; } = new();
    public string? Error { get; private set; }

    public async Task OnGetAsync() =>
        Products = await _db.Products.OrderBy(p => p.Name).ToListAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { await OnGetAsync(); return Page(); }
        if (await _db.Products.AnyAsync(p => p.Sku == NewProduct.Sku))
        {
            Error = "A product with this SKU already exists.";
            await OnGetAsync(); return Page();
        }
        _db.Products.Add(NewProduct);
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }
}
