using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class DashboardController : Controller
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ICategoryService _categoryService;
    private readonly ICityService _cityService;

    public DashboardController(ICategoryService categoryService, ICityService cityService)
    {
        _categoryService = categoryService;
        _cityService = cityService;
    }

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

        var model = new DashboardViewModel(
            greeting,
            now.ToString("d MMMM yyyy, dddd", Turkish),
            await _categoryService.CountAsync(),
            await _cityService.CountAsync());

        return View(model);
    }
}