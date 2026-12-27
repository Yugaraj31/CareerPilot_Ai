using System.Text.Json;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Infrastructure.Services;

public sealed class MockInterviewService : IMockInterviewService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly MockInterviewEvaluator _evaluator;
    private readonly IServiceProvider _serviceProvider;

    public MockInterviewService(
        CareerPilotDbContext dbContext,
        MockInterviewEvaluator evaluator,
        IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _evaluator = evaluator;
        _serviceProvider = serviceProvider;
    }

    public async Task<MockInterviewSessionDto> StartAsync(
        Guid userId,
        StartMockInterviewRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var relevantTech = new List<string>();
        Guid? companyId = request.CompanyId;

        if (request.JobPostingId.HasValue)
        {
            var job = await _dbContext.JobPostings
                .Include(j => j.Requirement)
                .FirstOrDefaultAsync(j => j.Id == request.JobPostingId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("Job posting not found.");

            companyId ??= job.CompanyId;
            if (job.Requirement is not null)
            {
                relevantTech.AddRange(Deserialize(job.Requirement.RequiredSkillsJson));
                relevantTech.AddRange(Deserialize(job.Requirement.DatabasesJson));
            }
        }

        if (relevantTech.Count == 0)
        {
            relevantTech.AddRange(["C#", "ASP.NET Core", "EF Core", "MySQL", "React", "System Design"]);
        }

        var templates = InterviewQuestionFallbackBank.SelectRelevant(relevantTech, request.Difficulty, request.QuestionCount);
        var session = new MockInterview
        {
            CandidateProfileId = profile.Id,
            CompanyId = companyId,
            JobPostingId = request.JobPostingId,
            InterviewType = request.InterviewType,
            Difficulty = request.Difficulty,
            Status = MockInterviewStatus.InProgress,
            CurrentQuestionIndex = 0
        };

        int order = 0;
        foreach (var t in templates)
        {
            session.Questions.Add(new MockInterviewQuestion
            {
                QuestionOrder = order++,
                Topic = t.Topic,
                QuestionText = t.QuestionText,
                IdealAnswerReference = t.ExpectedAnswer
            });
        }

        _dbContext.MockInterviews.Add(session);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(userId, session.Id, cancellationToken);
    }

    public async Task<IReadOnlyList<MockInterviewSummaryDto>> ListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var rows = await _dbContext.MockInterviews
            .AsNoTracking()
            .Include(m => m.Company)
            .Include(m => m.JobPosting)
            .Include(m => m.Questions).ThenInclude(q => q.Answer)
            .Where(m => m.CandidateProfileId == profile.Id)
            .OrderByDescending(m => m.StartedAtUtc)
            .ToListAsync(cancellationToken);

        return rows.Select(m => new MockInterviewSummaryDto(
            m.Id,
            m.Company?.Name,
            m.JobPosting?.Title,
            m.InterviewType,
            m.Difficulty,
            m.Status,
            m.OverallScore,
            m.Questions.Count(q => q.Answer != null),
            m.Questions.Count,
            m.StartedAtUtc)).ToList();
    }

    public async Task<MockInterviewSessionDto> GetByIdAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await LoadOwnedSessionAsync(userId, sessionId, cancellationToken);
        return MapSession(session);
    }

    public async Task<SubmitMockAnswerResultDto> SubmitCurrentAnswerAsync(
        Guid userId,
        Guid sessionId,
        SubmitMockAnswerRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var session = await LoadOwnedSessionAsync(userId, sessionId, cancellationToken);
        if (session.Status != MockInterviewStatus.InProgress)
        {
            throw new ArgumentException("This mock interview session is already completed.");
        }

        var ordered = session.Questions.OrderBy(q => q.QuestionOrder).ToList();
        if (session.CurrentQuestionIndex >= ordered.Count)
        {
            throw new ArgumentException("All questions in this session have already been answered.");
        }

        var currentQuestion = ordered[session.CurrentQuestionIndex];
        var evalDto = await _evaluator.EvaluateAsync(
            currentQuestion.Topic,
            currentQuestion.QuestionText,
            currentQuestion.IdealAnswerReference,
            request.AnswerText.Trim(),
            cancellationToken);

        var answer = new CandidateAnswer
        {
            MockInterviewQuestionId = currentQuestion.Id,
            AnswerText = request.AnswerText.Trim(),
            SubmittedAtUtc = DateTime.UtcNow,
            Evaluation = new InterviewEvaluation
            {
                TechnicalCorrectnessScore = evalDto.Criteria.TechnicalCorrectness,
                UnderstandingScore = evalDto.Criteria.Understanding,
                CommunicationScore = evalDto.Criteria.Communication,
                ProblemSolvingScore = evalDto.Criteria.ProblemSolving,
                PracticalExperienceScore = evalDto.Criteria.PracticalExperience,
                CompletenessScore = evalDto.Criteria.Completeness,
                ConfidenceScore = evalDto.Criteria.ConfidenceOfExplanation,
                OverallQuestionScore = evalDto.OverallQuestionScore,
                StrengthsJson = JsonSerializer.Serialize(evalDto.Strengths),
                WeaknessesJson = JsonSerializer.Serialize(evalDto.Weaknesses),
                CorrectAnswerExplanation = evalDto.CorrectAnswerExplanation,
                BetterSampleAnswer = evalDto.BetterSampleAnswer,
                FollowUpQuestion = evalDto.FollowUpQuestion,
                TopicsToReviseJson = JsonSerializer.Serialize(evalDto.TopicsToRevise),
                RecommendedExercisesJson = JsonSerializer.Serialize(evalDto.RecommendedExercises),
                UsedAI = evalDto.UsedAI
            }
        };

        currentQuestion.Answer = answer;
        _dbContext.CandidateAnswers.Add(answer);

        session.CurrentQuestionIndex++;
        if (session.CurrentQuestionIndex >= ordered.Count)
        {
            session.Status = MockInterviewStatus.Completed;
            session.CompletedAtUtc = DateTime.UtcNow;

            var scores = ordered.Where(q => q.Answer?.Evaluation != null).Select(q => q.Answer!.Evaluation!.OverallQuestionScore).ToList();
            session.OverallScore = scores.Count > 0 ? (int)Math.Round(scores.Average()) : 0;

            var weakTopics = ordered
                .Where(q => q.Answer?.Evaluation != null && q.Answer.Evaluation.OverallQuestionScore < 70)
                .Select(q => q.Topic)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            session.WeakTopicsJson = JsonSerializer.Serialize(weakTopics);
            session.FinalFeedbackSummary = weakTopics.Count > 0
                ? $"Completed {ordered.Count} questions with average practice score {session.OverallScore}/100. Focus revision on: {string.Join(", ", weakTopics)}."
                : $"Completed {ordered.Count} questions with strong average practice score {session.OverallScore}/100. Keep reinforcing real-world examples.";
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return new SubmitMockAnswerResultDto(evalDto, MapSession(session));
    }

    private async Task<MockInterview> LoadOwnedSessionAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.MockInterviews
            .Include(m => m.CandidateProfile)
            .Include(m => m.Company)
            .Include(m => m.JobPosting)
            .Include(m => m.Questions).ThenInclude(q => q.Answer).ThenInclude(a => a!.Evaluation)
            .FirstOrDefaultAsync(m => m.Id == sessionId && m.CandidateProfile.UserId == userId, cancellationToken);

        return session ?? throw new KeyNotFoundException("Mock interview session not found.");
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

    private static MockInterviewSessionDto MapSession(MockInterview m)
    {
        var ordered = m.Questions.OrderBy(q => q.QuestionOrder).ToList();
        var current = m.Status == MockInterviewStatus.InProgress && m.CurrentQuestionIndex < ordered.Count
            ? MapQuestion(ordered[m.CurrentQuestionIndex])
            : null;

        var completed = ordered.Where(q => q.Answer != null).Select(MapQuestion).ToList();

        return new MockInterviewSessionDto(
            m.Id,
            m.CompanyId,
            m.Company?.Name,
            m.JobPostingId,
            m.JobPosting?.Title,
            m.InterviewType,
            m.Difficulty,
            m.Status,
            m.CurrentQuestionIndex,
            ordered.Count,
            m.OverallScore,
            m.FinalFeedbackSummary,
            Deserialize(m.WeakTopicsJson),
            current,
            completed,
            MockInterviewEvaluator.EvaluationDisclaimer,
            m.StartedAtUtc,
            m.CompletedAtUtc);
    }

    private static MockInterviewQuestionDto MapQuestion(MockInterviewQuestion q)
    {
        InterviewEvaluationDto? evalDto = null;
        if (q.Answer?.Evaluation is { } ev)
        {
            evalDto = new InterviewEvaluationDto(
                ev.OverallQuestionScore,
                new EvaluationCriteriaScoresDto(
                    ev.TechnicalCorrectnessScore,
                    ev.UnderstandingScore,
                    ev.CommunicationScore,
                    ev.ProblemSolvingScore,
                    ev.PracticalExperienceScore,
                    ev.CompletenessScore,
                    ev.ConfidenceScore),
                Deserialize(ev.StrengthsJson),
                Deserialize(ev.WeaknessesJson),
                ev.CorrectAnswerExplanation,
                ev.BetterSampleAnswer,
                ev.FollowUpQuestion,
                Deserialize(ev.TopicsToReviseJson),
                Deserialize(ev.RecommendedExercisesJson),
                ev.UsedAI,
                MockInterviewEvaluator.EvaluationDisclaimer);
        }

        return new MockInterviewQuestionDto(q.Id, q.QuestionOrder, q.Topic, q.QuestionText, q.Answer?.AnswerText, evalDto);
    }

    private static IReadOnlyList<string> Deserialize(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];
}