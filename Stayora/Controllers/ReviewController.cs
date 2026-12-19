using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class ReviewController : AdminBaseController
{
    private const string NotFoundMessage = "Yorum bulunamadı; silinmiş olabilir.";

    private readonly IReviewService _reviewService;

    public ReviewController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    public async Task<IActionResult> ReviewList(ReviewFilter filter = ReviewFilter.All)
    {
        // ?filter=7 gibi tanımsız değerler "Tümü"ne düşer
        if (!Enum.IsDefined(filter))
        {
            filter = ReviewFilter.All;
        }

        var reviews = await _reviewService.GetAllReviewsAsync(filter);
        return View(new ReviewListViewModel(filter, reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string id, ReviewStatus status, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        // Formdaki gizli alan değiştirilip tanımsız bir değer gönderilirse
        if (!Enum.IsDefined(status))
        {
            return BadRequest();
        }

        var changed = await _reviewService.SetStatusAsync(id, status);
        if (changed)
        {
            TempData["Success"] = status switch
            {
                ReviewStatus.Approved => "Yorum onaylandı.",
                ReviewStatus.Rejected => "Yorum reddedildi.",
                _ => "Yorum onay beklemeye alındı."
            };
        }
        else
        {
            TempData["Error"] = NotFoundMessage;
        }

        return BackToList(returnFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeVisibility(string id, bool isActive, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var changed = await _reviewService.SetActiveAsync(id, isActive);
        if (changed)
        {
            TempData["Success"] = isActive ? "Yorum yayına alındı." : "Yorum gizlendi.";
        }
        else
        {
            TempData["Error"] = NotFoundMessage;
        }

        return BackToList(returnFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(string id, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return NotFound();
        }

        var deleted = await _reviewService.DeleteReviewAsync(id);
        if (deleted)
        {
            TempData["Success"] = "Yorum silindi.";
        }
        else
        {
            TempData["Error"] = NotFoundMessage;
        }

        return BackToList(returnFilter);
    }

    // İşlemden sonra kullanıcının bulunduğu sekmeye dön
    private IActionResult BackToList(ReviewFilter returnFilter)
    {
        if (!Enum.IsDefined(returnFilter))
        {
            returnFilter = ReviewFilter.All;
        }

        return RedirectToAction(nameof(ReviewList), new { filter = returnFilter });
    }
}