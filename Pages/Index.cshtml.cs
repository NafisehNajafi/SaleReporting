using Microsoft.AspNetCore.Mvc.RazorPages;
using SalesReportingPortal.Services;

namespace SalesReportingPortal.Pages;

public class IndexModel : PageModel
{
    private readonly ReportService _reports;
    public IndexModel(ReportService reports) => _reports = reports;
    public DashboardSummary Summary { get; private set; } = new(0, 0, 0, 0, 0);
    public async Task OnGetAsync() => Summary = await _reports.GetDashboardAsync();
}
