using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.AmenityDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;
using DeletionResult = Stayora.Dtos.DeletionResult;

namespace Stayora.Services.Concrete;

public class AmenityService : IAmenityService
{
    private readonly IMongoCollection<Amenity> _amenityCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public AmenityService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _amenityCollection = database.GetCollection<Amenity>(settings.Value.AmenityCollectionName);
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultAmenityDto>> GetAllAmenitiesAsync()
    {
        var values = await _amenityCollection.Find(x => true).SortBy(x => x.AmenityName.Tr).ToListAsync();
        var usage = await _houseCollection.Aggregate().AppendStage<BsonDocument>("{ $unwind: '$AmenityIds' }").AppendStage<BsonDocument>("{ $group: { _id: '$AmenityIds', Count: { $sum: 1 } } }").ToListAsync();
        var counts = usage.ToDictionary(x => x["_id"].ToString(), x => x["Count"].AsInt32);

        var result = _mapper.Map<List<ResultAmenityDto>>(values);
        result.ForEach(x => x.HouseCount = counts.GetValueOrDefault(x.AmenityId));
        return result;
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


    public async Task<bool> SetActiveAsync(string id, bool isActive)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _amenityCollection.UpdateOneAsync(x => x.AmenityId == id, Builders<Amenity>.Update.Set(x => x.IsActive, isActive));
        return result.MatchedCount > 0;
    }

    public async Task<DeletionResult> DeleteAmenityAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return DeletionResult.NotFound;

        var usage = await _houseCollection.CountDocumentsAsync(x => x.AmenityIds.Contains(id));
        if (usage > 0) return DeletionResult.InUse(usage);

        var result = await _amenityCollection.DeleteOneAsync(x => x.AmenityId == id);
        return result.DeletedCount > 0 ? DeletionResult.Deleted : DeletionResult.NotFound;
    }
}