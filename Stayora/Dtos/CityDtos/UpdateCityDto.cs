using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.CityDtos;

public class UpdateCityDto
{
    [Required]
    public string CityId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şehir adı zorunludur.")]
    [StringLength(60, ErrorMessage = "Şehir adı en fazla {1} karakter olabilir.")]
    public string CityName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ülke zorunludur.")]
    [StringLength(60, ErrorMessage = "Ülke adı en fazla {1} karakter olabilir.")]
    public string CountryName { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
    public string? Description { get; set; }

    [Url(ErrorMessage = "Geçerli bir adres girin.")]
    [RegularExpression("^https://.+", ErrorMessage = "Adres https:// ile başlamalı.")]
    [StringLength(500, ErrorMessage = "Adres en fazla {1} karakter olabilir.")]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }
}