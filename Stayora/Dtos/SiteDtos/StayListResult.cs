namespace Stayora.Dtos.SiteDtos;

public record StayListResult(StayListQuery Query, IReadOnlyList<StayCardDto> Stays, int TotalCount, int PageCount, int? Nights, string? DateErrorKey, IReadOnlyList<FilterOption> Districts, IReadOnlyList<FilterOption> Categories, IReadOnlyList<FilterOption> Amenities, IReadOnlyList<StayMapPoint> MapPoints, int MissingLocationCount);