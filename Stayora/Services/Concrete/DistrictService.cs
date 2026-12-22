using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.DistrictDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;
using DeletionResult = Stayora.Dtos.DeletionResult;

namespace Stayora.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMongoCollection<House> _houseCollection;
        private readonly string _reservationCollectionName;
        private readonly IMapper _mapper;
        public DistrictService(IMongoDatabase database, IMapper mapper, IOptions<MongoDbSettings> settings)
        {
            _districtCollection = database.GetCollection<District>(settings.Value.DistrictCollectionName);
            _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
            _reservationCollectionName = settings.Value.ReservationCollectionName;
            _mapper = mapper;
        }
        public async Task<long> CountAsync()
        {
            return await _districtCollection.CountDocumentsAsync(x => true);
        }

        public async Task CreateDistrictAsync(CreateDistrictDto createDistrictDto)
        {
            await _districtCollection.InsertOneAsync(_mapper.Map<District>(createDistrictDto));
        }


        public async Task<bool> SetActiveAsync(string id, bool isActive)
        {
            if (!ObjectId.TryParse(id, out _)) return false;
            var result = await _districtCollection.UpdateOneAsync(x => x.DistrictId == id, Builders<District>.Update.Set(x => x.IsActive, isActive));
            return result.MatchedCount > 0;
        }

        public async Task<bool> SetFeaturedAsync(string id, bool isFeatured)
        {
            if (!ObjectId.TryParse(id, out _)) return false;
            var result = await _districtCollection.UpdateOneAsync(x => x.DistrictId == id, Builders<District>.Update.Set(x => x.IsFeatured, isFeatured));
            return result.MatchedCount > 0;
        }

        public async Task<DeletionResult> DeleteDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return DeletionResult.NotFound;

            var usage = await _houseCollection.CountDocumentsAsync(x => x.DistrictId == id);
            if (usage > 0) return DeletionResult.InUse(usage);

            var result = await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
            return result.DeletedCount > 0 ? DeletionResult.Deleted : DeletionResult.NotFound;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).SortBy(x => x.DistrictName.Tr).ToListAsync();
            var statistics = (await GetStatisticsAsync()).ToDictionary(x => x.DistrictId);

            var result = _mapper.Map<List<ResultDistrictDto>>(values);
            foreach (var item in result)
            {
                if (!statistics.TryGetValue(item.DistrictId, out var s)) continue;
                item.HouseCount = s.HouseCount;
                item.AveragePrice = s.AveragePrice;
                item.Revenue = s.Revenue;
            }
            return result;
        }

        private async Task<List<DistrictStatisticsDto>> GetStatisticsAsync()
        {
            const string addKey = "{ $addFields: { HouseKey: { $toString: '$_id' } } }";
            var lookup = $"{{ $lookup: {{ from: '{_reservationCollectionName}', localField: 'HouseKey', foreignField: 'HouseId', as: 'Reservations' }} }}";
            const string group = "{ $group: { _id: '$DistrictId', HouseCount: { $sum: 1 }, AveragePrice: { $avg: '$PricePerNight' }, Revenue: { $sum: { $sum: { $map: { input: { $filter: { input: '$Reservations', cond: { $eq: ['$$this.Status', 'Completed'] } } }, in: '$$this.TotalPrice' } } } } } }";
            const string project = "{ $project: { HouseCount: 1, AveragePrice: { $toDecimal: '$AveragePrice' }, Revenue: { $toDecimal: '$Revenue' } } }";

            return await _houseCollection.Aggregate().AppendStage<BsonDocument>(addKey).AppendStage<BsonDocument>(lookup).AppendStage<BsonDocument>(group).AppendStage<DistrictStatisticsDto>(project).ToListAsync();
        }
        public async Task<GetByIdDistrictDto?> GetByIdDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
            {
                return null;
            }
            var value = await _districtCollection.Find(x => x.DistrictId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetByIdDistrictDto?>(value);
        }

        public async Task<bool> UpdateDistrictAsync(UpdateDistrictDto updateDistrictDto)
        {
            if (!ObjectId.TryParse(updateDistrictDto.DistrictId, out _))
            {
                return false;
            }
            var result = await _districtCollection.ReplaceOneAsync(x => x.DistrictId == updateDistrictDto.DistrictId, _mapper.Map<District>(updateDistrictDto));
            return result.MatchedCount > 0;
        }
    }
}
