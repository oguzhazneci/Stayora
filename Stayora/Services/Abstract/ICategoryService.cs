using Stayora.Dtos.CategoryDtos;

namespace Stayora.Services.Abstract;

public interface ICategoryService
{
    Task<List<ResultCategoryDto>> GetAllCategoriesAsync();
    Task<GetByIdCategoryDto?> GetByIdCategoryAsync(string id);
    Task CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<bool> UpdateCategoryAsync(UpdateCategoryDto updateCategoryDto);
    Task<bool> DeleteCategoryAsync(string id);
    Task<long> CountAsync();
}