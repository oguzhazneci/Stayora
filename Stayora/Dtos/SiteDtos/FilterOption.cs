using Stayora.Entities;

namespace Stayora.Dtos.SiteDtos;

public record FilterOption(string Id, LocalizedText Name, string? Icon = null, LocalizedText? Description = null);