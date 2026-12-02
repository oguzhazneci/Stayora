using System.ComponentModel.DataAnnotations;
using Stayora.Entities;

namespace Stayora.Dtos.ReviewDtos;

public class UpdateReviewDto
{
    [Required]
    public string ReviewId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yorum zorunludur.")]
    [StringLength(1000, ErrorMessage = "Yorum en fazla {1} karakter olabilir.")]
    public string Comment { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalı.")]
    public int Rating { get; set; }

    public bool IsActive { get; set; }

    public ReviewStatus Status { get; set; }
}