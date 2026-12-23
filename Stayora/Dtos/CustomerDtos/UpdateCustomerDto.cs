namespace Stayora.Dtos.CustomerDtos;

public class UpdateCustomerDto : CreateCustomerDto
{
    public string CustomerId { get; set; } = string.Empty;
}