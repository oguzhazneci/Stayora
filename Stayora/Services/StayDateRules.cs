using Stayora.Dtos.ReservationDtos;
using Stayora.Dtos.SiteDtos;

namespace Stayora.Services;

public enum DateProblem { Incomplete, Past, Order, TooLong, TooFar }

public static class StayDateRules
{
    public static (DateOnly? CheckIn, DateOnly? CheckOut, DateProblem? Problem) Validate(DateOnly? checkIn, DateOnly? checkOut, DateOnly today)
    {
        if (checkIn is null && checkOut is null) return (null, null, null);
        if (checkIn is not { } from || checkOut is not { } to) return (null, null, DateProblem.Incomplete);
        if (from < today) return (null, null, DateProblem.Past);

        var nights = to.DayNumber - from.DayNumber;
        if (nights < 1) return (null, null, DateProblem.Order);
        if (nights > CreateReservationDto.MaxNights) return (null, null, DateProblem.TooLong);
        if (from.DayNumber - today.DayNumber > CreateReservationDto.MaxDaysAhead) return (null, null, DateProblem.TooFar);
        return (from, to, null);
    }

    // Same half-open overlap rule as ReservationService.FindOverlapAsync.
    public static bool Overlaps(DateOnly checkIn, DateOnly checkOut, IEnumerable<BookedRange> booked) => booked.Any(r => r.CheckIn < checkOut && r.CheckOut > checkIn);
}