using CareerPilot.Application.DTOs;
using CareerPilot.Application.Validators;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Tests;

public class ApplicationValidatorsTests
{
    [Fact]
    public void RecruiterValidator_Fails_ForInvalidLinkedInUrl()
    {
        var validator = new AddRecruiterContactRequestValidator();
        var result = validator.Validate(new AddRecruiterContactRequestDto(
            "Priya HR", "priya@company.com", null, "not-a-url", null));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void InterviewRoundValidator_Passes_ForValidRound()
    {
        var validator = new UpsertInterviewRoundRequestValidator();
        var result = validator.Validate(new UpsertInterviewRoundRequestDto(
            1,
            "Technical .NET & Architecture Round",
            DateTime.UtcNow.AddDays(3),
            "Arjun Lead",
            "https://meet.example.com/interview",
            InterviewRoundStatus.Scheduled,
            null));

        Assert.True(result.IsValid);
    }
}