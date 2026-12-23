using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Stayora.Infrastructure;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class CalendarController(IReservationService reservationService) : AdminBaseController
{
    public async Task<IActionResult> Index(int? year, int? month)
    {
        var today = MilanTime.Today;
        var shown = year is >= 2000 and <= 2100 && month is >= 1 and <= 12 ? new DateOnly(year.Value, month.Value, 1) : new DateOnly(today.Year, today.Month, 1);
        var days = ReservationCalendarViewModel.GridDays(shown, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);

        var monthReservations = await reservationService.GetMovementsAsync(days[0], days[^1]);
        var upcomingReservations = await reservationService.GetMovementsAsync(today, today.AddDays(ReservationCalendarViewModel.UpcomingDays - 1));
        return View(new ReservationCalendarViewModel(shown, today, days, monthReservations, upcomingReservations));
    }
}