using Microsoft.AspNetCore.Mvc;
using Stayora.Dtos.HouseDtos;
using Stayora.Dtos.ReviewDtos;
using Stayora.Entities;
using Stayora.Models.Admin;
using Stayora.Services;
using Stayora.Services.Abstract;
using Stayora.Services.Concrete;

namespace Stayora.Controllers;

public class ReviewController(IReviewService reviewService, IHouseService houseService, IReservationService reservationService, IReviewTranslationService translationService) : AdminBaseController
{
    public async Task<IActionResult> ReviewList([FromQuery] ReviewListQuery query)
    {
        if (!Enum.IsDefined(query.Filter)) query.Filter = ReviewFilter.All;
        if (query.Rating is not (>= 1 and <= 5)) query.Rating = null;

        var houses = await houseService.GetHouseListAsync(new HouseListQuery());
        if (houses.All(x => x.HouseId != query.HouseId)) query.HouseId = null;

        return View(new ReviewListViewModel(query, await reviewService.GetReviewListAsync(query), houses));
    }

    [HttpGet]
    public async Task<IActionResult> CreateReview(string reservationId)
    {
        var reservation = await reservationService.GetReservationAsync(reservationId);
        if (reservation is null) return NotFound();

        if (!ReviewRules.CanBeReviewed(reservation.Status, reservation.HasReview))
        {
            Error("Review.ReservationNotEligible");
            return RedirectToAction(nameof(ReservationController.ReservationList), "Reservation");
        }

        ViewData["Reservation"] = reservation;
        return View(new CreateReviewDto { ReservationId = reservation.ReservationId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReview(CreateReviewDto createReviewDto)
    {
        if (ModelState.IsValid) AddViolations(await reviewService.CreateReviewAsync(createReviewDto));

        if (ModelState.IsValid)
        {
            Success("Review.Created");
            return RedirectToAction(nameof(ReviewList), new { Filter = ReviewFilter.Pending });
        }

        var reservation = await reservationService.GetReservationAsync(createReviewDto.ReservationId);
        if (reservation is null) return NotFound();

        ViewData["Reservation"] = reservation;
        return View(createReviewDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TranslatePending()
    {
        var result = await translationService.TranslatePendingAsync(ReviewTranslationService.BatchSize, HttpContext.RequestAborted);
        if (result.Translated > 0 || result.Failure is null) Success("Review.TranslatedBulk", result.Translated, result.Remaining);
        if (result.Failure is { } failure) Error($"Ai.Failure.{failure}");
        return RedirectToAction(nameof(ReviewList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(string id, ReviewStatus status, string? returnUrl)
    {
        var outcome = ModelState.IsValid ? await reviewService.ChangeStatusAsync(id, status) : ModerationOutcome.NotAllowed;
        NotifyModeration(outcome, status == ReviewStatus.Approved ? "Review.Approved" : "Review.Rejected");
        return RedirectToLocal(returnUrl, nameof(ReviewList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeVisibility(string id, bool isActive, string? returnUrl)
    {
        NotifyModeration(await reviewService.SetVisibilityAsync(id, isActive), isActive ? "Review.Published" : "Review.Hidden");
        return RedirectToLocal(returnUrl, nameof(ReviewList));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(string id, string? returnUrl)
    {
        Notify(await reviewService.DeleteReviewAsync(id), "Review.Deleted", "Review.NotFound");
        return RedirectToLocal(returnUrl, nameof(ReviewList));
    }

    private void NotifyModeration(ModerationOutcome outcome, string successKey)
    {
        if (outcome == ModerationOutcome.Changed) Success(successKey);
        else Error($"Review.{outcome}");
    }
}