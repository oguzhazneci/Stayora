using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.CityDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class CityService : ICityService
{
    private readonly IMongoCollection<City> _cityCollection;
    private readonly IMapper _mapper;

    public CityService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _cityCollection = database.GetCollection<City>(settings.Value.CityCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultCityDto>> GetAllCitiesAsync()
    {
        var values = await _cityCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultCityDto>>(values);
    }

    public async Task<GetByIdCityDto?> GetByIdCityAsync(string id)
    {
        var value = await _cityCollection.Find(x => x.CityId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdCityDto?>(value);
    }

    public async Task CreateCityAsync(CreateCityDto createCityDto)
    {
        var city = _mapper.Map<City>(createCityDto);
        await _cityCollection.InsertOneAsync(city);
    }

    public async Task<bool> UpdateCityAsync(UpdateCityDto updateCityDto)
    {
        var city = _mapper.Map<City>(updateCityDto);
        var result = await _cityCollection.ReplaceOneAsync(x => x.CityId == updateCityDto.CityId, city);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteCityAsync(string id)
    {
        var result = await _cityCollection.DeleteOneAsync(x => x.CityId == id);
        return result.DeletedCount > 0;
    }
    public async Task<long> CountAsync()
    {
        return await _cityCollection.CountDocumentsAsync(x => true);
    }
}