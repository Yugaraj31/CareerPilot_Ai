using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Infrastructure.Services;

public sealed class DashboardService : IDashboardService
{
    public const string ReadinessDisclaimer =
        "This readiness score reflects recorded preparation activity only and is not a hiring probability.";

    private readonly CareerPilotDbContext _dbContext;

    public DashboardService(CareerPilotDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<InterviewReadinessDto> GetReadinessAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var topics = await _dbContext.StudyTopics
            .AsNoTracking()
            .Where(t => t.StudyDay.StudyPlan.CandidateProfileId == profile.Id)
            .ToListAsync(cancellationToken);

        var exercises = await _dbContext.CodingExercises
            .AsNoTracking()
            .Where(e => e.StudyPlan.CandidateProfileId == profile.Id)
            .ToListAsync(cancellationToken);

        var mockScores = await _dbContext.MockInterviews
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id && m.OverallScore.HasValue)
            .Select(m => m.OverallScore!.Value)
            .ToListAsync(cancellationToken);

        var matchScores = await _dbContext.JobMatchScores
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id)
            .Select(m => m.OverallScore)
            .ToListAsync(cancellationToken);

        var companyIds = await _dbContext.JobApplications
            .AsNoTracking()
            .Where(a => a.CandidateProfileId == profile.Id)
            .Select(a => a.JobPosting.CompanyId)
            .Distinct()
            .ToListAsync(cancellationToken);

        var researchScores = companyIds.Count == 0
            ? []
            : await _dbContext.CompanyResearch
                .AsNoTracking()
                .Where(r => companyIds.Contains(r.CompanyId))
                .Select(r => r.CompletenessPercent)
                .ToListAsync(cancellationToken);

        var upcomingInterviews = await _dbContext.InterviewRounds
            .AsNoTracking()
            .Include(r => r.JobApplication).ThenInclude(a => a.JobPosting).ThenInclude(j => j.Company)
            .Where(r => r.JobApplication.CandidateProfileId == profile.Id
                && r.Status == InterviewRoundStatus.Scheduled
                && r.ScheduledAtUtc >= DateTime.UtcNow)
            .OrderBy(r => r.ScheduledAtUtc)
            .Take(5)
            .Select(r => new UpcomingInterviewDto(
                r.JobApplicationId,
                r.JobApplication.JobPosting.Company.Name,
                r.JobApplication.JobPosting.Title,
                r.RoundNumber,
                r.RoundTitle,
                r.ScheduledAtUtc))
            .ToListAsync(cancellationToken);

        var topicPct = topics.Count == 0 ? 0 : (int)Math.Round(topics.Count(t => t.IsCompleted) * 100m / topics.Count);
        var exercisePct = exercises.Count == 0 ? 0 : (int)Math.Round(exercises.Count(e => e.IsCompleted) * 100m / exercises.Count);
        int? avgMock = mockScores.Count == 0 ? null : (int)Math.Round(mockScores.Average());
        int? avgMatch = matchScores.Count == 0 ? null : (int)Math.Round(matchScores.Average());
        var researchPct = researchScores.Count == 0 ? 0 : (int)Math.Round(researchScores.Average());

        var weakTopics = topics
            .Where(t => t.IsWeakTopic && !t.IsCompleted)
            .Select(t => t.TopicName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(8)
            .ToList();

        var overallReadiness = ComputeReadinessScore(topicPct, exercisePct, avgMock ?? 0, researchPct);

        var nextActions = new List<string>();
        if (topics.Count == 0) nextActions.Add("Generate a Study Plan for your target job.");
        if (weakTopics.Count > 0) nextActions.Add($"Revise weak topics: {string.Join(", ", weakTopics.Take(3))}.");
        if (mockScores.Count == 0) nextActions.Add("Complete at least 1 AI Mock Interview session.");
        if (researchPct < 60 && companyIds.Count > 0) nextActions.Add("Add official company research sources for active applications.");

        return new InterviewReadinessDto(
            overallReadiness,
            topicPct,
            exercisePct,
            avgMock,
            avgMatch,
            researchPct,
            weakTopics,
            upcomingInterviews,
            nextActions,
            ReadinessDisclaimer);
    }

    public async Task<AnalyticsDashboardDto> GetAnalyticsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var totalJobs = await _dbContext.JobPostings
            .AsNoTracking()
            .CountAsync(j => j.CreatedByUserId == null || j.CreatedByUserId == userId, cancellationToken);

        var savedCount = await _dbContext.SavedJobs
            .AsNoTracking()
            .CountAsync(s => s.CandidateProfileId == profile.Id, cancellationToken);

        var apps = await _dbContext.JobApplications
            .AsNoTracking()
            .Where(a => a.CandidateProfileId == profile.Id)
            .ToListAsync(cancellationToken);

        var submitted = apps.Count(a => a.SubmissionVerified || a.Status >= ApplicationStatus.Applied);
        var shortlisted = apps.Count(a => a.Status is ApplicationStatus.Shortlisted or ApplicationStatus.Assessment or ApplicationStatus.InterviewScheduled or ApplicationStatus.InterviewCompleted or ApplicationStatus.OfferReceived);
        var interviews = apps.Count(a => a.Status is ApplicationStatus.InterviewScheduled or ApplicationStatus.InterviewCompleted or ApplicationStatus.OfferReceived);
        var rejections = apps.Count(a => a.Status == ApplicationStatus.Rejected);
        var offers = apps.Count(a => a.Status == ApplicationStatus.OfferReceived);

        var appliedToShortlist = submitted == 0 ? 0m : Math.Round(shortlisted * 100m / submitted, 1);
        var shortlistToInterview = shortlisted == 0 ? 0m : Math.Round(interviews * 100m / shortlisted, 1);

        var matchScores = await _dbContext.JobMatchScores
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id)
            .Select(m => m.OverallScore)
            .ToListAsync(cancellationToken);

        var studyPlans = await _dbContext.StudyPlans
            .AsNoTracking()
            .Where(p => p.CandidateProfileId == profile.Id)
            .Select(p => p.CompletionPercent)
            .ToListAsync(cancellationToken);

        var studyTopics = await _dbContext.StudyTopics
            .AsNoTracking()
            .Where(t => t.StudyDay.StudyPlan.CandidateProfileId == profile.Id && t.CompletedAtUtc.HasValue)
            .Select(t => t.CompletedAtUtc!.Value)
            .ToListAsync(cancellationToken);

        var mocks = await _dbContext.MockInterviews
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id && m.CompletedAtUtc.HasValue)
            .Select(m => m.CompletedAtUtc!.Value)
            .ToListAsync(cancellationToken);

        var weekly = new List<WeeklyActivityPointDto>();
        var today = DateTime.UtcNow.Date;
        for (int w = 3; w >= 0; w--)
        {
            var weekEnd = today.AddDays(-w * 7 + 1);
            var weekStart = weekEnd.AddDays(-7);

            weekly.Add(new WeeklyActivityPointDto(
                WeekLabel: $"W-{w + 1}",
                ApplicationsSubmitted: apps.Count(a => a.AppliedAtUtc >= weekStart && a.AppliedAtUtc < weekEnd),
                StudyTopicsCompleted: studyTopics.Count(dt => dt >= weekStart && dt < weekEnd),
                MockInterviewsCompleted: mocks.Count(dt => dt >= weekStart && dt < weekEnd)));
        }

        return new AnalyticsDashboardDto(
            totalJobs,
            savedCount,
            submitted,
            shortlisted,
            interviews,
            rejections,
            offers,
            appliedToShortlist,
            shortlistToInterview,
            matchScores.Count == 0 ? null : Math.Round((decimal)matchScores.Average(), 1),
            studyPlans.Count == 0 ? 0 : (int)Math.Round(studyPlans.Average()),
            weekly);
    }

    public static int ComputeReadinessScore(int topicPct, int exercisePct, int mockScore, int researchPct)
    {
        var weighted = (topicPct * 0.35) + (exercisePct * 0.25) + (mockScore * 0.25) + (researchPct * 0.15);
        return Math.Clamp((int)Math.Round(weighted), 0, 100);
    }

    private async Task<CandidateProfile> GetOrCreateProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _dbContext.CandidateProfiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is not null) return profile;

        profile = new CandidateProfile { UserId = userId, Preferences = new CandidatePreferences() };
        _dbContext.CandidateProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }
}