using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos.AmenityDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class AmenityService : IAmenityService
{
    private readonly IMongoCollection<Amenity> _amenityCollection;
    private readonly IMapper _mapper;

    public AmenityService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _amenityCollection = database.GetCollection<Amenity>(settings.Value.AmenityCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
    {
        var values = await _amenityCollection.Find(x => true).SortBy(x => x.AmenityName.Tr).ToListAsync();
        return _mapper.Map<List<ResultAmenityDto>>(values);
    }

    public async Task<GetByIdAmenityDto?> GetByIdAmenityAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        var value = await _amenityCollection.Find(x => x.AmenityId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdAmenityDto?>(value);
    }

    public async Task CreateAmenityAsync(CreateAmenityDto createAmenityDto)
    {
        await _amenityCollection.InsertOneAsync(_mapper.Map<Amenity>(createAmenityDto));
    }

    public async Task<bool> UpdateAmenityAsync(UpdateAmenityDto updateAmenityDto)
    {
        if (!ObjectId.TryParse(updateAmenityDto.AmenityId, out _)) return false;
        var result = await _amenityCollection.ReplaceOneAsync(x => x.AmenityId == updateAmenityDto.AmenityId, _mapper.Map<Amenity>(updateAmenityDto));
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteAmenityAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        return result.DeletedCount > 0;
    }
}