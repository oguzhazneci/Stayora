using Microsoft.Extensions.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Stayora.Dtos.ReservationDtos;
using Stayora.Entities;
using Stayora.Infrastructure;
using Stayora.Localization;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Services.Concrete;

public class ReservationPdfService(IStringLocalizer<SharedResource> localizer) : IReservationPdfService
{
    private const string Ink = "#1E2A30";
    private const string Naviglio = "#0B6F72";
    private const string Muted = "#5B6670";
    private const string Line = "#E2E4E1";
    private const string Marmo = "#F4EFEC";

    public byte[] Create(ReservationDocumentDto document)
    {
        var issued = MilanTime.Today.ToString("d MMM yyyy");
        return Document.Create(container => container.Page(page =>
        {
            page.Size(PageSizes.A4);
            page.Margin(40);
            page.DefaultTextStyle(x => x.FontFamily(PdfSetup.BodyFont).FontSize(10).FontColor(Ink));

            page.Header().Element(header => Header(header, document, issued));
            page.Content().PaddingVertical(24).Column(column =>
            {
                column.Spacing(18);
                column.Item().Element(c => Status(c, document.Status));
                column.Item().Row(row =>
                {
                    row.Spacing(16);
                    row.RelativeItem().Element(c => Box(c, localizer["Pdf.Guest"].Value, document.CustomerName ?? localizer["Common.UnknownCustomer"].Value, document.CustomerEmail, Countries.Name(localizer, document.CustomerCountry)));
                    row.RelativeItem().Element(c => Box(c, localizer["Pdf.Stay"].Value, document.HouseTitle?.ToString() ?? localizer["Common.UnknownHouse"].Value, document.DistrictName?.ToString(), document.HouseAddress));
                });
                column.Item().Row(row =>
                {
                    row.Spacing(12);
                    row.RelativeItem().Element(c => Figure(c, localizer["Reservation.CheckIn"].Value, document.CheckInDate.ToString("d MMM yyyy")));
                    row.RelativeItem().Element(c => Figure(c, localizer["Reservation.CheckOut"].Value, document.CheckOutDate.ToString("d MMM yyyy")));
                    row.RelativeItem().Element(c => Figure(c, localizer["Export.Nights"].Value, document.Nights.ToString()));
                    row.RelativeItem().Element(c => Figure(c, localizer["Reservation.Guests"].Value, document.GuestCount.ToString()));
                });
                column.Item().Element(c => Price(c, document));
            });
            page.Footer().BorderTop(1).BorderColor(Line).PaddingTop(8).AlignCenter().Text(localizer["Pdf.Footer", issued].Value).FontSize(8).FontColor(Muted);
        })).GeneratePdf();
    }

    private void Header(IContainer container, ReservationDocumentDto document, string issued)
    {
        container.BorderBottom(2).BorderColor(Naviglio).PaddingBottom(12).Row(row =>
        {
            row.RelativeItem().Column(column =>
            {
                column.Item().Text("Stayora").FontFamily(PdfSetup.DisplayFont).FontSize(28).FontColor(Naviglio);
                column.Item().Text("Milano").FontSize(9).FontColor(Muted).LetterSpacing(0.2f);
            });
            row.AutoItem().AlignRight().Column(column =>
            {
                column.Item().AlignRight().Text(localizer["Pdf.Title"].Value).FontSize(14).Bold();
                column.Item().AlignRight().Text(document.Reference).FontSize(12).Bold().FontColor(Naviglio);
                column.Item().AlignRight().Text(localizer["Pdf.IssuedOn", issued].Value).FontSize(9).FontColor(Muted);
            });
        });
    }

    private void Status(IContainer container, ReservationStatus status)
    {
        (string Background, string Foreground, string? NoteKey) style = status switch
        {
            ReservationStatus.Confirmed => ("#24453B", "#EDEAE3", null),
            ReservationStatus.Pending => ("#F2A03D", Ink, "Pdf.PendingNote"),
            ReservationStatus.Cancelled => ("#8E3B2E", "#FFFFFF", "Pdf.CancelledNote"),
            _ => (Marmo, Ink, null)
        };
        var (background, foreground, noteKey) = style;
        container.Background(background).Padding(10).Text(text =>
        {
            text.Span(localizer[ReservationDisplay.StatusLabelKey(status)].Value).Bold().FontColor(foreground);
            if (noteKey is not null) text.Span($"  ·  {localizer[noteKey].Value}").FontColor(foreground);
        });
    }

    private static void Box(IContainer container, string label, string title, params string?[] lines)
    {
        container.Border(1).BorderColor(Line).Padding(12).Column(column =>
        {
            column.Spacing(3);
            column.Item().Text(label).FontSize(8).FontColor(Muted);
            column.Item().Text(title).FontSize(12).Bold();
            foreach (var line in lines.Where(x => !string.IsNullOrWhiteSpace(x))) column.Item().Text(line).FontColor(Muted);
        });
    }

    private static void Figure(IContainer container, string label, string value)
    {
        container.Background(Marmo).Padding(10).Column(column =>
        {
            column.Item().Text(label).FontSize(8).FontColor(Muted);
            column.Item().Text(value).FontSize(13).Bold();
        });
    }

    private void Price(IContainer container, ReservationDocumentDto document)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.ConstantColumn(140);
            });

            void AddLine(string label, string value, bool total = false)
            {
                IContainer Cell(IContainer cell) => total ? cell.BorderTop(1).BorderColor(Ink).PaddingTop(8) : cell.PaddingVertical(4);
                var labelText = Cell(table.Cell()).Text(label);
                var valueText = Cell(table.Cell()).AlignRight().Text(value);
                if (!total) return;
                labelText.Bold().FontSize(12);
                valueText.Bold().FontSize(12).FontColor(Naviglio);
            }

            AddLine(localizer["Reservation.PricePerNight"].Value, CurrencyFormat.Euro(document.PricePerNight));
            AddLine(localizer["Export.Nights"].Value, document.Nights.ToString());
            AddLine(localizer["Reservation.Total"].Value, CurrencyFormat.Euro(document.TotalPrice), total: true);
            AddLine(localizer["Export.Payment"].Value, localizer[ReservationDisplay.PaymentLabelKey(document.PaymentStatus)].Value);
        });
    }
}
