using System.Globalization;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;

namespace Stayora.Models.Admin;

public static class ReviewDisplay
{
    private static readonly CultureInfo Turkish = CultureInfo.GetCultureInfo("tr-TR");

    // Rozet metni ve CSS sınıfı. Gizlilik onay durumundan önce gelir.
    public static (string Label, string CssClass) Status(ResultReviewDto review) => review switch
    {
        { IsActive: false } => ("Gizli", "st-badge-passive"),
        { Status: ReviewStatus.Approved } => ("Yayında", "st-badge-active"),
        { Status: ReviewStatus.Pending } => ("Onay bekliyor", "st-badge-warning"),
        { Status: ReviewStatus.Rejected } => ("Reddedildi", "st-badge-danger"),
        _ => ("Bilinmiyor", "st-badge-passive")
    };

    // "28 Kas 2026, 13:00"
    public static string Date(DateTime utc) =>
        TurkeyTime.FromUtc(utc).ToString("d MMM yyyy, HH:mm", Turkish);
}