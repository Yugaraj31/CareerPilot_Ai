using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record CandidatePreferencesDto(
    decimal? ExpectedSalary,
    string SalaryCurrency,
    int? NoticePeriodDays,
    string? PreferredJobLocations,
    EmploymentType PreferredEmploymentType,
    RemotePreference RemotePreference);

public sealed record CandidateSkillDto(
    Guid Id,
    string Name,
    string? Category,
    SkillProficiency Proficiency,
    decimal? YearsOfExperience);

public sealed record UpsertSkillRequestDto(
    string Name,
    string? Category,
    SkillProficiency Proficiency,
    decimal? YearsOfExperience);

public sealed record CandidateExperienceDto(
    Guid Id,
    string CompanyName,
    string JobTitle,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsCurrent,
    string? Description);

public sealed record UpsertExperienceRequestDto(
    string CompanyName,
    string JobTitle,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsCurrent,
    string? Description);

public sealed record CandidateEducationDto(
    Guid Id,
    string Institution,
    string Degree,
    string? FieldOfStudy,
    int StartYear,
    int? EndYear,
    string? Grade);

public sealed record UpsertEducationRequestDto(
    string Institution,
    string Degree,
    string? FieldOfStudy,
    int StartYear,
    int? EndYear,
    string? Grade);

public sealed record CandidateCertificationDto(
    Guid Id,
    string Name,
    string IssuingOrganization,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? CredentialId,
    string? CredentialUrl);

public sealed record UpsertCertificationRequestDto(
    string Name,
    string IssuingOrganization,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? CredentialId,
    string? CredentialUrl);

public sealed record CandidateProfileDto(
    Guid ProfileId,
    Guid UserId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string? Location,
    string? CountryPreference,
    string? CurrentJobTitle,
    decimal TotalExperienceYears,
    string? Summary,
    string? PortfolioUrl,
    string? GitHubUrl,
    string? LinkedInUrl,
    CandidatePreferencesDto Preferences,
    IReadOnlyList<CandidateSkillDto> Skills,
    IReadOnlyList<CandidateExperienceDto> Experiences,
    IReadOnlyList<CandidateEducationDto> Education,
    IReadOnlyList<CandidateCertificationDto> Certifications,
    DateTime? UpdatedAtUtc);

public sealed record UpsertCandidateProfileRequestDto(
    string FullName,
    string? PhoneNumber,
    string? Location,
    string? CountryPreference,
    string? CurrentJobTitle,
    decimal TotalExperienceYears,
    string? Summary,
    string? PortfolioUrl,
    string? GitHubUrl,
    string? LinkedInUrl,
    CandidatePreferencesDto Preferences);