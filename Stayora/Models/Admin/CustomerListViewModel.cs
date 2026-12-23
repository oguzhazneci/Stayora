using Stayora.Dtos.CustomerDtos;
using Stayora.Settings;

namespace Stayora.Models.Admin;

public record CustomerListViewModel(CustomerListQuery Query, CustomerListResult Result, CustomerSegmentSettings Segments);