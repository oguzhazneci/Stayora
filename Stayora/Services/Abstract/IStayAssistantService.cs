using Stayora.Dtos;
using Stayora.Dtos.SiteDtos;

namespace Stayora.Services.Abstract;

public interface IStayAssistantService
{
    bool IsAvailable { get; }
    Task<AiResult<StayListQuery>> InterpretAsync(string text, CancellationToken cancellationToken = default);
}