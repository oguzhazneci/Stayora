using Stayora.Entities;

namespace Stayora.Dtos.ReviewDtos;

public class GetByIdReviewDto
{
    public string ReviewId { get; set; } = string.Empty;
    public string HouseId { get; set; } = string.Empty;
    public string AppUserId { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
    public ReviewStatus Status { get; set; }
}