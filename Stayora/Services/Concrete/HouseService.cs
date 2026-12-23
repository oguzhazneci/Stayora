using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class HouseService : IHouseService
{
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMongoCollection<Reservation> _reservationCollection;
    private readonly string _categoryCollectionName;
    private readonly string _districtCollectionName;
    private readonly IMapper _mapper;

    public HouseService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _reservationCollection = database.GetCollection<Reservation>(settings.Value.ReservationCollectionName);
        _categoryCollectionName = settings.Value.CategoryCollectionName;
        _districtCollectionName = settings.Value.DistrictCollectionName;
        _mapper = mapper;
    }

    public async Task<List<HouseListItemDto>> GetHouseListAsync(HouseListQuery query)
    {
        var builder = Builders<House>.Filter;
        var filter = builder.Empty;
        if (query.CategoryId is { } categoryId && ObjectId.TryParse(categoryId, out _)) filter &= builder.Eq(x => x.CategoryId, categoryId);
        if (query.DistrictId is { } districtId && ObjectId.TryParse(districtId, out _)) filter &= builder.Eq(x => x.DistrictId, districtId);
        filter &= query.Status switch { HouseStatusFilter.Active => builder.Eq(x => x.IsActive, true), HouseStatusFilter.Passive => builder.Eq(x => x.IsActive, false), HouseStatusFilter.Featured => builder.Eq(x => x.IsFeatured, true), _ => builder.Empty };

        var categoryLookup = $"{{ $lookup: {{ from: '{_categoryCollectionName}', localField: 'CategoryId', foreignField: '_id', as: 'Category' }} }}";
        var districtLookup = $"{{ $lookup: {{ from: '{_districtCollectionName}', localField: 'DistrictId', foreignField: '_id', as: 'District' }} }}";
        var reservationLookup = $"{{ $lookup: {{ from: '{_reservationCollection.CollectionNamespace.CollectionName}', localField: '_id', foreignField: 'HouseId', as: 'Reservations' }} }}";
        const string project = "{ $project: { Title: 1, PricePerNight: 1, GuestCapacity: 1, BedroomCount: 1, ImageUrl: 1, IsActive: 1, IsFeatured: 1, CategoryName: { $first: '$Category.CategoryName' }, DistrictName: { $first: '$District.DistrictName' }, ReservationCount: { $size: '$Reservations' } } }";

        return await _houseCollection.Aggregate().Match(filter).SortBy(x => x.Title.Tr).AppendStage<BsonDocument>(categoryLookup).AppendStage<BsonDocument>(districtLookup).AppendStage<BsonDocument>(reservationLookup).AppendStage<HouseListItemDto>(project).ToListAsync();
    }

    public async Task<GetByIdHouseDto?> GetByIdHouseAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        var value = await _houseCollection.Find(x => x.HouseId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdHouseDto?>(value);
    }

    public async Task CreateHouseAsync(CreateHouseDto createHouseDto)
    {
        await _houseCollection.InsertOneAsync(_mapper.Map<House>(createHouseDto));
    }

    public async Task<bool> UpdateHouseAsync(UpdateHouseDto updateHouseDto)
    {
        if (!ObjectId.TryParse(updateHouseDto.HouseId, out _)) return false;

        // Load the existing document first so fields that are not on the form (CreatedDate) are preserved.
        var existing = await _houseCollection.Find(x => x.HouseId == updateHouseDto.HouseId).FirstOrDefaultAsync();
        if (existing is null) return false;

        _mapper.Map(updateHouseDto, existing);
        var result = await _houseCollection.ReplaceOneAsync(x => x.HouseId == existing.HouseId, existing);
        return result.MatchedCount > 0;
    }

    public async Task<DeletionResult> DeleteHouseAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return DeletionResult.NotFound;

        // Cancelled reservations count too: they are part of the booking history.
        var usage = await _reservationCollection.CountDocumentsAsync(x => x.HouseId == id);
        if (usage > 0) return DeletionResult.InUse(usage);

        var result = await _houseCollection.DeleteOneAsync(x => x.HouseId == id);
        return result.DeletedCount > 0 ? DeletionResult.Deleted : DeletionResult.NotFound;
    }

    public async Task<bool> SetActiveAsync(string id, bool isActive)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsActive, isActive));
        return result.MatchedCount > 0;
    }

    public async Task<bool> SetFeaturedAsync(string id, bool isFeatured)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _houseCollection.UpdateOneAsync(x => x.HouseId == id, Builders<House>.Update.Set(x => x.IsFeatured, isFeatured));
        return result.MatchedCount > 0;
    }
}