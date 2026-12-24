using Stayora.Dtos;

namespace Stayora.Dtos.ReservationDtos;

public record CreateReservationResult(string? ReservationId, IReadOnlyList<RuleViolation> Violations);