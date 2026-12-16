using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class DashboardController(ICategoryService categoryService, IDistrictService districtService) : AdminBaseController
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    public async Task<IActionResult> Index()
    {
        var now = TurkeyTime.Now;
        var greeting = now.Hour switch
        {
            >= 5 and < 12 => "Günaydın",
            >= 12 and < 18 => "İyi günler",
            >= 18 and < 23 => "İyi akşamlar",
            _ => "İyi geceler"
        };

        return View(new DashboardViewModel(greeting, now.ToString("d MMMM yyyy, dddd", Turkish), await categoryService.CountAsync(), await districtService.CountAsync()));
    }
}