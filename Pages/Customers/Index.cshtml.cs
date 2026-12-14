using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SalesReportingPortal.Data;
using SalesReportingPortal.Models;

namespace SalesReportingPortal.Pages.Customers;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;
    public List<Customer> Customers { get; private set; } = new();
    [BindProperty] public Customer NewCustomer { get; set; } = new();

    public async Task OnGetAsync() =>
        Customers = await _db.Customers.OrderBy(c => c.Name).ToListAsync();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { await OnGetAsync(); return Page(); }
        _db.Customers.Add(NewCustomer);
        await _db.SaveChangesAsync();
        return RedirectToPage();
    }
}
