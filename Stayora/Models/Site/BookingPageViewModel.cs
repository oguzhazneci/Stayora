using Stayora.Dtos.SiteDtos;

namespace Stayora.Models.Site;

public record BookingPageViewModel(BookingSummaryDto Summary, BookingRequestDto Form);
