using Stayora.Dtos;
using Stayora.Dtos.CategoryDtos;

namespace Stayora.Services.Abstract;

public interface ICategoryService
{
    Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
    Task<GetByIdCategoryDto?> GetByIdCategoryAsync(string id);
    Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);
    Task<DeletionResult> DeleteCategoryAsync(string id);
    Task<bool> SetActiveAsync(string id, bool isActive);
    Task<bool> SetFeaturedAsync(string id, bool isFeatured);
    Task<long> CountAsync();
}