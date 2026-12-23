namespace Stayora.Dtos.ReviewDtos;

public class ReviewListQuery
{
    public ReviewFilter Filter { get; set; }
    public string? HouseId { get; set; }
    public int? Rating { get; set; }

    public bool HasFilters => Filter != ReviewFilter.All || HouseId is not null || Rating is not null;
}