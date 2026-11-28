using ElektronikSatis.Business.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

public class DashboardController(IDashboardService dashboardService) : PanelControllerBase
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await dashboardService.GetirAsync(ct));
}
