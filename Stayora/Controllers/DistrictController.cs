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
        Success($"“{createDistrictDto.DistrictName}” bölgesi eklendi.");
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
        Notify(updated, $"“{updateDistrictDto.DistrictName}” bölgesi güncellendi.", "Bölge bulunamadı; silinmiş olabilir.");
        return RedirectToAction(nameof(DistrictList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDistrict(string id)
    {
        var deleted = await districtService.DeleteDistrictAsync(id);
        Notify(deleted, "Bölge silindi.", "Bölge bulunamadı; zaten silinmiş olabilir.");
        return RedirectToAction(nameof(DistrictList));
    }
}