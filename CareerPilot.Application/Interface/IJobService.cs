using CareerPilot.Application.DTOs;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.Interfaces;

public interface IJobService
{
    Task<JobDetailDto> CreateJobAsync(Guid userId, CreateJobPostingRequestDto request, CancellationToken cancellationToken = default);
    Task<PagedResultDto<JobSummaryDto>> ListJobsAsync(
        Guid userId,
        string? search,
        string? company,
        string? country,
        JobRemoteType? remoteType,
        bool includeExpired,
        bool savedOnly,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<JobDetailDto> GetByIdAsync(Guid userId, Guid jobId, CancellationToken cancellationToken = default);
    Task<JobMatchScoreDto> CalculateMatchAsync(Guid userId, Guid jobId, Guid? resumeId, CancellationToken cancellationToken = default);
    Task SaveJobAsync(Guid userId, Guid jobId, string? notes, CancellationToken cancellationToken = default);
    Task UnsaveJobAsync(Guid userId, Guid jobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<JobSummaryDto>> GetMorningPicksAsync(Guid userId, int limit = 6, CancellationToken cancellationToken = default);
}