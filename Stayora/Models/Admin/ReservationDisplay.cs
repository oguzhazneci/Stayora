using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class ReservationDisplay
{
    public static string StatusLabelKey(ReservationStatus status) => $"Reservation.Status.{status}";

    public static string StatusCssClass(ReservationStatus status) => status switch
    {
        ReservationStatus.Pending => "st-badge-warning",
        ReservationStatus.Confirmed => "st-badge-active",
        ReservationStatus.Cancelled => "st-badge-danger",
        _ => "st-badge-passive"
    };

    public static string PaymentLabelKey(PaymentStatus status) => $"Reservation.Payment.{status}";

    public static string MovementIcon(bool isCheckIn) => isCheckIn ? "<path d='M10 17l5-5-5-5M15 12H3M15 4h4a1 1 0 0 1 1 1v14a1 1 0 0 1-1 1h-4'/>" : "<path d='M14 17l5-5-5-5M19 12H7M9 4H5a1 1 0 0 0-1 1v14a1 1 0 0 0 1 1h4'/>";

    public static string ActionLabelKey(ReservationStatus target) => $"Reservation.Action.{target}";

    public static string ActionCssClass(ReservationStatus target) => target switch
    {
        ReservationStatus.Confirmed => "btn-primary",
        ReservationStatus.Completed => "btn-outline-primary",
        _ => "btn-outline-danger"
    };
}