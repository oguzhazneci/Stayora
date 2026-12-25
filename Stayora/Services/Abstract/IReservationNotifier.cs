namespace Stayora.Services.Abstract;

public enum ReservationEmail { RequestReceived, AdminNewRequest, Confirmed, Cancelled }

public record ReservationEmailJob(ReservationEmail Kind, string ReservationId);

public interface IReservationNotifier
{
    // Returns immediately: the e-mail is sent in the background, so a slow or failing mail server never blocks a booking or a status change.
    void Notify(ReservationEmail kind, string reservationId);
}
