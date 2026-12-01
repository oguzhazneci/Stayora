using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.HouseDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class HouseService : IHouseService
{
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public HouseService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultHouseDto>> GetAllHousesAsync()
    {
        var values = await _houseCollection.Find(x => true).ToListAsync();
        return _mapper.Map<List<ResultHouseDto>>(values);
    }

    public async Task<GetByIdHouseDto?> GetByIdHouseAsync(string id)
    {
        var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdHouseDto?>(value);
    }

    public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
    {
        var house = _mapper.Map<House>(createHouseDto);
        await _houseCollection.InsertOneAsync(house);
    }

    public async Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
    {
        // Mevcut belge okunur; DTO'da olmayan alanlar (CreatedDate) bu nesnede korunur
        var existing = await _houseCollection.Find(x => x.HouseId == updateHouseDto.HouseId).FirstOrDefaultAsync();
        if (existing is null)
            return;

        _mapper.Map(updateHouseDto, existing);
        await _houseCollection.ReplaceOneAsync(x => x.HouseId == existing.HouseId, existing);
    }

    public async Task DeleteHouseAsync(string id)
    {
        await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
    }
}