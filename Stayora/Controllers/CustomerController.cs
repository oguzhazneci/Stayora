using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stayora.Dtos.CustomerDtos;
using Stayora.Infrastructure;
using Stayora.Localization;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Controllers;

public class CustomerController(ICustomerService customerService, IOptions<CustomerSegmentSettings> segmentOptions, IExcelExportService excelExportService) : AdminBaseController
{
    public async Task<IActionResult> CustomerList([FromQuery] CustomerListQuery query)
    {
        return View(new CustomerListViewModel(query, await customerService.GetCustomerListAsync(query), segmentOptions.Value));
    }

    [HttpGet]
    public async Task<IActionResult> ExportExcel([FromQuery] CustomerListQuery query)
    {
        var workbook = excelExportService.CreateCustomerWorkbook((await customerService.GetCustomerListAsync(query)).Customers);
        return File(workbook, ExcelContentType, $"stayora-customers-{MilanTime.Today:yyyyMMdd}.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> CustomerDetail(string id)
    {
        var detail = await customerService.GetCustomerDetailAsync(id);
        return detail is null ? NotFound() : View(detail);
    }

    [HttpGet]
    public IActionResult CreateCustomer()
    {
        return View(new CreateCustomerDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCustomer(CreateCustomerDto createCustomerDto)
    {
        await ValidateAsync(createCustomerDto);
        if (!ModelState.IsValid) return View(createCustomerDto);

        if (await customerService.CreateCustomerAsync(createCustomerDto) == CustomerSaveResult.EmailTaken) return EmailTaken(createCustomerDto);
        Success("Customer.Created", createCustomerDto.FullName);
        return RedirectToAction(nameof(CustomerList));
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCustomer(string id)
    {
        var customer = await customerService.GetCustomerForUpdateAsync(id);
        if (customer is null) return NotFound();

        if (!Countries.IsValid(customer.Country)) ModelState.AddModelError(nameof(customer.Country), Localizer["Customer.CountryInvalid"]);
        return View(customer);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCustomer(UpdateCustomerDto updateCustomerDto)
    {
        await ValidateAsync(updateCustomerDto, updateCustomerDto.CustomerId);
        if (!ModelState.IsValid) return View(updateCustomerDto);

        var result = await customerService.UpdateCustomerAsync(updateCustomerDto);
        if (result == CustomerSaveResult.EmailTaken) return EmailTaken(updateCustomerDto);
        Notify(result == CustomerSaveResult.Saved, "Customer.Updated", "Customer.NotFound", updateCustomerDto.FullName);
        return RedirectToAction(nameof(CustomerList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCustomer(string id, string? returnUrl)
    {
        NotifyDelete(await customerService.DeleteCustomerAsync(id), "Customer");
        return RedirectToLocal(returnUrl, nameof(CustomerList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetActive(string id, bool isActive, string? returnUrl)
    {
        var changed = await customerService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Common.Activated" : "Common.Deactivated", "Customer.NotFound");
        return RedirectToLocal(returnUrl, nameof(CustomerList));
    }

    private ViewResult EmailTaken(CreateCustomerDto dto)
    {
        ModelState.AddModelError(nameof(dto.Email), Localizer["Customer.EmailTaken"]);
        return View(dto);
    }

    private async Task ValidateAsync(CreateCustomerDto dto, string? customerId = null)
    {
        dto.FirstName = dto.FirstName?.Trim() ?? string.Empty;
        dto.LastName = dto.LastName?.Trim() ?? string.Empty;
        dto.Email = dto.Email?.Trim().ToLowerInvariant() ?? string.Empty;
        dto.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();

        if (!string.IsNullOrEmpty(dto.Country) && !Countries.IsValid(dto.Country)) ModelState.AddModelError(nameof(dto.Country), Localizer["Customer.CountryInvalid"]);
        if (dto.Email.Length > 0 && await customerService.EmailExistsAsync(dto.Email, customerId)) ModelState.AddModelError(nameof(dto.Email), Localizer["Customer.EmailTaken"]);
    }
}