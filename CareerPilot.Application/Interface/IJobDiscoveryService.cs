using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface IJobDiscoveryService
{
    Task<JobSourceDto> CreateSourceAsync(CreateJobSourceRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobSourceDto>> ListSourcesAsync(CancellationToken cancellationToken = default);
    Task<JobSyncResultDto> SyncSourceAsync(Guid sourceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobSyncResultDto>> SyncAllActiveSourcesAsync(CancellationToken cancellationToken = default);
}