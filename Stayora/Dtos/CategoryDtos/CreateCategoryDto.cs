using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.CategoryDtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Category.NameRequired")]
    [StringLength(50, ErrorMessage = "Category.NameLength")]
    public string CategoryNameTr { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Category.NameLength")]
    public string? CategoryNameEn { get; set; }

    [StringLength(50, ErrorMessage = "Category.NameLength")]
    public string? CategoryNameIt { get; set; }

    [StringLength(250, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionTr { get; set; }

    [StringLength(250, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionEn { get; set; }

    [StringLength(250, ErrorMessage = "Common.DescriptionLength")]
    public string? DescriptionIt { get; set; }

    [Required(ErrorMessage = "Category.IconRequired")]
    public string? Icon { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    [Required(ErrorMessage = "Validation.ValueRequired")]
    [Range(0, 99, ErrorMessage = "Validation.DisplayOrderRange")]
    public int DisplayOrder { get; set; }

    public LocalizedText LocalizedName => LocalizedText.From(CategoryNameTr, CategoryNameEn, CategoryNameIt);

    public LocalizedText LocalizedDescription => LocalizedText.From(DescriptionTr, DescriptionEn, DescriptionIt);
}