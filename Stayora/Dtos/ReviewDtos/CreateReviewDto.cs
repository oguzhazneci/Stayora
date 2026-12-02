using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.ReviewDtos;

public class CreateReviewDto
{
    [Required]
    public string HouseId { get; set; } = string.Empty;

    // Geçici: kimlik doğrulama gelince formdan değil, giriş yapmış kullanıcıdan alınacak
    [Required]
    public string AppUserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yorum zorunludur.")]
    [StringLength(1000, ErrorMessage = "Yorum en fazla {1} karakter olabilir.")]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalı.")]
    public int Rating { get; set; }
}