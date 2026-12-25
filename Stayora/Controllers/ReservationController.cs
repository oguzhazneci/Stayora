using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class ReservationController(IReservationService reservationService, IHouseService houseService, ICustomerService customerService, IExcelExportService excelExportService, IReservationPdfService pdfService) : AdminBaseController
{
    public async Task<IActionResult> ReservationList([FromQuery] ReservationListQuery query)
    {
        var houses = await LoadHousesAsync(query);
        return View(new ReservationListViewModel(query, await reservationService.GetReservationListAsync(query), houses, await reservationService.CountAwaitingCompletionAsync()));
    }

    // Exports exactly what the list shows for the same filters.
    [HttpGet]
    public async Task<IActionResult> ExportExcel([FromQuery] ReservationListQuery query)
    {
        await LoadHousesAsync(query);
        var workbook = excelExportService.CreateReservationWorkbook(await reservationService.GetReservationListAsync(query));
        return File(workbook, ExcelContentType, $"stayora-reservations-{MilanTime.Today:yyyyMMdd}.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> Pdf(string id)
    {
        var document = await reservationService.GetDocumentAsync(id);
        return document is null ? NotFound() : File(pdfService.Create(document), "application/pdf", $"{document.Reference}.pdf");
    }

    [HttpGet]
    public async Task<IActionResult> CreateReservation(string? customerId, string? houseId)
    {
        await LoadOptionsAsync();
        return View(new CreateReservationDto { CustomerId = customerId, HouseId = houseId, GuestCount = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReservation(CreateReservationDto createReservationDto)
    {
        if (ModelState.IsValid) AddViolations((await reservationService.CreateReservationAsync(createReservationDto)).Violations);

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return View(createReservationDto);
        }

        Success("Reservation.Created");
        return RedirectToAction(nameof(ReservationList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string id, ReservationStatus status, string? returnUrl)
    {
        var outcome = ModelState.IsValid ? await reservationService.ChangeStatusAsync(id, status) : StatusChangeOutcome.NotAllowed;
        if (outcome == StatusChangeOutcome.Changed) Success("Reservation.StatusChanged", Localizer[ReservationDisplay.StatusLabelKey(status)].Value);
        else Error($"Reservation.{outcome}");
        return RedirectToLocal(returnUrl, nameof(ReservationList));
    }

    private async Task<List<HouseListItemDto>> LoadHousesAsync(ReservationListQuery query)
    {
        var houses = await houseService.GetHouseListAsync(new HouseListQuery());
        if (houses.All(x => x.HouseId != query.HouseId)) query.HouseId = null;
        return houses;
    }

    private async Task LoadOptionsAsync()
    {
        var houses = await houseService.GetHouseListAsync(new HouseListQuery { Status = HouseStatusFilter.Active });
        var customers = await customerService.GetCustomerListAsync(new CustomerListQuery { Status = CustomerStatusFilter.Active });
        ViewData["Options"] = new ReservationFormOptions(houses, customers.Customers);
    }
}