using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;

namespace Stayora.Dtos.SiteDtos;

public enum StaySort { Recommended, PriceLow, PriceHigh, Rating, Newest }

public record StayListQuery
{
    public const int MaxGuests = 16;
    public const int PageSize = 9;

    public string? DistrictId { get; set; }
    public string? CategoryId { get; set; }
    public DateOnly? CheckIn { get; set; }
    public DateOnly? CheckOut { get; set; }
    public int? Guests { get; set; }
    public int? MinPrice { get; set; }
    public int? MaxPrice { get; set; }
    public List<string> AmenityIds { get; set; } = [];
    public double? MinRating { get; set; }
    public StaySort Sort { get; set; }
    public int Page { get; set; } = 1;
    public bool Map { get; set; }

    public bool HasFilters => DistrictId is not null || CategoryId is not null || CheckIn is not null || Guests is not null || MinPrice is not null || MaxPrice is not null || AmenityIds.Count > 0 || MinRating is not null;

    public QueryString ToQueryString()
    {
        var builder = new QueryBuilder();
        void Add(string key, object? value)
        {
            if (value is not null) builder.Add(key, Convert.ToString(value, CultureInfo.InvariantCulture)!);
        }

        Add(nameof(DistrictId), DistrictId);
        Add(nameof(CategoryId), CategoryId);
        Add(nameof(CheckIn), CheckIn?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        Add(nameof(CheckOut), CheckOut?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        Add(nameof(Guests), Guests);
        Add(nameof(MinPrice), MinPrice);
        Add(nameof(MaxPrice), MaxPrice);
        foreach (var amenityId in AmenityIds) Add(nameof(AmenityIds), amenityId);
        Add(nameof(MinRating), MinRating);
        if (Sort != StaySort.Recommended) Add(nameof(Sort), Sort);
        if (Page > 1) Add(nameof(Page), Page);
        if (Map) Add(nameof(Map), "true");
        return builder.ToQueryString();
    }
}