namespace Stayora.Dtos.CustomerDtos;

public record CustomerListResult(List<CustomerListItemDto> Customers, IReadOnlyDictionary<CustomerSegment, int> SegmentCounts);