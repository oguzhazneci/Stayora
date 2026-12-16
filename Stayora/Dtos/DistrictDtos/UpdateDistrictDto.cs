using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.DistrictDtos;

public class UpdateDistrictDto
{
    [Required]
    public string DistrictId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bölge adı zorunludur.")]
    [StringLength(60, ErrorMessage = "Bölge adı en fazla {1} karakter olabilir.")]
    public string DistrictName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    public string? Description { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin.")]
    [RegularExpression("^https://.+", ErrorMessage = "Adres https:// ile başlamalı.")]
    [StringLength(500, ErrorMessage = "Adres en fazla {1} karakter olabilir.")]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }
}