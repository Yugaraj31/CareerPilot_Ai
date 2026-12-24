using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record CreateJobSourceRequestDto(
    string Name,
    string ProviderKey,
    string BoardTokenOrFeedUrl,
    string? CompanyWebsiteUrl);

public sealed record JobSourceDto(
    Guid Id,
    string Name,
    JobSourceType SourceType,
    string? ProviderKey,
    string? BoardTokenOrFeedUrl,
    bool IsActive,
    DateTime? LastSyncedAtUtc);

public sealed record JobSyncResultDto(
    Guid SourceId,
    string SourceName,
    int FetchedCount,
    int AddedCount,
    int UpdatedCount,
    int ExpiredCount,
    DateTime SyncedAtUtc);