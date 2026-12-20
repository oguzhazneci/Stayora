using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.CategoryDtos;

public class UpdateCategoryDto : CreateCategoryDto
{
    [Required]
    public string CategoryId { get; set; } = string.Empty;
}