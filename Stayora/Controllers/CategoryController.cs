using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.CategoryDtos;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    public async Task<IActionResult> CategoryList()
    {
        var values = await _categoryService.GetAllCategoriesAsync();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View(new CreateCategoryDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CreateCategoryDto createCategoryDto)
    {
        // [Required] sadece "boş değil" der; anahtarın katalogda olup olmadığını burada kontrol ediyoruz
        if (!string.IsNullOrEmpty(createCategoryDto.Icon) && !CategoryIcons.IsValid(createCategoryDto.Icon))
        {
            ModelState.AddModelError(nameof(CreateCategoryDto.Icon), "Lütfen listeden geçerli bir ikon seçin.");
        }

        if (!ModelState.IsValid)
        {
            return View(createCategoryDto);
        }

        await _categoryService.CreateCategoryAsync(createCategoryDto);
        TempData["Success"] = $"“{createCategoryDto.CategoryName}” kategorisi eklendi.";
        return RedirectToAction(nameof(CategoryList));
    }
}