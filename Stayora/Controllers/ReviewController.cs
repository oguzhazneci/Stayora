using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;
using Stayora.Models.Admin;
using Stayora.Services.Abstract;

namespace Stayora.Controllers;

public class ReviewController(IReviewService reviewService) : AdminBaseController
{
    public async Task<IActionResult> ReviewList(ReviewFilter filter = ReviewFilter.All)
    {
        if (!Enum.IsDefined(filter)) filter = ReviewFilter.All;
        return View(new ReviewListViewModel(filter, await reviewService.GetAllReviewsAsync(filter)));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string id, ReviewStatus status, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();
        if (!Enum.IsDefined(status)) return BadRequest();

        var changed = await reviewService.SetStatusAsync(id, status);
        var successKey = status switch { ReviewStatus.Approved => "Review.Approved", ReviewStatus.Rejected => "Review.Rejected", _ => "Review.SetPending" };
        Notify(changed, successKey, "Review.NotFound");
        return BackToList(returnFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeVisibility(string id, bool isActive, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        var changed = await reviewService.SetActiveAsync(id, isActive);
        Notify(changed, isActive ? "Review.Published" : "Review.Hidden", "Review.NotFound");
        return BackToList(returnFilter);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(string id, ReviewFilter returnFilter)
    {
        if (!ObjectId.TryParse(id, out _)) return NotFound();

        var deleted = await reviewService.DeleteReviewAsync(id);
        Notify(deleted, "Review.Deleted", "Review.NotFound");
        return BackToList(returnFilter);
    }

    private RedirectToActionResult BackToList(ReviewFilter returnFilter) => RedirectToAction(nameof(ReviewList), new { filter = Enum.IsDefined(returnFilter) ? returnFilter : ReviewFilter.All });
}