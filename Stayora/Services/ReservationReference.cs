namespace Stayora.Services;

public static class ReservationReference
{
    // The last 8 hex digits of the ObjectId come from its counter, so they differ between reservations created close together; the full id stays the real key.
    public static string For(string reservationId) => reservationId.Length >= 8 ? $"SY-{reservationId[^8..].ToUpperInvariant()}" : $"SY-{reservationId.ToUpperInvariant()}";
}
