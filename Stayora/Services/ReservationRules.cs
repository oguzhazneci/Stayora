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

    public static PaymentStatus PaymentFor(ReservationStatus status, PaymentStatus current) => status switch
    {
        ReservationStatus.Pending => PaymentStatus.Unpaid,
        ReservationStatus.Cancelled => current == PaymentStatus.Paid ? PaymentStatus.Refunded : PaymentStatus.Unpaid,
        _ => PaymentStatus.Paid
    };
}