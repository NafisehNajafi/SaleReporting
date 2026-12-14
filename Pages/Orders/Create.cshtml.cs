using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;
using SalesReportingPortal.Services;

namespace SalesReportingPortal.Pages.Orders;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly OrderService _orders;
    public CreateModel(AppDbContext db, OrderService orders) { _db = db; _orders = orders; }

    [BindProperty] public int CustomerId { get; set; }
    [BindProperty] public int ProductId { get; set; }
    [BindProperty] public int Quantity { get; set; } = 1;
    public SelectList Customers { get; private set; } = default!;
    public SelectList Products { get; private set; } = default!;
    public string? Error { get; private set; }

    private async Task LoadListsAsync()
    {
        Customers = new SelectList(await _db.Customers.OrderBy(c => c.Name).ToListAsync(), "Id", "Name");
        Products = new SelectList(await _db.Products.OrderBy(p => p.Name).ToListAsync(), "Id", "Name");
    }

    public async Task OnGetAsync() => await LoadListsAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            await _orders.CreateOrderAsync(CustomerId, ProductId, Quantity);
            return RedirectToPage("/Orders/Index");
        }
        catch (InvalidOperationException ex)
        {
            Error = ex.Message;
            await LoadListsAsync();
            return Page();
        }
    }
}
