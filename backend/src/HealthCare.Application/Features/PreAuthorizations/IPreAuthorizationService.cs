using HealthCare.Domain.Enums;

namespace HealthCare.Application.Features.PreAuthorizations;

public interface IPreAuthorizationService
{
    Task<List<PreAuthorizationDto>> GetAllAsync(PreAuthStatus? status, CancellationToken cancellationToken);
    Task<PreAuthorizationDto> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<PreAuthorizationDto> CreateAsync(PreAuthorizationRequest request, CancellationToken cancellationToken);
    Task<PreAuthorizationDto> UpdateAsync(int id, PreAuthorizationRequest request, CancellationToken cancellationToken);
    Task<PreAuthorizationDto> DecideAsync(int id, DecisionRequest request, CancellationToken cancellationToken);
}
