using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.ReviewDtos;

public class CreateReviewDto
{
    public const int MaxCommentLength = 1000;

    [Required(ErrorMessage = "Validation.ValueRequired")]
    public string ReservationId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Review.RatingRequired")]
    [Range(1, 5, ErrorMessage = "Review.RatingRequired")]
    public int? Rating { get; set; }

    [Required(ErrorMessage = "Review.CommentRequired")]
    [StringLength(MaxCommentLength, MinimumLength = 10, ErrorMessage = "Review.CommentLength")]
    public string? Comment { get; set; }
}