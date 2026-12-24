using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public record DistrictTileDto(string DistrictId, LocalizedText Name, string? ImageUrl, int StayCount, decimal? MinPrice);

public record CategoryTileDto(string CategoryId, LocalizedText Name, string? Icon, int StayCount);

public record HomePageDto(IReadOnlyList<FilterOption> SearchDistricts, IReadOnlyList<DistrictTileDto> Districts, IReadOnlyList<CategoryTileDto> Categories, IReadOnlyList<StayCardDto> Featured, IReadOnlyList<ReviewQuoteDto> Reviews);