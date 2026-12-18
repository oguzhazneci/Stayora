namespace Stayora.Dtos.AppUserDtos;

public class GetByIdAppUserDto
{
    public string AppUserId { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
}