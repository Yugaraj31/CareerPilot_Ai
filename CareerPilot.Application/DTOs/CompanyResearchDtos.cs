using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record AddResearchSourceRequestDto(
    string SourceName,
    string? SourceUrl,
    ResearchSourceType SourceType,
    ResearchConfidenceLevel ConfidenceLevel,
    DateTime? PublishedAtUtc,
    string? Summary,
    bool FetchFromUrl);

public sealed record ResearchSourceDto(
    Guid Id,
    string SourceName,
    string? SourceUrl,
    ResearchSourceType SourceType,
    ResearchConfidenceLevel ConfidenceLevel,
    DateTime? PublishedAtUtc,
    DateTime CollectedAtUtc,
    string Summary);

public sealed record CompanyResearchDto(
    Guid Id,
    Guid CompanyId,
    string CompanyName,
    string? WebsiteUrl,
    string? Overview,
    string? Industry,
    string? ProductsAndServices,
    string? EngineeringTechStack,
    string? InterviewProcessSummary,
    string? RelevantJobRequirementsSummary,
    int CompletenessPercent,
    bool UsedAI,
    DateTime LastResearchedAtUtc,
    IReadOnlyList<ResearchSourceDto> OfficialSources,
    IReadOnlyList<ResearchSourceDto> PublicExperienceSources,
    IReadOnlyList<ResearchSourceDto> CommunityQuestionSources);