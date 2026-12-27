using System.Text.Json;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Infrastructure.Services;

public sealed class StudyPlannerService : IStudyPlannerService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly IServiceProvider _serviceProvider;

    public StudyPlannerService(CareerPilotDbContext dbContext, IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public async Task<StudyPlanDetailDto> GeneratePlanAsync(
        Guid userId,
        GenerateStudyPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        JobPosting? job = null;
        var missingSkills = new List<string>();
        var targetTopics = new List<string>();

        if (request.JobPostingId.HasValue)
        {
            job = await _dbContext.JobPostings
                .Include(j => j.Company)
                .Include(j => j.Requirement)
                .FirstOrDefaultAsync(
                    j => j.Id == request.JobPostingId.Value && (j.CreatedByUserId == null || j.CreatedByUserId == userId),
                    cancellationToken)
                ?? throw new KeyNotFoundException("Job posting not found.");

            var match = await _dbContext.JobMatchScores
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.CandidateProfileId == profile.Id && m.JobPostingId == job.Id, cancellationToken);

            if (match is not null)
            {
                missingSkills = Deserialize(match.MissingSkillsJson)
                    .Concat(Deserialize(match.PartiallyMatchingSkillsJson))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            if (job.Requirement is not null)
            {
                targetTopics.AddRange(Deserialize(job.Requirement.RequiredSkillsJson));
                targetTopics.AddRange(Deserialize(job.Requirement.DatabasesJson));
                targetTopics.AddRange(Deserialize(job.Requirement.ArchitectureRequirementsJson));
            }
        }

        if (targetTopics.Count == 0)
        {
            targetTopics.AddRange(["C# & OOP", "ASP.NET Core Web API", "Entity Framework Core", "MySQL & SQL Indexing", "React & TypeScript", "System Design", "STAR Behavioral"]);
        }

        var orderedTopics = missingSkills
            .Concat(targetTopics)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(12)
            .ToList();

        var totalDays = ResolvePlanDays(request.Mode, request.InterviewDateUtc, DateTime.UtcNow);
        var title = !string.IsNullOrWhiteSpace(request.Title)
            ? request.Title.Trim()
            : job is not null
                ? $"{job.Company.Name} — {job.Title} Prep ({request.Mode})"
                : $".NET Full Stack Interview Prep ({request.Mode})";

        var plan = new StudyPlan
        {
            CandidateProfileId = profile.Id,
            JobPostingId = job?.Id,
            Title = title.Length > 200 ? title[..200] : title,
            Mode = request.Mode,
            TotalDays = totalDays,
            DailyStudyHours = request.DailyStudyHours,
            InterviewDateUtc = request.InterviewDateUtc,
            CompletionPercent = 0
        };

        var startDate = DateOnly.FromDateTime(DateTime.UtcNow);
        var minutesPerDay = (int)Math.Round(request.DailyStudyHours * 60m);

        for (int dayIndex = 0; dayIndex < totalDays; dayIndex++)
        {
            var day = new StudyDay
            {
                DayNumber = dayIndex + 1,
                ScheduledDate = startDate.AddDays(dayIndex),
                Title = dayIndex == totalDays - 1 ? "Revision, Mock Q&A & Weak Topics" : $"Day {dayIndex + 1} Focus",
                TargetHours = request.DailyStudyHours
            };

            var topicsForDay = orderedTopics
                .Where((_, idx) => idx % totalDays == dayIndex)
                .DefaultIfEmpty(orderedTopics[dayIndex % orderedTopics.Count])
                .ToList();

            var minutesEach = Math.Max(30, minutesPerDay / topicsForDay.Count);
            foreach (var topicName in topicsForDay)
            {
                var isWeak = missingSkills.Contains(topicName, StringComparer.OrdinalIgnoreCase);
                day.Topics.Add(new StudyTopic
                {
                    TopicName = topicName,
                    LessonSummary = BuildLessonSummary(topicName, isWeak),
                    EstimatedMinutes = minutesEach,
                    IsWeakTopic = isWeak,
                    NextRevisionAtUtc = DateTime.UtcNow.AddDays(Math.Min(dayIndex + 2, totalDays))
                });
            }

            plan.Days.Add(day);
        }

        foreach (var topic in orderedTopics.Take(6))
        {
            plan.Flashcards.Add(new Flashcard
            {
                TopicName = topic,
                FrontQuestion = $"What are the core trade-offs, pitfalls, and real-world use cases of {topic}?",
                BackAnswer = $"Explain architecture role, performance/security considerations, and one production example using {topic}.",
                MasteryLevel = 0,
                NextReviewAtUtc = DateTime.UtcNow.AddDays(1)
            });
        }

        plan.CodingExercises.Add(new CodingExercise
        {
            TopicName = "C# & Algorithms",
            Title = "Deduplicate and Rank Job Matches in O(n log n)",
            Difficulty = QuestionDifficulty.Intermediate,
            Prompt = "Given a list of job postings with duplicate titles/companies, return the top K unique jobs sorted by match score descending.",
            Hints = "Use a HashSet<string> with StringComparer.OrdinalIgnoreCase and OrderByDescending.",
            SampleSolution = "jobs.GroupBy(j => $\"{j.Company}:{j.Title}\", StringComparer.OrdinalIgnoreCase).Select(g => g.OrderByDescending(x => x.Score).First()).OrderByDescending(x => x.Score).Take(k);"
        });

        plan.CodingExercises.Add(new CodingExercise
        {
            TopicName = "SQL & MySQL",
            Title = "Application Funnel Conversion Query",
            Difficulty = QuestionDifficulty.Intermediate,
            Prompt = "Write a MySQL query returning counts of Applied, Shortlisted, InterviewScheduled, and OfferReceived per month.",
            Hints = "Use conditional aggregation: SUM(CASE WHEN Status = ... THEN 1 ELSE 0 END).",
            SampleSolution = "SELECT DATE_FORMAT(AppliedAtUtc, '%Y-%m') AS Month, COUNT(*) AS Total, SUM(Status = 7) AS Shortlisted FROM JobApplications GROUP BY Month;"
        });

        _dbContext.StudyPlans.Add(plan);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(userId, plan.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<StudyPlanSummaryDto>> ListPlansAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var plans = await _dbContext.StudyPlans
            .AsNoTracking()
            .Include(p => p.Days).ThenInclude(d => d.Topics)
            .Where(p => p.CandidateProfileId == profile.Id)
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return plans.Select(p => new StudyPlanSummaryDto(
            p.Id,
            p.JobPostingId,
            p.Title,
            p.Mode,
            p.TotalDays,
            p.DailyStudyHours,
            p.InterviewDateUtc,
            p.CompletionPercent,
            p.Days.SelectMany(d => d.Topics).Count(t => t.IsWeakTopic && !t.IsCompleted),
            p.CreatedAtUtc)).ToList();
    }

    public async Task<StudyPlanDetailDto> GetByIdAsync(Guid userId, Guid planId, CancellationToken cancellationToken = default)
    {
        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);
        return MapDetail(plan);
    }

    public async Task<StudyPlanDetailDto> UpdateTopicAsync(
        Guid userId,
        Guid planId,
        Guid topicId,
        UpdateStudyTopicRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);
        var topic = plan.Days.SelectMany(d => d.Topics).FirstOrDefault(t => t.Id == topicId)
            ?? throw new KeyNotFoundException("Study topic not found.");

        topic.IsCompleted = request.IsCompleted;
        topic.IsWeakTopic = request.IsWeakTopic;
        topic.ConfidenceRating = request.ConfidenceRating;
        topic.CompletedAtUtc = request.IsCompleted ? (topic.CompletedAtUtc ?? DateTime.UtcNow) : null;
        topic.NextRevisionAtUtc = request.NextRevisionAtUtc ?? topic.NextRevisionAtUtc;

        foreach (var day in plan.Days)
        {
            day.IsCompleted = day.Topics.Count > 0 && day.Topics.All(t => t.IsCompleted);
        }

        plan.CompletionPercent = CalculateCompletionPercent(plan.Days.SelectMany(d => d.Topics));

        if (request.MinutesSpent > 0 || request.IsCompleted)
        {
            _dbContext.StudyProgress.Add(new StudyProgress
            {
                StudyPlanId = plan.Id,
                StudyTopicId = topic.Id,
                ActivitySummary = $"{(request.IsCompleted ? "Completed" : "Reviewed")} {topic.TopicName}",
                MinutesSpent = request.MinutesSpent,
                RecordedAtUtc = DateTime.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapDetail(plan);
    }

    public async Task<StudyNoteDto> AddNoteAsync(
        Guid userId,
        Guid planId,
        CreateStudyNoteRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);
        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);

        var note = new StudyNote
        {
            StudyPlanId = plan.Id,
            StudyTopicId = request.StudyTopicId,
            Title = request.Title.Trim(),
            Content = request.Content.Trim()
        };

        _dbContext.StudyNotes.Add(note);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new StudyNoteDto(note.Id, note.StudyTopicId, note.Title, note.Content, note.CreatedAtUtc);
    }

    public async Task<FlashcardDto> UpdateFlashcardAsync(
        Guid userId,
        Guid planId,
        Guid flashcardId,
        UpdateFlashcardRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);
        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);

        var card = plan.Flashcards.FirstOrDefault(f => f.Id == flashcardId)
            ?? throw new KeyNotFoundException("Flashcard not found.");

        card.MasteryLevel = request.MasteryLevel;
        card.NextReviewAtUtc = request.NextReviewAtUtc ?? DateTime.UtcNow.AddDays(Math.Max(1, request.MasteryLevel));
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new FlashcardDto(card.Id, card.TopicName, card.FrontQuestion, card.BackAnswer, card.MasteryLevel, card.NextReviewAtUtc);
    }

    public async Task<CodingExerciseDto> UpdateExerciseAsync(
        Guid userId,
        Guid planId,
        Guid exerciseId,
        UpdateCodingExerciseRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);
        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);

        var exercise = plan.CodingExercises.FirstOrDefault(e => e.Id == exerciseId)
            ?? throw new KeyNotFoundException("Coding exercise not found.");

        exercise.CandidateSolution = request.CandidateSolution;
        exercise.IsCompleted = request.IsCompleted;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CodingExerciseDto(exercise.Id, exercise.TopicName, exercise.Title, exercise.Difficulty, exercise.Prompt, exercise.Hints, exercise.SampleSolution, exercise.CandidateSolution, exercise.IsCompleted);
    }

    public async Task DeletePlanAsync(Guid userId, Guid planId, CancellationToken cancellationToken = default)
    {
        var plan = await LoadOwnedPlanAsync(userId, planId, cancellationToken);
        _dbContext.StudyPlans.Remove(plan);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public static int ResolvePlanDays(StudyPlanMode mode, DateTime? interviewDateUtc, DateTime nowUtc)
    {
        var defaultDays = mode switch
        {
            StudyPlanMode.Quick => 2,
            StudyPlanMode.Standard => 6,
            StudyPlanMode.Deep => 14,
            _ => 6
        };

        if (!interviewDateUtc.HasValue) return defaultDays;

        var daysUntil = (int)Math.Ceiling((interviewDateUtc.Value.Date - nowUtc.Date).TotalDays);
        if (daysUntil <= 0) return 1;

        return mode switch
        {
            StudyPlanMode.Quick => Math.Clamp(daysUntil, 1, 2),
            StudyPlanMode.Standard => Math.Clamp(daysUntil, 3, 7),
            StudyPlanMode.Deep => Math.Clamp(daysUntil, 7, 28),
            _ => defaultDays
        };
    }

    public static int CalculateCompletionPercent(IEnumerable<StudyTopic> topics)
    {
        var list = topics.ToList();
        if (list.Count == 0) return 0;
        var completed = list.Count(t => t.IsCompleted);
        return (int)Math.Round((completed * 100m) / list.Count);
    }

    private static string BuildLessonSummary(string topic, bool isWeak)
    {
        var priorityTag = isWeak ? "[Weak/Gap Priority] " : string.Empty;
        return $"{priorityTag}Review core concepts of {topic}, write 2 concise code/architecture examples, and practice explaining trade-offs aloud in under 2 minutes.";
    }

    private async Task<StudyPlan> LoadOwnedPlanAsync(Guid userId, Guid planId, CancellationToken cancellationToken)
    {
        var plan = await _dbContext.StudyPlans
            .Include(p => p.CandidateProfile)
            .Include(p => p.Days).ThenInclude(d => d.Topics)
            .Include(p => p.Flashcards)
            .Include(p => p.CodingExercises)
            .Include(p => p.Notes)
            .FirstOrDefaultAsync(p => p.Id == planId && p.CandidateProfile.UserId == userId, cancellationToken);

        return plan ?? throw new KeyNotFoundException("Study plan not found.");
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

    private static StudyPlanDetailDto MapDetail(StudyPlan plan)
    {
        var weakTopics = plan.Days
            .SelectMany(d => d.Topics)
            .Where(t => t.IsWeakTopic && !t.IsCompleted)
            .Select(t => t.TopicName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new StudyPlanDetailDto(
            plan.Id,
            plan.JobPostingId,
            plan.Title,
            plan.Mode,
            plan.TotalDays,
            plan.DailyStudyHours,
            plan.InterviewDateUtc,
            plan.CompletionPercent,
            weakTopics,
            plan.Days.OrderBy(d => d.DayNumber).Select(d => new StudyDayDto(
                d.Id,
                d.DayNumber,
                d.ScheduledDate,
                d.Title,
                d.TargetHours,
                d.IsCompleted,
                d.Topics.Select(t => new StudyTopicDto(
                    t.Id, t.TopicName, t.LessonSummary, t.EstimatedMinutes, t.IsCompleted,
                    t.IsWeakTopic, t.ConfidenceRating, t.CompletedAtUtc, t.NextRevisionAtUtc)).ToList())).ToList(),
            plan.Flashcards.Select(f => new FlashcardDto(f.Id, f.TopicName, f.FrontQuestion, f.BackAnswer, f.MasteryLevel, f.NextReviewAtUtc)).ToList(),
            plan.CodingExercises.Select(e => new CodingExerciseDto(e.Id, e.TopicName, e.Title, e.Difficulty, e.Prompt, e.Hints, e.SampleSolution, e.CandidateSolution, e.IsCompleted)).ToList(),
            plan.Notes.OrderByDescending(n => n.CreatedAtUtc).Select(n => new StudyNoteDto(n.Id, n.StudyTopicId, n.Title, n.Content, n.CreatedAtUtc)).ToList(),
            plan.CreatedAtUtc);
    }

    private static IReadOnlyList<string> Deserialize(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];
}