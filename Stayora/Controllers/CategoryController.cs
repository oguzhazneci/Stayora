using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Stayora.Dtos.CategoryDtos;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class CategoryController : AdminBaseController
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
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

    [HttpGet]
    public async Task<IActionResult> UpdateCategory(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var category = await _categoryService.GetByIdCategoryAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return View(_mapper.Map<UpdateCategoryDto>(category));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
    {
        if (!ObjectId.TryParse(updateCategoryDto.CategoryId, out _))
        {
            return NotFound();
        }

        if (!string.IsNullOrEmpty(updateCategoryDto.Icon) && !CategoryIcons.IsValid(updateCategoryDto.Icon))
        {
            ModelState.AddModelError(nameof(UpdateCategoryDto.Icon), "Lütfen listeden geçerli bir ikon seçin.");
        }

        if (!ModelState.IsValid)
        {
            return View(updateCategoryDto);
        }

        var updated = await _categoryService.UpdateCategoryAsync(updateCategoryDto);
        if (!updated)
        {
            TempData["Error"] = "Kategori bulunamadı; başka biri tarafından silinmiş olabilir.";
            return RedirectToAction(nameof(CategoryList));
        }

        TempData["Success"] = $"“{updateCategoryDto.CategoryName}” kategorisi güncellendi.";
        return RedirectToAction(nameof(CategoryList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var deleted = await _categoryService.DeleteCategoryAsync(id);
        if (deleted)
        {
            TempData["Success"] = "Kategori silindi.";
        }
        else
        {
            TempData["Error"] = "Kategori bulunamadı; zaten silinmiş olabilir.";
        }

        return RedirectToAction(nameof(CategoryList));
    }
}