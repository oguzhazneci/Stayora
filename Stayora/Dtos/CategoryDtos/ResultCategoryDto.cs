using Stayora.Entities;

namespace Stayora.Dtos.CategoryDtos;

public class ResultCategoryDto
{
    public string CategoryId { get; set; } = string.Empty;
    public LocalizedText CategoryName { get; set; } = new();
    public LocalizedText Description { get; set; } = new();
    public string? Icon { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int DisplayOrder { get; set; }
    public int HouseCount { get; set; }
}