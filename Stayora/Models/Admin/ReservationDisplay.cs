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
}