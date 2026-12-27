using CareerPilot.Infrastructure.Services;

namespace CareerPilot.Tests;

public class MockInterviewAndDashboardTests
{
    [Fact]
    public void DeterministicEvaluator_ScoresDetailedAnswerHigher_AndIncludesDisclaimer()
    {
        const string reference = "Use AsNoTracking for read-only queries and composite indexes on CandidateProfileId and Status.";
        var weak = MockInterviewEvaluator.EvaluateDeterministic("EF Core", reference, "Use EF Core.");
        var strong = MockInterviewEvaluator.EvaluateDeterministic(
            "EF Core",
            reference,
            "In our production project, we use AsNoTracking on read-only queries and composite indexes on CandidateProfileId and Status to prevent N+1 queries and improve latency.");

        Assert.True(strong.OverallQuestionScore > weak.OverallQuestionScore);
        Assert.Contains("not equivalent", strong.Disclaimer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ComputeReadinessScore_ReturnsWeightedPercentage()
    {
        var score = DashboardService.ComputeReadinessScore(topicPct: 80, exercisePct: 60, mockScore: 70, researchPct: 100);
        Assert.InRange(score, 70, 80);
    }
}