using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class ReservationController(IReservationService reservationService, IHouseService houseService, ICustomerService customerService) : AdminBaseController
{
    public async Task<IActionResult> ReservationList([FromQuery] ReservationListQuery query)
    {
        var houses = await houseService.GetHouseListAsync(new HouseListQuery());
        if (houses.All(x => x.HouseId != query.HouseId)) query.HouseId = null;

        return View(new ReservationListViewModel(query, await reservationService.GetReservationListAsync(query), houses, await reservationService.CountAwaitingCompletionAsync()));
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

    private async Task LoadOptionsAsync()
    {
        var houses = await houseService.GetHouseListAsync(new HouseListQuery { Status = HouseStatusFilter.Active });
        var customers = await customerService.GetCustomerListAsync(new CustomerListQuery { Status = CustomerStatusFilter.Active });
        ViewData["Options"] = new ReservationFormOptions(houses, customers.Customers);
    }
}