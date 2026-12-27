using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Application.DTOs;

public sealed record UpcomingInterviewDto(
    Guid ApplicationId,
    string CompanyName,
    string JobTitle,
    int RoundNumber,
    string RoundTitle,
    DateTime? ScheduledAtUtc);

public sealed record InterviewReadinessDto(
    int OverallReadinessScore,
    int TechnicalTopicCompletionPercent,
    int CodingExerciseCompletionPercent,
    int? AverageMockInterviewScore,
    int? AverageResumeJobMatchScore,
    int CompanyResearchCompletionPercent,
    IReadOnlyList<string> WeakTopics,
    IReadOnlyList<UpcomingInterviewDto> UpcomingInterviews,
    IReadOnlyList<string> RecommendedNextActions,
    string Disclaimer);

public sealed record WeeklyActivityPointDto(
    string WeekLabel,
    int ApplicationsSubmitted,
    int StudyTopicsCompleted,
    int MockInterviewsCompleted);

public sealed record AnalyticsDashboardDto(
    int TotalJobsDiscovered,
    int SavedJobsCount,
    int ApplicationsSubmittedCount,
    int ShortlistedCount,
    int InterviewsScheduledCount,
    int RejectionsCount,
    int OffersCount,
    decimal AppliedToShortlistedRatePercent,
    decimal ShortlistedToInterviewRatePercent,
    decimal? AverageJobMatchScore,
    int OverallStudyProgressPercent,
    IReadOnlyList<WeeklyActivityPointDto> WeeklyActivity);