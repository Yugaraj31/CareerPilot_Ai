using CareerPilot.Application.DTOs;
using CareerPilot.Application.Validators;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Tests;

public class ProfileValidatorsTests
{
    [Fact]
    public void ProfileValidator_Passes_ForDotNetFullStackProfile()
    {
        var validator = new UpsertCandidateProfileRequestValidator();
        var request = new UpsertCandidateProfileRequestDto(
            FullName: "Yugaraj Dev",
            PhoneNumber: "+91-9876543210",
            Location: "Bengaluru, India",
            CountryPreference: "India / Remote",
            CurrentJobTitle: ".NET Full Stack Developer",
            TotalExperienceYears: 3.5m,
            Summary: "3.5 years building ASP.NET Core Web APIs, EF Core, MySQL/SQL Server, and React TypeScript apps.",
            PortfolioUrl: "https://example.dev",
            GitHubUrl: "https://github.com/example",
            LinkedInUrl: "https://linkedin.com/in/example",
            Preferences: new CandidatePreferencesDto(
                ExpectedSalary: 1800000m,
                SalaryCurrency: "INR",
                NoticePeriodDays: 30,
                PreferredJobLocations: "Bengaluru, Hyderabad, Remote",
                PreferredEmploymentType: EmploymentType.FullTime,
                RemotePreference: RemotePreference.Hybrid));

        var result = validator.Validate(request);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ProfileValidator_Fails_WhenGitHubUrlIsInvalid()
    {
        var validator = new UpsertCandidateProfileRequestValidator();
        var request = new UpsertCandidateProfileRequestDto(
            FullName: "Yugaraj Dev",
            PhoneNumber: null,
            Location: null,
            CountryPreference: null,
            CurrentJobTitle: ".NET Developer",
            TotalExperienceYears: 3.5m,
            Summary: null,
            PortfolioUrl: null,
            GitHubUrl: "javascript:alert(1)",
            LinkedInUrl: null,
            Preferences: new CandidatePreferencesDto(null, "USD", null, null, EmploymentType.FullTime, RemotePreference.Any));

        var result = validator.Validate(request);
        Assert.False(result.IsValid);
    }

    [Fact]
    public void ExperienceValidator_Fails_WhenEndDateIsBeforeStartDate()
    {
        var validator = new UpsertExperienceRequestValidator();
        var request = new UpsertExperienceRequestDto(
            CompanyName: "Acme Corp",
            JobTitle: "Software Engineer",
            Location: "Remote",
            StartDate: new DateOnly(2024, 5, 1),
            EndDate: new DateOnly(2023, 5, 1),
            IsCurrent: false,
            Description: null);

        var result = validator.Validate(request);
        Assert.False(result.IsValid);
    }
}