using System.ComponentModel.DataAnnotations;

namespace Stayora.Dtos.CustomerDtos;

public class CreateCustomerDto
{
    [Required(ErrorMessage = "Customer.FirstNameRequired")]
    [StringLength(50, ErrorMessage = "Customer.FirstNameLength")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer.LastNameRequired")]
    [StringLength(50, ErrorMessage = "Customer.LastNameLength")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Customer.EmailRequired")]
    [EmailAddress(ErrorMessage = "Customer.EmailInvalid")]
    [StringLength(254, ErrorMessage = "Customer.EmailLength")]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+?[0-9 ()\-]{6,20}$", ErrorMessage = "Customer.PhoneInvalid")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Customer.CountryRequired")]
    public string Country { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}".Trim();
}