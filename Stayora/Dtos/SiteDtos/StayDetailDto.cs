using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public record StayDetailDto(string HouseId, LocalizedText Title, LocalizedText Description, string DistrictId, LocalizedText? DistrictName, LocalizedText? DistrictDescription, LocalizedText? CategoryName, string Address, double? Latitude, double? Longitude, decimal PricePerNight, int GuestCapacity, int BedroomCount, int BedCount, int BathroomCount, int SquareMeters, IReadOnlyList<string> Images, IReadOnlyList<FilterOption> Amenities, StayReviewsDto Reviews, IReadOnlyList<StayCardDto> Similar, StayDetailQuery Query, StayAvailabilityDto Availability, StayQuoteDto? Quote, string? QuoteErrorKey, LocalizedText? ReviewSummary)
{
    public bool HasLocation => Latitude is not null && Longitude is not null;
}