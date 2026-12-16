using Stayora.Dtos.DistrictDtos;

namespace Stayora.Services.Abstract
{
    public interface IDistrictService
    {
        Task<List<ResultDistrictDto>> GetAllDistrictsAsync();
        Task<GetByIdDistrictDto?> GetByIdDistrictAsync(string id);
        Task CreateDistrictAsync(CreateDistrictDto createDistrictDto);
        Task<bool> UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto);
        Task<bool> DeleteDistrictAsync(string id);
        Task<long> CountAsync();
    }
}
