using Stayora.Entities;

namespace Stayora.Services;

public static class ReservationRules
{
    private static readonly Dictionary<ReservationStatus, ReservationStatus[]> Transitions = new()
    {
        [ReservationStatus.Pending] = [ReservationStatus.Confirmed, ReservationStatus.Cancelled],
        [ReservationStatus.Confirmed] = [ReservationStatus.Completed, ReservationStatus.Cancelled],
        [ReservationStatus.Completed] = [],
        [ReservationStatus.Cancelled] = []
    };

    public static IReadOnlyList<ReservationStatus> NextStatuses(ReservationStatus current) => Transitions.TryGetValue(current, out var next) ? next : [];

    public static bool CanChange(ReservationStatus current, ReservationStatus target) => NextStatuses(current).Contains(target);

    // Guests leave on the morning of check-out, so the check-out day itself counts.
    public static bool AwaitsCompletion(ReservationStatus status, DateTime checkOutDate, DateOnly today) => status == ReservationStatus.Confirmed && DateOnly.FromDateTime(checkOutDate) <= today;

    // Nights are the days d with check-in <= d < check-out; this counts those that fall within [first, last].
    public static int NightsWithin(DateOnly checkIn, DateOnly checkOut, DateOnly first, DateOnly last) => Math.Max(0, Math.Min(checkOut.DayNumber, last.DayNumber + 1) - Math.Max(checkIn.DayNumber, first.DayNumber));

    public static PaymentStatus PaymentFor(ReservationStatus status, PaymentStatus current) => status switch
    {
        ReservationStatus.Pending => PaymentStatus.Unpaid,
        ReservationStatus.Cancelled => current == PaymentStatus.Paid ? PaymentStatus.Refunded : PaymentStatus.Unpaid,
        _ => PaymentStatus.Paid
    };
}