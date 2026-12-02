using Microsoft.AspNetCore.Mvc;

namespace Stayora.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}