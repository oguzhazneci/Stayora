using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Stayora.Dtos.CategoryDtos;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class CategoryController(ICategoryService categoryService, IMapper mapper) : AdminBaseController
{
    public async Task<IActionResult> CategoryList()
    {
        return View(await categoryService.GetAllCategoriesAsync());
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
        ValidateIcon(createCategoryDto.Icon);
        if (!ModelState.IsValid) return View(createCategoryDto);

        await categoryService.CreateCategoryAsync(createCategoryDto);
        Success("Category.Created", createCategoryDto.LocalizedName);
        return RedirectToAction(nameof(CategoryList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCategory(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        var category = await categoryService.GetByIdCategoryAsync(id);
        return category is null ? NotFound() : View(mapper.Map<UpdateCategoryDto>(category));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
    {
        if (!ObjectId.TryParse(updateCategoryDto.CategoryId, out _)) return NotFound();

        ValidateIcon(updateCategoryDto.Icon);
        if (!ModelState.IsValid) return View(updateCategoryDto);

        var updated = await categoryService.UpdateCategoryAsync(updateCategoryDto);
        Notify(updated, "Category.Updated", "Category.NotFound", updateCategoryDto.LocalizedName);
        return RedirectToAction(nameof(CategoryList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(string id)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        var deleted = await categoryService.DeleteCategoryAsync(id);
        Notify(deleted, "Category.Deleted", "Category.NotFound");
        return RedirectToAction(nameof(CategoryList));
    }

    private void ValidateIcon(string? icon)
    {
        if (!string.IsNullOrEmpty(icon) && !CategoryIcons.IsValid(icon)) ModelState.AddModelError(nameof(CreateCategoryDto.Icon), Localizer["Category.InvalidIcon"]);
    }
}