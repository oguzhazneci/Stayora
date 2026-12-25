using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using MimeKit;
using Stayora.Dtos.ReservationDtos;
using Stayora.Infrastructure;
using Stayora.Localization;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;
using Stayora.Settings;

namespace Stayora.Services.Concrete;

public class ReservationEmailComposer(IReservationService reservationService, IReservationPdfService pdfService, IStringLocalizer<SharedResource> localizer, IOptions<EmailSettings> options, ILogger<ReservationEmailComposer> logger)
{
    private readonly EmailSettings _settings = options.Value;

    public async Task<MimeMessage?> ComposeAsync(ReservationEmailJob job)
    {
        var document = await reservationService.GetDocumentAsync(job.ReservationId);
        if (document is null)
        {
            logger.LogWarning("Reservation {ReservationId} not found for e-mail {Kind}.", job.ReservationId, job.Kind);
            return null;
        }

        var toAdmin = job.Kind == ReservationEmail.AdminNewRequest;
        var recipient = toAdmin ? _settings.AdminAddress : document.CustomerEmail;
        if (string.IsNullOrWhiteSpace(recipient))
        {
            logger.LogWarning("No recipient for e-mail {Kind} of reservation {ReservationId}.", job.Kind, job.ReservationId);
            return null;
        }

        // Everything below, the PDF included, is written in the recipient's language.
        using var culture = CultureScope.Use(toAdmin ? GuestLanguage.Resolve(_settings.AdminLanguage, null) : document.MailLanguage);

        var customerName = document.CustomerName ?? localizer["Common.UnknownCustomer"].Value;
        var houseTitle = document.HouseTitle?.ToString() ?? localizer["Common.UnknownHouse"].Value;
        var greeting = toAdmin ? localizer["Email.AdminGreeting"].Value : localizer["Email.Greeting", document.CustomerFirstName ?? customerName].Value;
        var intro = localizer[$"Email.{job.Kind}.Body", customerName, houseTitle].Value;
        (string Label, string Value)[] details =
        [
            (localizer["Export.Reference"].Value, document.Reference),
            (localizer["Booking.Stay"].Value, houseTitle),
            (localizer["Reservation.CheckIn"].Value, document.CheckInDate.ToString("d MMMM yyyy")),
            (localizer["Reservation.CheckOut"].Value, document.CheckOutDate.ToString("d MMMM yyyy")),
            (localizer["Reservation.Guests"].Value, document.GuestCount.ToString()),
            (localizer["Reservation.Total"].Value, CurrencyFormat.Euro(document.TotalPrice)),
            (localizer["Common.Status"].Value, localizer[ReservationDisplay.StatusLabelKey(document.Status)].Value)
        ];

        var message = new MimeMessage { Subject = localizer[$"Email.{job.Kind}.Subject", document.Reference, houseTitle].Value };
        message.To.Add(new MailboxAddress(toAdmin ? _settings.FromName : customerName, recipient));

        var body = new BodyBuilder { TextBody = PlainText(greeting, intro, details), HtmlBody = Html(greeting, intro, details) };
        if (job.Kind == ReservationEmail.Confirmed) body.Attachments.Add($"{document.Reference}.pdf", pdfService.Create(document), new ContentType("application", "pdf"));
        message.Body = body.ToMessageBody();
        return message;
    }

    private string PlainText(string greeting, string intro, IEnumerable<(string Label, string Value)> details)
    {
        var text = new StringBuilder().AppendLine(greeting).AppendLine().AppendLine(intro).AppendLine();
        foreach (var (label, value) in details) text.AppendLine($"{label}: {value}");
        return text.AppendLine().AppendLine(localizer["Email.Signature"].Value).AppendLine().Append(localizer["Email.Footer"].Value).ToString();
    }

    // Table layout and inline styles: many mail clients ignore <style> blocks and modern CSS.
    private string Html(string greeting, string intro, IEnumerable<(string Label, string Value)> details)
    {
        static string E(string value) => WebUtility.HtmlEncode(value);
        var rows = new StringBuilder();
        foreach (var (label, value) in details) rows.Append($"<tr><td style=\"padding:6px 0;color:#5B6670\">{E(label)}</td><td style=\"padding:6px 0;text-align:right;font-weight:600\">{E(value)}</td></tr>");

        return $"""
            <!DOCTYPE html>
            <html lang="{E(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName)}">
            <body style="margin:0;padding:24px;background:#F4EFEC;font-family:'Titillium Web',Arial,sans-serif;color:#1E2A30">
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="max-width:560px;margin:0 auto;background:#FFFFFF;border-top:4px solid #0B6F72">
            <tr><td style="padding:24px 28px 8px;font-family:Georgia,'Bodoni Moda',serif;font-size:26px;color:#0B6F72">Stayora</td></tr>
            <tr><td style="padding:8px 28px;font-size:15px;line-height:1.55">
            <p style="margin:0 0 12px">{E(greeting)}</p>
            <p style="margin:0 0 20px">{E(intro)}</p>
            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" style="font-size:14px;border-top:1px solid #E2E4E1;border-bottom:1px solid #E2E4E1">{rows}</table>
            <p style="margin:20px 0 0">{E(localizer["Email.Signature"].Value)}</p>
            </td></tr>
            <tr><td style="padding:20px 28px 24px;font-size:12px;color:#5B6670">{E(localizer["Email.Footer"].Value)}</td></tr>
            </table>
            </body>
            </html>
            """;
    }
}
