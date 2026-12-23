using Microsoft.AspNetCore.Mvc;
using Stayora.Infrastructure;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class DashboardController(IDashboardService dashboardService) : AdminBaseController
{
    public async Task<IActionResult> Index()
    {
        var now = TurkeyTime.Now;
        var greeting = now.Hour switch
        {
            >= 5 and < 12 => "Dashboard.GoodMorning",
            >= 12 and < 18 => "Dashboard.GoodAfternoon",
            >= 18 and < 23 => "Dashboard.GoodEvening",
            _ => "Dashboard.GoodNight"
        };

        return View(new DashboardViewModel(greeting, now.ToString("D"), await dashboardService.GetSummaryAsync(MilanTime.Today)));
    }
}