using Stayora.Dtos.ReservationDtos;

namespace Stayora.Models.Admin;

public record CalendarMovement(DateOnly Date, bool IsCheckIn, ReservationListItemDto Reservation)
{
    public static IEnumerable<CalendarMovement> From(IEnumerable<ReservationListItemDto> reservations, DateOnly first, DateOnly last) => reservations.SelectMany(r => new[] { new CalendarMovement(DateOnly.FromDateTime(r.CheckOutDate), false, r), new CalendarMovement(DateOnly.FromDateTime(r.CheckInDate), true, r) }).Where(x => x.Date >= first && x.Date <= last).OrderBy(x => x.Date).ThenBy(x => x.IsCheckIn);
}