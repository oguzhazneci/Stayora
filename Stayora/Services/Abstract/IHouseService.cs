using Stayora.Dtos;
using Stayora.Dtos.HouseDtos;

namespace Stayora.Services.Abstract;

public interface IHouseService
{
    Task<List<HouseListItemDto>> GetHouseListAsync(HouseListQuery query);
    Task<GetByIdHouseDto?> GetByIdHouseAsync(string id);
    Task CreateHouseAsync(CreateHouseDto createHouseDto);
    Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto);
    Task<DeletionResult> DeleteHouseAsync(string id);
    Task<bool> SetActiveAsync(string id, bool isActive);
    Task<bool> SetFeaturedAsync(string id, bool isFeatured);
}