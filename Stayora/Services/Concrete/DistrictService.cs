using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos.DistrictDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete
{
    public class DistrictService : IDistrictService
    {
        private readonly IMongoCollection<District> _districtCollection;
        private readonly IMapper _mapper;
        public DistrictService(IMongoDatabase database, IMapper mapper, IOptions<MongoDbSettings> settings)
        {
            _districtCollection = database.GetCollection<District>(settings.Value.DistrictCollectionName);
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

        public async Task<bool> DeleteDistrictAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _))
            {
                return false;
            }
            var result = await _districtCollection.DeleteOneAsync(x => x.DistrictId == id);
            return result.DeletedCount > 0;
        }

        public async Task<List<ResultDistrictDto>> GetAllDistrictsAsync()
        {
            var values = await _districtCollection.Find(x => true).SortBy(x => x.DistrictName.Tr).ToListAsync();
            return _mapper.Map<List<ResultDistrictDto>>(values);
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
