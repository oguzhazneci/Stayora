using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.AmenityDtos;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class AmenityController(IAmenityService amenityService, IMapper mapper) : AdminBaseController
{
    public async Task<IActionResult> AmenityList()
    {
        return View(await amenityService.GetAllAmenitiesAsync());
    }

    [HttpGet]
    public IActionResult CreateAmenity()
    {
        return View(new CreateAmenityDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAmenity(CreateAmenityDto createAmenityDto)
    {
        ValidateIcon(createAmenityDto.Icon);
        if (!ModelState.IsValid) return View(createAmenityDto);

        await amenityService.CreateAmenityAsync(createAmenityDto);
        Success("Amenity.Created", createAmenityDto.LocalizedName);
        return RedirectToAction(nameof(AmenityList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateAmenity(string id)
    {
        var amenity = await amenityService.GetByIdAmenityAsync(id);
        return amenity is null ? NotFound() : View(mapper.Map<UpdateAmenityDto>(amenity));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateAmenity(UpdateAmenityDto updateAmenityDto)
    {
        ValidateIcon(updateAmenityDto.Icon);
        if (!ModelState.IsValid) return View(updateAmenityDto);

        var updated = await amenityService.UpdateAmenityAsync(updateAmenityDto);
        Notify(updated, "Amenity.Updated", "Amenity.NotFound", updateAmenityDto.LocalizedName);
        return RedirectToAction(nameof(AmenityList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAmenity(string id)
    {
        NotifyDelete(await amenityService.DeleteAmenityAsync(id), "Amenity");
        return RedirectToAction(nameof(AmenityList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool isActive)
    {
        var changed = await amenityService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Common.Activated" : "Common.Deactivated", "Amenity.NotFound");
        return RedirectToAction(nameof(AmenityList));
    }

    private void ValidateIcon(string? icon)
    {
        if (!string.IsNullOrEmpty(icon) && !AmenityIcons.IsValid(icon)) ModelState.AddModelError(nameof(CreateAmenityDto.Icon), Localizer["Amenity.InvalidIcon"]);
    }
}