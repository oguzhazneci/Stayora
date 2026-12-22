using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.DistrictDtos;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class DistrictController(IDistrictService districtService, IMapper mapper) : AdminBaseController
{
    public async Task<IActionResult> DistrictList()
    {
        return View(await districtService.GetAllDistrictsAsync());
    }

    [HttpGet]
    public IActionResult CreateDistrict()
    {
        return View(new CreateDistrictDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDistrict(CreateDistrictDto createDistrictDto)
    {
        if (!ModelState.IsValid) return View(createDistrictDto);

        await districtService.CreateDistrictAsync(createDistrictDto);
        Success("District.Created", createDistrictDto.LocalizedName);
        return RedirectToAction(nameof(DistrictList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateDistrict(string id)
    {
        var district = await districtService.GetByIdDistrictAsync(id);
        return district is null ? NotFound() : View(mapper.Map<UpdateDistrictDto>(district));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateDistrict(UpdateDistrictDto updateDistrictDto)
    {
        if (!ModelState.IsValid) return View(updateDistrictDto);

        var updated = await districtService.UpdateDistrictAsync(updateDistrictDto);
        Notify(updated, "District.Updated", "District.NotFound", updateDistrictDto.LocalizedName);
        return RedirectToAction(nameof(DistrictList));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool isActive)
    {
        var changed = await districtService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Common.Activated" : "Common.Deactivated", "District.NotFound");
        return RedirectToAction(nameof(DistrictList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetFeatured(string id, bool isFeatured)
    {
        var changed = await districtService.SetFeaturedAsync(id, isFeatured);
        Notify(changed, isFeatured ? "Common.AddedToShowcase" : "Common.RemovedFromShowcase", "District.NotFound");
        return RedirectToAction(nameof(DistrictList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDistrict(string id)
    {
        NotifyDelete(await districtService.DeleteDistrictAsync(id), "District");
        return RedirectToAction(nameof(DistrictList));
    }
}