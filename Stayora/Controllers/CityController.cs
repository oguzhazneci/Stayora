using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Stayora.Dtos.CityDtos;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class CityController : Controller
{
    private readonly ICityService _cityService;
    private readonly IMapper _mapper;

    public CityController(ICityService cityService, IMapper mapper)
    {
        _cityService = cityService;
        _mapper = mapper;
    }

    public async Task<IActionResult> CityList()
    {
        var values = await _cityService.GetAllCitiesAsync();
        return View(values);
    }

    [HttpGet]
    public IActionResult CreateCity()
    {
        return View(new CreateCityDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCity(CreateCityDto createCityDto)
    {
        if (!ModelState.IsValid)
        {
            return View(createCityDto);
        }

        await _cityService.CreateCityAsync(createCityDto);
        TempData["Success"] = $"“{createCityDto.CityName}” şehri eklendi.";
        return RedirectToAction(nameof(CityList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCity(string id)
    {
        // Biçimi geçersiz Id (örn. "abc") sürücüye hiç gitmeden 404
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var city = await _cityService.GetByIdCityAsync(id);
        if (city is null)
        {
            return NotFound();
        }

        // Form GET'te de POST'ta da aynı tipi (UpdateCityDto) kullanır
        return View(_mapper.Map<UpdateCityDto>(city));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCity(UpdateCityDto updateCityDto)
    {
        if (!ObjectId.TryParse(updateCityDto.CityId, out _))
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(updateCityDto);
        }

        var updated = await _cityService.UpdateCityAsync(updateCityDto);
        if (!updated)
        {
            TempData["Error"] = "Şehir bulunamadı; başka biri tarafından silinmiş olabilir.";
            return RedirectToAction(nameof(CityList));
        }

        TempData["Success"] = $"“{updateCityDto.CityName}” şehri güncellendi.";
        return RedirectToAction(nameof(CityList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCity(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var deleted = await _cityService.DeleteCityAsync(id);
        if (deleted)
        {
            TempData["Success"] = "Şehir silindi.";
        }
        else
        {
            TempData["Error"] = "Şehir bulunamadı; zaten silinmiş olabilir.";
        }

        return RedirectToAction(nameof(CityList));
    }
}