using Stayora.Dtos;
using Stayora.Dtos.DistrictDtos;

namespace Stayora.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<GetByIdDistrictDto?> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task<bool> UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
        Task<DeletionResult> DeleteDistrictAsync(string id);
        Task<bool> SetActiveAsync(string id, bool isActive);
        Task<bool> SetFeaturedAsync(string id, bool isFeatured);
        Task<long> CountAsync();
    }
}
