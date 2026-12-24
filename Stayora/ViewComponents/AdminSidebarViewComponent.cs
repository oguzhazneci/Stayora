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
    private const string CustomerIcon = "<circle cx='9' cy='8' r='3.5'/><path d='M3 19.5c.6-3.4 3-5.5 6-5.5s5.4 2.1 6 5.5'/><path d='M15.5 4.8a3.5 3.5 0 0 1 0 6.4M18 14.4c1.6.8 2.7 2.6 3 5.1'/>";
    private const string ReviewIcon = "<path d='M4 5.5h16v10.5H9.5L5 19.5V16H4z'/><path d='M8.5 9.5h7M8.5 12.5h4.5'/>";
    private const string ReservationIcon = "<rect x='3.5' y='5' width='17' height='15.5' rx='2'/><path d='M3.5 9.5h17M8 3v4M16 3v4'/><path d='m9 15 2 2 4-4'/>";
    private const string CalendarIcon = "<rect x='3.5' y='5' width='17' height='15.5' rx='2'/><path d='M3.5 9.5h17M8 3v4M16 3v4M7.5 13h2M11 13h2M14.5 13h2M7.5 16.5h2M11 16.5h2'/>";
    private const string AiIcon = "<rect x='4.5' y='8' width='15' height='11.5' rx='3'/><path d='M12 4.5V8M9.5 12.5v1.5M14.5 12.5v1.5M9.5 16.5h5'/>";
    private const string InsightIcon = "<path d='M4 5.5h16v10.5H9.5L5 19.5V16H4z'/><path d='m8.5 12 2-2 2 1.5 3-3'/>";

    public IViewComponentResult Invoke()
    {
        var currentController = RouteData.Values["controller"]?.ToString();

        AdminMenuItem Item(string labelKey, string controller, string action, string icon) => new(labelKey, controller, action, icon, string.Equals(controller, currentController, StringComparison.OrdinalIgnoreCase));

        var menu = new List<AdminMenuGroup>
        {
            new("Nav.General", [Item("Nav.Dashboard", "Dashboard", "Index", DashboardIcon), Item("Nav.Ai", "Ai", "Index", AiIcon)]),
            new("Nav.Accommodation", [Item("Nav.Houses", "House", "HouseList", HouseIcon), Item("Nav.Categories", "Category", "CategoryList", CategoryIcon), Item("Nav.Districts", "District", "DistrictList", DistrictIcon), Item("Nav.Amenities", "Amenity", "AmenityList", AmenityIcon)]),
            new("Nav.Operations", [Item("Nav.Reservations", "Reservation", "ReservationList", ReservationIcon), Item("Nav.Calendar", "Calendar", "Index", CalendarIcon)]),
            new("Nav.Guests", [Item("Nav.Customers", "Customer", "CustomerList", CustomerIcon), Item("Nav.Reviews", "Review", "ReviewList", ReviewIcon), Item("Nav.ReviewInsights", "ReviewInsight", "Index", InsightIcon)])
        };

        return View(menu);
    }
}