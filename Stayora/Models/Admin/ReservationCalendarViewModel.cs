using Stayora.Dtos.ReservationDtos;

namespace Stayora.Models.Admin;

public class ReservationCalendarViewModel
{
    public const int UpcomingDays = 7;

    public ReservationCalendarViewModel(DateOnly month, DateOnly today, IReadOnlyList<DateOnly> days, IEnumerable<ReservationListItemDto> monthReservations, IEnumerable<ReservationListItemDto> upcomingReservations)
    {
        Month = month;
        Today = today;
        Days = days;
        Movements = CalendarMovement.From(monthReservations, days[0], days[^1]).ToLookup(x => x.Date);
        Upcoming = CalendarMovement.From(upcomingReservations, today, today.AddDays(UpcomingDays - 1)).GroupBy(x => x.Date).ToList();
    }

    public DateOnly Month { get; }
    public DateOnly Today { get; }
    public IReadOnlyList<DateOnly> Days { get; }
    public ILookup<DateOnly, CalendarMovement> Movements { get; }
    public IReadOnlyList<IGrouping<DateOnly, CalendarMovement>> Upcoming { get; }

    public static IReadOnlyList<DateOnly> GridDays(DateOnly month, DayOfWeek firstDayOfWeek)
    {
        var offset = ((int)month.DayOfWeek - (int)firstDayOfWeek + 7) % 7;
        var weeks = (offset + DateTime.DaysInMonth(month.Year, month.Month) + 6) / 7;
        var start = month.AddDays(-offset);
        return Enumerable.Range(0, weeks * 7).Select(start.AddDays).ToList();
    }
}