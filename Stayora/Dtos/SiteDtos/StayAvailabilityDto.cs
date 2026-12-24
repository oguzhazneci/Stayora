namespace Stayora.Dtos.SiteDtos;

public record BookedRange(DateOnly CheckIn, DateOnly CheckOut);

public record StayQuoteDto(DateOnly CheckIn, DateOnly CheckOut, int Nights, decimal Total);

public record StayAvailabilityDto(DateOnly Today, DateOnly Month, DateOnly FirstMonth, DateOnly LastMonth, IReadOnlyList<BookedRange> Booked)
{
    public bool CanGoBack => Month > FirstMonth;
    public bool CanGoForward => Month.AddMonths(1) < LastMonth;

    public bool IsBooked(DateOnly night) => Booked.Any(r => r.CheckIn <= night && night < r.CheckOut);
}