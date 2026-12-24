using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);

public sealed record CreateJobPostingRequestDto(
    string CompanyName,
    string Title,
    string Description,
    string? Location,
    string? Country,
    JobRemoteType RemoteType,
    EmploymentType EmploymentType,
    string? SalaryRangeText,
    string? OriginalUrl);

public sealed record JobRequirementDto(
    decimal? RequiredExperienceYears,
    IReadOnlyList<string> RequiredSkills,
    IReadOnlyList<string> PreferredSkills,
    IReadOnlyList<string> Responsibilities,
    IReadOnlyList<string> EducationRequirements,
    IReadOnlyList<string> CloudRequirements,
    IReadOnlyList<string> Frameworks,
    IReadOnlyList<string> Databases,
    IReadOnlyList<string> ArchitectureRequirements,
    string? LocationRequirement,
    bool UsedAI);

public sealed record MatchCriteriaBreakdownDto(
    int TechnicalSkillsScore,
    int ExperienceScore,
    int ResponsibilitiesScore,
    int EducationScore,
    int LocationScore,
    int OtherRequirementsScore);

public sealed record JobMatchScoreDto(
    Guid JobPostingId,
    Guid? ResumeId,
    int OverallScore,
    MatchCriteriaBreakdownDto Breakdown,
    IReadOnlyList<string> MatchingSkills,
    IReadOnlyList<string> PartiallyMatchingSkills,
    IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> ExperienceGaps,
    IReadOnlyList<string> CandidateStrengths,
    IReadOnlyList<string> Suggestions,
    string Disclaimer,
    DateTime CalculatedAtUtc);

public sealed record JobSummaryDto(
    Guid Id,
    string Title,
    string CompanyName,
    string? Location,
    JobRemoteType RemoteType,
    EmploymentType EmploymentType,
    string? SalaryRangeText,
    bool IsSaved,
    int? LatestMatchScore,
    DateTime DiscoveredAtUtc);

public sealed record JobDetailDto(
    Guid Id,
    string Title,
    string CompanyName,
    string? Location,
    string? Country,
    JobRemoteType RemoteType,
    EmploymentType EmploymentType,
    string? SalaryRangeText,
    string? OriginalUrl,
    string Description,
    bool IsSaved,
    DateTime DiscoveredAtUtc,
    JobRequirementDto? Requirements,
    JobMatchScoreDto? LatestMatch);

public sealed record CalculateMatchRequestDto(Guid? ResumeId);

public sealed record SaveJobRequestDto(string? Notes);