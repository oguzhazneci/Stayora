namespace Stayora.Dtos.SiteDtos;

public record StayFilterCatalog(IReadOnlyList<FilterOption> Districts, IReadOnlyList<FilterOption> Categories, IReadOnlyList<FilterOption> Amenities);