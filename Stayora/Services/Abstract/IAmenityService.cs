using Stayora.Dtos;
using Stayora.Dtos.AmenityDtos;

namespace Stayora.Services.Abstract;

public interface IAmenityService
{
    Task<List<ResultAmenityDto>> GetAllAmenitiesAsync();
    Task<GetByIdAmenityDto?> GetByIdAmenityAsync(string id);
    Task CreateAmenityAsync(CreateAmenityDto createAmenityDto);
    Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto);
    Task<DeletionResult> DeleteAmenityAsync(string id);
    Task<bool> SetActiveAsync(string id, bool isActive);
}