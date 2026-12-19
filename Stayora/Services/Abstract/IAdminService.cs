using Stayora.Dtos.AdminDtos;

namespace Stayora.Services.Abstract;

public interface IAdminService
{
    Task<AdminSessionDto?> ValidateCredentialsAsync(string userName, string password);
}