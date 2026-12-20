using AutoMapper;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Stayora.Dtos.CategoryDtos;
using Stayora.Entities;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class CategoryService : ICategoryService
{
    private readonly IMongoCollection<Category> _categoryCollection;
    private readonly IMapper _mapper;

    public CategoryService(IMongoDatabase database, IOptions<MongoDbSettings> settings, IMapper mapper)
    {
        _categoryCollection = database.GetCollection<Category>(settings.Value.CategoryCollectionName);
        _mapper = mapper;
    }

    public async Task<List<ResultCategoryDto>> GetAllCategoriesAsync()
    {
        var values = await _categoryCollection.Find(x => true).SortBy(x => x.CategoryName.Tr).ToListAsync();
        return _mapper.Map<List<ResultCategoryDto>>(values);
    }

    public async Task<GetByIdCategoryDto?> GetByIdCategoryAsync(string id)
    {
        var value = await _categoryCollection.Find(x => x.CategoryId == id).FirstOrDefaultAsync();
        return _mapper.Map<GetByIdCategoryDto?>(value);
    }

    public async Task CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        var category = _mapper.Map<Category>(createCategoryDto);
        await _categoryCollection.InsertOneAsync(category);
    }

    public async Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto)
    {
        var category = _mapper.Map<Category>(updateCategoryDto);
        var result = await _categoryCollection.ReplaceOneAsync(x => x.CategoryId == updateCategoryDto.CategoryId, category);
        return result.MatchedCount > 0;
    }

    public async Task<bool> DeleteCategoryAsync(string id)
    {
        var result = await _categoryCollection.DeleteOneAsync(x => x.CategoryId == id);
        return result.DeletedCount > 0;
    }
    public async Task<long> CountAsync()
    {
        return await _categoryCollection.CountDocumentsAsync(x => true);
    }
}