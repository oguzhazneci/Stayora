using Microsoft.AspNetCore.Mvc;
using Stayora.Models.Admin;

namespace Stayora.ViewComponents;

public class AdminSidebarViewComponent : ViewComponent
{
    private const string DashboardIcon = "<rect x='3.5' y='3.5' width='7' height='8' rx='1.5'/><rect x='13.5' y='3.5' width='7' height='5' rx='1.5'/><rect x='3.5' y='14.5' width='7' height='6' rx='1.5'/><rect x='13.5' y='11.5' width='7' height='9' rx='1.5'/>";
    private const string CategoryIcon = "<path d='M3.5 12.5v-8a1 1 0 0 1 1-1h8l8 8-9 9z'/><circle cx='8' cy='8' r='1.5'/>";
    private const string DistrictIcon = "<path d='M12 20.5s-6-5.4-6-10.5a6 6 0 0 1 12 0c0 5.1-6 10.5-6 10.5z'/><circle cx='12' cy='10' r='2.2'/>";
    private const string HouseIcon = "<circle cx='8' cy='15' r='4'/><path d='m11 12 8.5-8.5M16 7l2 2M14 9l2 2'/>";
    private const string AmenityIcon = "<path d='M12 3.5l1.8 4.7 4.7 1.8-4.7 1.8L12 16.5l-1.8-4.7L5.5 10l4.7-1.8z'/><path d='M18 15l.8 2 2 .8-2 .7-.8 2-.7-2-2-.7 2-.8z'/>";
    private const string ReviewIcon = "<path d='M4 5.5h16v10.5H9.5L5 19.5V16H4z'/><path d='M8.5 9.5h7M8.5 12.5h4.5'/>";

    public IViewComponentResult Invoke()
    {
        var currentController = RouteData.Values["controller"]?.ToString();

        AdminMenuItem Item(string labelKey, string controller, string action, string icon) => new(labelKey, controller, action, icon, string.Equals(controller, currentController, StringComparison.OrdinalIgnoreCase));

        var menu = new List<AdminMenuGroup>
        {
            new("Nav.Accommodation", [Item("Nav.Houses", "House", "HouseList", HouseIcon), Item("Nav.Categories", "Category", "CategoryList", CategoryIcon), Item("Nav.Districts", "District", "DistrictList", DistrictIcon), Item("Nav.Amenities", "Amenity", "AmenityList", AmenityIcon)]),
            new("Nav.General", [Item("Nav.Dashboard", "Dashboard", "Index", DashboardIcon)]),
            new("Nav.Accommodation", [Item("Nav.Categories", "Category", "CategoryList", CategoryIcon), Item("Nav.Districts", "District", "DistrictList", DistrictIcon), Item("Nav.Amenities", "Amenity", "AmenityList", AmenityIcon)]),
            new("Nav.Guests", [Item("Nav.Reviews", "Review", "ReviewList", ReviewIcon)])
        };

        return View(menu);
    }
}