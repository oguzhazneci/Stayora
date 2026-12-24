using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;

namespace Stayora.Dtos.SiteDtos;

public record StayDetailQuery
{
    public DateOnly? CheckIn { get; set; }
    public DateOnly? CheckOut { get; set; }
    public int? Guests { get; set; }
    public string? Month { get; set; }

    public QueryString ToQueryString()
    {
        var builder = new QueryBuilder();
        if (CheckIn is { } checkIn) builder.Add(nameof(CheckIn), checkIn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (CheckOut is { } checkOut) builder.Add(nameof(CheckOut), checkOut.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (Guests is { } guests) builder.Add(nameof(Guests), guests.ToString(CultureInfo.InvariantCulture));
        if (Month is not null) builder.Add(nameof(Month), Month);
        return builder.ToQueryString();
    }
}