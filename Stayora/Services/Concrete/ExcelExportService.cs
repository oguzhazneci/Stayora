using System.Globalization;
using ClosedXML.Excel;
using Microsoft.Extensions.Localization;
using Stayora.Dtos.CustomerDtos;
using Stayora.Dtos.ReservationDtos;
using Stayora.Localization;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Services.Concrete;

public class ExcelExportService(IStringLocalizer<SharedResource> localizer) : IExcelExportService
{
    private const string MoneyFormat = "#,##0.00 €";
    private const string MonthFormat = "mmm yyyy";
    private static readonly XLColor HeaderColor = XLColor.FromHtml("#0B6F72");

    public byte[] CreateReservationWorkbook(IReadOnlyList<ReservationListItemDto> reservations)
    {
        using var workbook = new XLWorkbook();
        var unknownHouse = localizer["Common.UnknownHouse"].Value;
        var unknownCustomer = localizer["Common.UnknownCustomer"].Value;

        WriteTable(workbook.AddWorksheet(localizer["Export.ReservationsSheet"]), reservations,
        [
            new("Export.Reference", 14, x => ReservationReference.For(x.ReservationId)),
            new("Reservation.House", 36, x => x.HouseTitle?.ToString() ?? unknownHouse),
            new("Reservation.Customer", 24, x => x.CustomerName ?? unknownCustomer),
            new("Reservation.CheckIn", 13, x => x.CheckInDate, DateFormat()),
            new("Reservation.CheckOut", 13, x => x.CheckOutDate, DateFormat()),
            new("Export.Nights", 9, x => x.Nights),
            new("Reservation.Guests", 9, x => x.GuestCount),
            new("Reservation.PricePerNight", 14, x => x.PricePerNight, MoneyFormat),
            new("Reservation.Total", 14, x => x.TotalPrice, MoneyFormat),
            new("Common.Status", 14, x => localizer[ReservationDisplay.StatusLabelKey(x.Status)].Value),
            new("Export.Payment", 14, x => localizer[ReservationDisplay.PaymentLabelKey(x.PaymentStatus)].Value),
            new("Export.Note", 40, x => x.Note)
        ]);

        var rows = MonthlySummary.Build(reservations);
        var summary = workbook.AddWorksheet(localizer["Export.SummarySheet"]);
        WriteTable(summary, rows,
        [
            new("Export.Month", 14, x => x.Month.ToDateTime(TimeOnly.MinValue), MonthFormat),
            new("Export.CompletedStays", 14, x => x.CompletedStays),
            new("Export.SoldNights", 12, x => x.SoldNights),
            new("Export.Revenue", 16, x => x.Revenue, MoneyFormat),
            new("Export.ExpectedRevenue", 18, x => x.ExpectedRevenue, MoneyFormat),
            new("Export.Cancelled", 10, x => x.Cancelled)
        ]);

        // Totals are formulas, so the sheet stays correct if someone edits a month by hand.
        var totalRow = rows.Count + 2;
        summary.Cell(totalRow, 1).Value = localizer["Export.Total"].Value;
        for (var column = 2; column <= 6; column++)
        {
            var letter = XLHelper.GetColumnLetterFromNumber(column);
            summary.Cell(totalRow, column).FormulaA1 = rows.Count == 0 ? "0" : $"SUM({letter}2:{letter}{totalRow - 1})";
            summary.Cell(totalRow, column).Style.NumberFormat.Format = column is 4 or 5 ? MoneyFormat : "0";
        }
        summary.Row(totalRow).Style.Font.Bold = true;

        return Save(workbook);
    }

    public byte[] CreateCustomerWorkbook(IReadOnlyList<CustomerListItemDto> customers)
    {
        using var workbook = new XLWorkbook();
        WriteTable(workbook.AddWorksheet(localizer["Export.CustomersSheet"]), customers,
        [
            new("Customer.FirstName", 16, x => x.FirstName),
            new("Customer.LastName", 16, x => x.LastName),
            new("Customer.Email", 30, x => x.Email),
            new("Customer.Phone", 18, x => x.PhoneNumber),
            new("Customer.Country", 16, x => Countries.Name(localizer, x.Country)),
            new("Customer.Registered", 13, x => x.CreatedDate, DateFormat()),
            new("Customer.Reservations", 12, x => x.ReservationCount),
            new("Customer.TotalSpent", 16, x => x.TotalSpent, MoneyFormat),
            new("Customer.LastStay", 13, x => x.LastStayDate, DateFormat()),
            new("Customer.Segment", 14, x => localizer[CustomerSegmentDisplay.LabelKey(x.Segment)].Value),
            new("Common.Status", 10, x => localizer[x.IsActive ? "Common.Active" : "Common.Passive"].Value)
        ]);
        return Save(workbook);
    }

    // Numbers and dates are written as real values with a display format, so Excel can sort, filter and sum them.
    private void WriteTable<T>(IXLWorksheet sheet, IReadOnlyList<T> items, IReadOnlyList<Column<T>> columns)
    {
        for (var c = 0; c < columns.Count; c++)
        {
            var column = columns[c];
            sheet.Cell(1, c + 1).Value = localizer[column.HeaderKey].Value;
            sheet.Column(c + 1).Width = column.Width;
            for (var r = 0; r < items.Count; r++)
            {
                var cell = sheet.Cell(r + 2, c + 1);
                cell.Value = column.Value(items[r]);
                if (column.Format is not null) cell.Style.NumberFormat.Format = column.Format;
            }
        }

        var header = sheet.Range(1, 1, 1, columns.Count);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = HeaderColor;
        sheet.Range(1, 1, Math.Max(1, items.Count + 1), columns.Count).SetAutoFilter();
        sheet.SheetView.FreezeRows(1);
    }

    // Excel date codes use lower-case letters; the order and separators follow the current culture.
    private static string DateFormat() => CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern.ToLowerInvariant();

    private static byte[] Save(XLWorkbook workbook)
    {
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    private sealed record Column<T>(string HeaderKey, double Width, Func<T, XLCellValue> Value, string? Format = null);
}
