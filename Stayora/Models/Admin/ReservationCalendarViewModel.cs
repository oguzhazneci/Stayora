using Stayora.Dtos.ReservationDtos;

namespace Stayora.Models.Admin;

public record CalendarMovement(DateOnly Date, bool IsCheckIn, ReservationListItemDto Reservation);

public class ReservationCalendarViewModel
{
    public const int UpcomingDays = 7;

    public ReservationCalendarViewModel(DateOnly month, DateOnly today, IReadOnlyList<DateOnly> days, IEnumerable<ReservationListItemDto> monthReservations, IEnumerable<ReservationListItemDto> upcomingReservations)
    {
        Month = month;
        Today = today;
        Days = days;
        Movements = ToMovements(monthReservations, days[0], days[^1]).ToLookup(x => x.Date);
        Upcoming = ToMovements(upcomingReservations, today, today.AddDays(UpcomingDays - 1)).GroupBy(x => x.Date).ToList();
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

    // Departures come before arrivals on the same day: guests leave in the morning, new guests arrive later.
    private static IEnumerable<CalendarMovement> ToMovements(IEnumerable<ReservationListItemDto> reservations, DateOnly first, DateOnly last) => reservations.SelectMany(r => new[] { new CalendarMovement(DateOnly.FromDateTime(r.CheckOutDate), false, r), new CalendarMovement(DateOnly.FromDateTime(r.CheckInDate), true, r) }).Where(x => x.Date >= first && x.Date <= last).OrderBy(x => x.Date).ThenBy(x => x.IsCheckIn);
}