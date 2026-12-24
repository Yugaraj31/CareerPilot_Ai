using CareerPilot.Application.DTOs;
using CareerPilot.Application.Validators;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Services;

namespace CareerPilot.Tests;

public class CompanyResearchTests
{
    [Fact]
    public void AddResearchSourceValidator_Fails_WhenFetchFromUrlWithoutUrl()
    {
        var validator = new AddResearchSourceRequestValidator();
        var result = validator.Validate(new AddResearchSourceRequestDto(
            "Engineering Blog",
            null,
            ResearchSourceType.EngineeringBlog,
            ResearchConfidenceLevel.High,
            null,
            null,
            FetchFromUrl: true));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void CalculateCompleteness_Reaches100_WhenAllEvidenceCategoriesPresent()
    {
        var research = new CompanyResearch
        {
            Overview = "Cloud fintech company.",
            EngineeringTechStack = ".NET 10, MySQL, React",
            RelevantJobRequirementsSummary = "ASP.NET Core, Clean Architecture",
            Sources =
            [
                new ResearchSource { SourceType = ResearchSourceType.OfficialCompanyInfo, Summary = "Official about page." },
                new ResearchSource { SourceType = ResearchSourceType.PublicCandidateExperience, Summary = "Candidate interview review." }
            ]
        };

        var percent = CompanyResearchService.CalculateCompleteness(research);
        Assert.Equal(100, percent);
    }
}