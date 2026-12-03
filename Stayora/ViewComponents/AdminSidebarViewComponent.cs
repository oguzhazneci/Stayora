using Microsoft.AspNetCore.Mvc;
using Stayora.Models.Admin;

namespace Stayora.ViewComponents;

public class AdminSidebarViewComponent : ViewComponent
{
    // Menü ikonları (SVG içeriği). Yeni bir menü öğesi eklenirken ikonu buraya eklenir.
    private const string DashboardIcon =
        "<rect x='3.5' y='3.5' width='7' height='8' rx='1.5'/><rect x='13.5' y='3.5' width='7' height='5' rx='1.5'/>" +
        "<rect x='3.5' y='14.5' width='7' height='6' rx='1.5'/><rect x='13.5' y='11.5' width='7' height='9' rx='1.5'/>";

    private const string CategoryIcon =
        "<path d='M3.5 12.5v-8a1 1 0 0 1 1-1h8l8 8-9 9z'/><circle cx='8' cy='8' r='1.5'/>";

    private const string CityIcon =
        "<path d='M12 20.5s-6-5.4-6-10.5a6 6 0 0 1 12 0c0 5.1-6 10.5-6 10.5z'/><circle cx='12' cy='10' r='2.2'/>";

    private const string ReviewIcon =
        "<path d='M4 5.5h16v10.5H9.5L5 19.5V16H4z'/><path d='M8.5 9.5h7M8.5 12.5h4.5'/>";

    public IViewComponentResult Invoke()
    {
        // Şu an hangi controller'dayız? (örneğin "Dashboard")
        var currentController = RouteData.Values["controller"]?.ToString();

        // Öğe oluştururken aktif olup olmadığını da hesaplayan yardımcı
        AdminMenuItem Item(string label, string controller, string action, string icon) =>
            new(label, controller, action, icon,
                string.Equals(controller, currentController, StringComparison.OrdinalIgnoreCase));

        var menu = new List<AdminMenuGroup>
        {
            new("Genel",
            [
                Item("Panel", "Dashboard", "Index", DashboardIcon)
            ]),
            new("Konaklama Yönetimi",
            [
                Item("Kategoriler", "Category", "CategoryList", CategoryIcon),
                Item("Şehirler", "City", "CityList", CityIcon)
            ]),
            new("Misafirler",
            [
                Item("Yorumlar", "Review", "ReviewList", ReviewIcon)
            ])
        };

        return View(menu);
    }
}