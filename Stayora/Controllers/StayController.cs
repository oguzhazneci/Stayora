using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Localization;
using Stayora.Dtos.SiteDtos;
using Stayora.Localization;
using Stayora.Models.Site;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class StayController(IStayCatalogService catalogService, IBookingService bookingService, IStringLocalizer<SharedResource> localizer, ILogger<StayController> logger) : Controller
{
    private const string ConfirmationKey = "BookingConfirmation";

    [HttpGet("stays")]
    public async Task<IActionResult> Index([FromQuery] StayListQuery query)
    {
        return View(await catalogService.GetStayListAsync(query));
    }

    [HttpGet("stays/{id}")]
    public async Task<IActionResult> Detail(string id, [FromQuery] StayDetailQuery query)
    {
        var stay = await catalogService.GetStayDetailAsync(id, query);
        return stay is null ? NotFound() : View(stay);
    }

    [HttpGet("stays/{id}/book")]
    public async Task<IActionResult> Book(string id, [FromQuery] StayDetailQuery query)
    {
        var summary = await catalogService.GetBookingSummaryAsync(id, query);
        if (summary is null) return NotFound();
        if (summary.Quote is not { } quote) return BackToDetail(id, query);
        return View(new BookingPageViewModel(summary, new BookingRequestDto { CheckIn = quote.CheckIn, CheckOut = quote.CheckOut, Guests = summary.Guests }));
    }

    [HttpPost("stays/{id}/book")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("booking")]
    public async Task<IActionResult> Book(string id, [Bind(Prefix = "Form")] BookingRequestDto dto)
    {
        if (!string.IsNullOrEmpty(dto.Website))
        {
            logger.LogWarning("Booking honeypot filled for house {HouseId}.", id);
            return RedirectToAction(nameof(Requested));
        }

        var query = new StayDetailQuery { CheckIn = dto.CheckIn, CheckOut = dto.CheckOut, Guests = dto.Guests };
        var summary = await catalogService.GetBookingSummaryAsync(id, query);
        if (summary is null) return NotFound();
        if (summary.Quote is not { } quote) return BackToDetail(id, query);

        if (!Countries.IsValid(dto.Country)) ModelState.AddModelError("Form.Country", localizer["Customer.CountryRequired"]);
        if (ModelState.IsValid)
        {
            var result = await bookingService.RequestAsync(id, dto);
            if (result.ReservationId is not null)
            {
                TempData[ConfirmationKey] = JsonSerializer.Serialize(new BookingConfirmation(summary.Title.ToString(), quote.CheckIn, quote.CheckOut, dto.Guests!.Value, quote.Nights, quote.Total));
                return RedirectToAction(nameof(Requested));
            }
            foreach (var violation in result.Violations) ModelState.AddModelError(string.Empty, localizer[violation.MessageKey, violation.Args]);
        }
        return View(new BookingPageViewModel(summary, dto));
    }

    [HttpGet("booking/requested")]
    public IActionResult Requested()
    {
        var json = TempData[ConfirmationKey] as string;
        return View(json is null ? null : JsonSerializer.Deserialize<BookingConfirmation>(json));
    }

    [HttpGet("favorites")]
    public IActionResult Favorites()
    {
        return View();
    }

    [HttpGet("favorites/cards")]
    public async Task<IActionResult> FavoriteCards(string? ids)
    {
        var list = (ids ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return PartialView("_FavoriteCards", await catalogService.GetStayCardsAsync(list));
    }

    private RedirectResult BackToDetail(string id, StayDetailQuery query) => Redirect($"{Url.Action(nameof(Detail), new { id })}{query.ToQueryString()}#booking");
}
