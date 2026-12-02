using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.CategoryDtos;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(50, ErrorMessage = "Kategori adı en fazla {1} karakter olabilir.")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Lütfen bir ikon seçin.")]
    public string? Icon { get; set; }

    public bool IsActive { get; set; } = true;
}