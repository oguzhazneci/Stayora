using Stayora.Dtos.SiteDtos;

namespace Stayora.Services.Abstract;

public interface IStayCatalogService
{
    Task<HomePageDto> GetHomeAsync();
    Task<StayListResult> GetStayListAsync(StayListQuery query);
    Task<StayDetailDto?> GetStayDetailAsync(string id, StayDetailQuery query);
    Task<BookingSummaryDto?> GetBookingSummaryAsync(string id, StayDetailQuery query);
    Task<IReadOnlyList<StayCardDto>> GetStayCardsAsync(IReadOnlyList<string> ids);
    Task<IReadOnlyList<string>> GetActiveStayIdsAsync();
    Task<StayFilterCatalog> GetFilterCatalogAsync();
}