using System.Globalization;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class ReviewDisplay
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly TimeZoneInfo TurkeyTime = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    // Rozet metni ve CSS sınıfı. Gizlilik onay durumundan önce gelir.
    public static (string Label, string CssClass) Status(ResultReviewDto review) => review switch
    {
        { IsActive: false } => ("Gizli", "st-badge-passive"),
        { Status: ReviewStatus.Approved } => ("Yayında", "st-badge-active"),
        { Status: ReviewStatus.Pending } => ("Onay bekliyor", "st-badge-warning"),
        { Status: ReviewStatus.Rejected } => ("Reddedildi", "st-badge-danger"),
        _ => ("Bilinmiyor", "st-badge-passive")
    };

    // Veritabanındaki UTC zamanı Türkiye saatine çevirip Türkçe biçimler: "28 Kas 2026, 13:00"
    public static string Date(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), TurkeyTime)
            .ToString("d MMM yyyy, HH:mm", Turkish);
}