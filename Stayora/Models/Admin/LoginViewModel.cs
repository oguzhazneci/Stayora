using System.ComponentModel.DataAnnotations;

namespace Stayora.Models.Admin;

public class LoginViewModel
{
    [Required(ErrorMessage = "Kullanıcı adını girin.")]
    [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla {1} karakter olabilir.")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifrenizi girin.")]
    [StringLength(128, ErrorMessage = "Şifre en fazla {1} karakter olabilir.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}