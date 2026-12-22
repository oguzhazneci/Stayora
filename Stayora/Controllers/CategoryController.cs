using AutoMapper;
using Microsoft.AspNetCore.Mvc;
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
        var category = await categoryService.GetByIdCategoryAsync(id);
        return category is null ? NotFound() : View(mapper.Map<UpdateCategoryDto>(category));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
    {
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
        NotifyDelete(await categoryService.DeleteCategoryAsync(id), "Category");
        return RedirectToAction(nameof(CategoryList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool isActive)
    {
        var changed = await categoryService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Common.Activated" : "Common.Deactivated", "Category.NotFound");
        return RedirectToAction(nameof(CategoryList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetFeatured(string id, bool isFeatured)
    {
        var changed = await categoryService.SetFeaturedAsync(id, isFeatured);
        Notify(changed, isFeatured ? "Common.AddedToShowcase" : "Common.RemovedFromShowcase", "Category.NotFound");
        return RedirectToAction(nameof(CategoryList));
    }

    private void ValidateIcon(string? icon)
    {
        if (!string.IsNullOrEmpty(icon) && !CategoryIcons.IsValid(icon)) ModelState.AddModelError(nameof(CreateCategoryDto.Icon), Localizer["Category.InvalidIcon"]);
    }
}