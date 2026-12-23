using Stayora.Dtos;
using Stayora.Dtos.CustomerDtos;

namespace Stayora.Services.Abstract;

public interface ICustomerService
{
    Task<CustomerListResult> GetCustomerListAsync(CustomerListQuery query);
    Task<CustomerDetailDto?> GetCustomerDetailAsync(string id);
    Task<UpdateCustomerDto?> GetCustomerForUpdateAsync(string id);
    Task<bool> EmailExistsAsync(string email, string? excludeCustomerId);
    Task CreateCustomerAsync(CreateCustomerDto dto);
    Task<bool> UpdateCustomerAsync(UpdateCustomerDto dto);
    Task<DeletionResult> DeleteCustomerAsync(string id);
    Task<bool> SetActiveAsync(string id, bool isActive);
}