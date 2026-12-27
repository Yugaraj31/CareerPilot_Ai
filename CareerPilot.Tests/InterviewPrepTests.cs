using CareerPilot.Application.DTOs;
using CareerPilot.Application.Validators;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Services;

namespace CareerPilot.Tests;

public class InterviewPrepTests
{
    [Fact]
    public void FallbackBank_IncludesOnlyRelevantTechnologiesForJob()
    {
        var templates = InterviewQuestionFallbackBank.SelectRelevant(
            ["C#", "ASP.NET Core", "MySQL", "React"],
            null,
            12);

        Assert.Contains(templates, t => t.Topic.Contains("ASP.NET Core"));
        Assert.Contains(templates, t => t.Topic.Contains("MySQL"));
        Assert.Contains(templates, t => t.Topic.Contains("React"));
        Assert.DoesNotContain(templates, t => t.Topic == "Angular");
    }

    [Fact]
    public void CreateQuestionValidator_RequiresSourceName_ForCommunityReportedQuestions()
    {
        var validator = new CreateInterviewQuestionRequestValidator();
        var result = validator.Validate(new CreateInterviewQuestionRequestDto(
            null,
            null,
            "System Design",
            QuestionCategory.SystemDesign,
            QuestionDifficulty.Advanced,
            "How would you design a rate limiter?",
            "Token bucket or sliding window.",
            "Explain distributed trade-offs.",
            null,
            [],
            QuestionSourceClassification.CommunityReported,
            SourceName: null,
            SourceUrl: null));

        Assert.False(result.IsValid);
    }
}