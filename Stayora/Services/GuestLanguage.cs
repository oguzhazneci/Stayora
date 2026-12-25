namespace Stayora.Services;

public static class GuestLanguage
{
    public static readonly string[] Supported = ["tr", "en", "it"];

    // Reservations created by an admin have no booking language, so the guest's country decides.
    public static string Resolve(string? bookingLanguage, string? country)
    {
        if (bookingLanguage is not null && Supported.Contains(bookingLanguage)) return bookingLanguage;
        return country switch { "TR" => "tr", "IT" => "it", _ => "en" };
    }
}
