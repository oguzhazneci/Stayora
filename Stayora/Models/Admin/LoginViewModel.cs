using System.ComponentModel.DataAnnotations;

namespace Stayora.Models.Admin;

public class LoginViewModel
{
    [Required(ErrorMessage = "Validation.UserNameRequired")]
    [StringLength(50, ErrorMessage = "Validation.UserNameLength")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation.PasswordRequired")]
    [StringLength(128, ErrorMessage = "Validation.PasswordLength")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}