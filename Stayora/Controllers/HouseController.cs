using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.HouseDtos;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class HouseController(IHouseService houseService, ICategoryService categoryService, IDistrictService districtService, IAmenityService amenityService, IMapper mapper) : AdminBaseController
{
    public async Task<IActionResult> HouseList([FromQuery] HouseListQuery query)
    {
        var categories = await categoryService.GetAllCategoriesAsync();
        var districts = await districtService.GetAllDistrictsAsync();

        // A filter that points to a missing record is dropped so the form and the results agree.
        if (categories.All(x => x.CategoryId != query.CategoryId)) query.CategoryId = null;
        if (districts.All(x => x.DistrictId != query.DistrictId)) query.DistrictId = null;

        return View(new HouseListViewModel(query, await houseService.GetHouseListAsync(query), categories, districts));
    }
    [HttpGet]
    public async Task<IActionResult> CreateHouse()
    {
        await LoadOptionsAsync();
        return View(new CreateHouseDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateHouse(CreateHouseDto createHouseDto)
    {
        Validate(createHouseDto, await LoadOptionsAsync());
        if (!ModelState.IsValid) return View(createHouseDto);

        await houseService.CreateHouseAsync(createHouseDto);
        Success("House.Created", createHouseDto.LocalizedTitle);
        return RedirectToAction(nameof(HouseList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateHouse(string id)
    {
        var house = await houseService.GetByIdHouseAsync(id);
        if (house is null) return NotFound();

        var dto = mapper.Map<UpdateHouseDto>(house);
        WarnMissingReferences(dto, await LoadOptionsAsync());
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateHouse(UpdateHouseDto updateHouseDto)
    {
        Validate(updateHouseDto, await LoadOptionsAsync());
        if (!ModelState.IsValid) return View(updateHouseDto);

        var updated = await houseService.UpdateHouseAsync(updateHouseDto);
        Notify(updated, "House.Updated", "House.NotFound", updateHouseDto.LocalizedTitle);
        return RedirectToAction(nameof(HouseList));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteHouse(string id, string? returnUrl)
    {
        NotifyDelete(await houseService.DeleteHouseAsync(id), "House");
        return RedirectToLocal(returnUrl, nameof(HouseList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool isActive, string? returnUrl)
    {
        var changed = await houseService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Common.Activated" : "Common.Deactivated", "House.NotFound");
        return RedirectToLocal(returnUrl, nameof(HouseList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetFeatured(string id, bool isFeatured, string? returnUrl)
    {
        var changed = await houseService.SetFeaturedAsync(id, isFeatured);
        Notify(changed, isFeatured ? "Common.AddedToShowcase" : "Common.RemovedFromShowcase", "House.NotFound");
        return RedirectToLocal(returnUrl, nameof(HouseList));
    }

    private async Task<HouseFormOptions> LoadOptionsAsync()
    {
        var options = new HouseFormOptions(await categoryService.GetAllCategoriesAsync(), await districtService.GetAllDistrictsAsync(), await amenityService.GetAllAmenitiesAsync());
        ViewData["Options"] = options;
        return options;
    }

    private void WarnMissingReferences(UpdateHouseDto dto, HouseFormOptions options)
    {
        if (options.Categories.All(x => x.CategoryId != dto.CategoryId)) ModelState.AddModelError(nameof(dto.CategoryId), Localizer["House.MissingCategory"]);
        if (options.Districts.All(x => x.DistrictId != dto.DistrictId)) ModelState.AddModelError(nameof(dto.DistrictId), Localizer["House.MissingDistrict"]);
    }

    private void Validate(CreateHouseDto dto, HouseFormOptions options)
    {
        if (!string.IsNullOrEmpty(dto.CategoryId) && options.Categories.All(x => x.CategoryId != dto.CategoryId)) ModelState.AddModelError(nameof(dto.CategoryId), Localizer["House.InvalidCategory"]);
        if (!string.IsNullOrEmpty(dto.DistrictId) && options.Districts.All(x => x.DistrictId != dto.DistrictId)) ModelState.AddModelError(nameof(dto.DistrictId), Localizer["House.InvalidDistrict"]);
        if (dto.BedCount < dto.BedroomCount) ModelState.AddModelError(nameof(dto.BedCount), Localizer["House.BedsBelowBedrooms"]);
        dto.AmenityIds = dto.AmenityIds.Where(id => options.Amenities.Any(a => a.AmenityId == id)).Distinct().ToList();
        dto.Images = dto.Images.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList();
        if (dto.Images.Count > CreateHouseDto.MaxImages) ModelState.AddModelError(nameof(dto.Images), Localizer["House.TooManyImages", CreateHouseDto.MaxImages]);
        if (dto.Images.Any(x => x.Length > 500 || !IsHttpsUrl(x))) ModelState.AddModelError(nameof(dto.Images), Localizer["House.InvalidImageUrl"]);
    }

    private static bool IsHttpsUrl(string value) => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;
}