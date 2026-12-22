using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using Stayora.Dtos;
using Stayora.Dtos.CategoryDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class CategoryService : ICategoryService
{
    private readonly IMongoCollection<Category> _categoryCollection;
    private readonly IMongoCollection<House> _houseCollection;
    private readonly IMapper _mapper;

    public CategoryService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _categoryCollection = database.GetCollection<Category>(settings.Value.CategoryCollectionName);
        _houseCollection = database.GetCollection<House>(settings.Value.HouseCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
    {
        var values = await _categoryCollection.Find(x => true).SortBy(x => x.CategoryName.Tr).ToListAsync();
        var usage = await _houseCollection.Aggregate().Group(x => x.CategoryId, g => new { CategoryId = g.Key, Count = g.Count() }).ToListAsync();
        var counts = usage.ToDictionary(x => x.CategoryId, x => x.Count);

        var result = _mapper.Map<List<ResultCategoryDto>>(values);
        result.ForEach(x => x.HouseCount = counts.GetValueOrDefault(x.CategoryId));
        return result;
    }

    public async Task<GetByIdCategoryDto?> GetByIdCategoryAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return null;
        var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdCategoryDto?>(value);
    }

    public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        await _categoryCollection.InsertOneAsync(_mapper.Map<Category>(createCategoryDto));
    }

    public async Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
    {
        if (!ObjectId.TryParse(updateCategoryDto.CategoryId, out _)) return false;
        var result = await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, _mapper.Map<Category>(updateCategoryDto));
        return result.MatchedCount > 0;
    }

    public async Task<DeletionResult> DeleteCategoryAsync(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return DeletionResult.NotFound;

        var usage = await _houseCollection.CountDocumentsAsync(x => x.CategoryId == id);
        if (usage > 0) return DeletionResult.InUse(usage);

        var result = await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        return result.DeletedCount > 0 ? DeletionResult.Deleted : DeletionResult.NotFound;
    }

    public async Task<bool> SetActiveAsync(string id, bool isActive)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _categoryCollection.UpdateOneAsync(x => x.CategoryId == id, Builders<Category>.Update.Set(x => x.IsActive, isActive));
        return result.MatchedCount > 0;
    }

    public async Task<bool> SetFeaturedAsync(string id, bool isFeatured)
    {
        if (!ObjectId.TryParse(id, out _)) return false;
        var result = await _categoryCollection.UpdateOneAsync(x => x.CategoryId == id, Builders<Category>.Update.Set(x => x.IsFeatured, isFeatured));
        return result.MatchedCount > 0;
    }

    public async Task<long> CountAsync()
    {
        return await _categoryCollection.CountDocumentsAsync(x => true);
    }
}