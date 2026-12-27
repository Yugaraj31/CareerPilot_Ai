using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Services;

namespace CareerPilot.Tests;

public class StudyPlannerTests
{
    [Fact]
    public void ResolvePlanDays_RespectsModesAndInterviewDate()
    {
        var now = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc);

        Assert.Equal(2, StudyPlannerService.ResolvePlanDays(StudyPlanMode.Quick, null, now));
        Assert.Equal(6, StudyPlannerService.ResolvePlanDays(StudyPlanMode.Standard, null, now));
        Assert.Equal(14, StudyPlannerService.ResolvePlanDays(StudyPlanMode.Deep, null, now));
        Assert.Equal(4, StudyPlannerService.ResolvePlanDays(StudyPlanMode.Standard, now.AddDays(4), now));
    }

    [Fact]
    public void CalculateCompletionPercent_ComputesAccuratePercentage()
    {
        var topics = new List<StudyTopic>
        {
            new() { TopicName = "C#", IsCompleted = true },
            new() { TopicName = "MySQL", IsCompleted = true },
            new() { TopicName = "Docker", IsCompleted = false },
            new() { TopicName = "React", IsCompleted = false }
        };

        Assert.Equal(50, StudyPlannerService.CalculateCompletionPercent(topics));
    }
}