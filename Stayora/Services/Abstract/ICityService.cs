using Stayora.Dtos.CityDtos;

namespace Stayora.Services.Abstract;

public interface ICityService
{
    Task<List<ResultCityDto>> GetAllCitiesAsync();
    Task<GetByIdCityDto?> GetByIdCityAsync(string id);
    Task CreateCityAsync(CreateCityDto createCityDto);
    Task<bool> UpdateCityAsync(UpdateCityDto updateCityDto);
    Task<bool> DeleteCityAsync(string id);
    Task<long> CountAsync();
}