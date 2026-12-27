using System.Text.Json;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CareerPilot.Infrastructure.Services;

public sealed class InterviewPrepService : IInterviewPrepService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly IAIProvider _aiProvider;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<InterviewPrepService> _logger;

    public InterviewPrepService(
        CareerPilotDbContext dbContext,
        IAIProvider aiProvider,
        IServiceProvider serviceProvider,
        ILogger<InterviewPrepService> logger)
    {
        _dbContext = dbContext;
        _aiProvider = aiProvider;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<GenerateInterviewQuestionsResultDto> GenerateForJobAsync(
        Guid userId,
        GenerateInterviewQuestionsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var job = await _dbContext.JobPostings
            .Include(j => j.Company)
            .Include(j => j.Requirement)
            .FirstOrDefaultAsync(
                j => j.Id == request.JobPostingId && (j.CreatedByUserId == null || j.CreatedByUserId == userId),
                cancellationToken)
            ?? throw new KeyNotFoundException("Job posting not found.");

        var relevantTech = ExtractRelevantTechnologies(job);
        var (aiQuestions, usedAi) = await TryGenerateWithAIAsync(job, relevantTech, request.Difficulty, Math.Min(request.MaxQuestions, 5), cancellationToken);

        var createdEntities = new List<InterviewQuestion>();
        if (usedAi && aiQuestions.Count > 0)
        {
            foreach (var q in aiQuestions)
            {
                var entity = new InterviewQuestion
                {
                    CandidateProfileId = profile.Id,
                    JobPostingId = job.Id,
                    CompanyId = job.CompanyId,
                    Topic = Truncate(q.Topic ?? "Technical", 100),
                    Category = ParseEnum(q.Category, QuestionCategory.Technical),
                    Difficulty = request.Difficulty ?? ParseEnum(q.Difficulty, QuestionDifficulty.Intermediate),
                    QuestionText = q.QuestionText!,
                    ExpectedAnswer = q.ExpectedAnswer ?? "Review official documentation and explain trade-offs clearly.",
                    Explanation = q.Explanation ?? "Practice explaining core concepts and edge cases.",
                    Example = q.Example,
                    FollowUpQuestionsJson = JsonSerializer.Serialize(q.FollowUpQuestions ?? []),
                    SourceClassification = QuestionSourceClassification.AIGeneratedPractice
                };
                createdEntities.Add(entity);
            }
        }
        else
        {
            var templates = InterviewQuestionFallbackBank.SelectRelevant(relevantTech, request.Difficulty, request.MaxQuestions);
            foreach (var t in templates)
            {
                createdEntities.Add(new InterviewQuestion
                {
                    CandidateProfileId = profile.Id,
                    JobPostingId = job.Id,
                    CompanyId = job.CompanyId,
                    Topic = t.Topic,
                    Category = t.Category,
                    Difficulty = t.Difficulty,
                    QuestionText = t.QuestionText,
                    ExpectedAnswer = t.ExpectedAnswer,
                    Explanation = t.Explanation,
                    Example = t.Example,
                    FollowUpQuestionsJson = JsonSerializer.Serialize(t.FollowUpQuestions),
                    SourceClassification = QuestionSourceClassification.CuratedBaselinePractice
                });
            }
        }

        _dbContext.InterviewQuestions.AddRange(createdEntities);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new GenerateInterviewQuestionsResultDto(
            job.Id,
            relevantTech,
            createdEntities.Count,
            usedAi,
            createdEntities.Select(MapDto).ToList());
    }

    public async Task<InterviewQuestionDto> CreateCustomQuestionAsync(
        Guid userId,
        CreateInterviewQuestionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var question = new InterviewQuestion
        {
            CandidateProfileId = profile.Id,
            JobPostingId = request.JobPostingId,
            CompanyId = request.CompanyId,
            Topic = request.Topic.Trim(),
            Category = request.Category,
            Difficulty = request.Difficulty,
            QuestionText = request.QuestionText.Trim(),
            ExpectedAnswer = request.ExpectedAnswer.Trim(),
            Explanation = request.Explanation.Trim(),
            Example = request.Example?.Trim(),
            FollowUpQuestionsJson = JsonSerializer.Serialize(request.FollowUpQuestions ?? []),
            SourceClassification = request.SourceClassification
        };

        if (!string.IsNullOrWhiteSpace(request.SourceName))
        {
            question.Sources.Add(new QuestionSource
            {
                SourceName = request.SourceName.Trim(),
                SourceUrl = request.SourceUrl?.Trim(),
                SourceClassification = request.SourceClassification,
                ReportedAtUtc = DateTime.UtcNow
            });
        }

        _dbContext.InterviewQuestions.Add(question);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapDto(question);
    }

    public async Task<PagedResultDto<InterviewQuestionDto>> ListQuestionsAsync(
        Guid userId,
        Guid? jobPostingId,
        string? topic,
        QuestionCategory? category,
        QuestionDifficulty? difficulty,
        bool? isPracticed,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var query = _dbContext.InterviewQuestions
            .AsNoTracking()
            .Include(q => q.Sources)
            .Where(q => q.CandidateProfileId == profile.Id);

        if (jobPostingId.HasValue) query = query.Where(q => q.JobPostingId == jobPostingId.Value);
        if (!string.IsNullOrWhiteSpace(topic)) query = query.Where(q => q.Topic.Contains(topic.Trim()));
        if (category.HasValue) query = query.Where(q => q.Category == category.Value);
        if (difficulty.HasValue) query = query.Where(q => q.Difficulty == difficulty.Value);
        if (isPracticed.HasValue) query = query.Where(q => q.IsPracticed == isPracticed.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(q => q.IsPracticed)
            .ThenByDescending(q => q.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<InterviewQuestionDto>(items.Select(MapDto).ToList(), page, pageSize, total);
    }

    public async Task<InterviewQuestionDto> UpdatePracticeStatusAsync(
        Guid userId,
        Guid questionId,
        UpdateQuestionPracticeRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var question = await _dbContext.InterviewQuestions
            .Include(q => q.Sources)
            .FirstOrDefaultAsync(q => q.Id == questionId && q.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Interview question not found.");

        question.IsPracticed = request.IsPracticed;
        question.UserNotes = request.UserNotes?.Trim();
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapDto(question);
    }

    public async Task DeleteQuestionAsync(Guid userId, Guid questionId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var question = await _dbContext.InterviewQuestions
            .FirstOrDefaultAsync(q => q.Id == questionId && q.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Interview question not found.");

        _dbContext.InterviewQuestions.Remove(question);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static IReadOnlyList<string> ExtractRelevantTechnologies(JobPosting job)
    {
        if (job.Requirement is not null)
        {
            var skills = DeserializeList(job.Requirement.RequiredSkillsJson)
                .Concat(DeserializeList(job.Requirement.PreferredSkillsJson))
                .Concat(DeserializeList(job.Requirement.FrameworksJson))
                .Concat(DeserializeList(job.Requirement.DatabasesJson))
                .Concat(DeserializeList(job.Requirement.CloudRequirementsJson))
                .Concat(DeserializeList(job.Requirement.ArchitectureRequirementsJson))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (skills.Count > 0) return skills;
        }

        return JobRequirementExtractor.ExtractFallback(job.Description, job.Location).RequiredSkills;
    }

    private async Task<(List<AIQuestionJson> Questions, bool UsedAI)> TryGenerateWithAIAsync(
        JobPosting job,
        IReadOnlyList<string> relevantTech,
        QuestionDifficulty? difficulty,
        int count,
        CancellationToken cancellationToken)
    {
        var techList = relevantTech.Count > 0 ? string.Join(", ", relevantTech.Take(10)) : "Backend APIs, SQL, Web Development";
        var diffLabel = difficulty?.ToString() ?? "Mixed";

        var prompt = $$"""
            Generate {{count}} interview PRACTICE questions for a "{{job.Title}}" role at "{{job.Company.Name}}".
            ONLY cover technologies relevant to this job: {{techList}}.
            Difficulty: {{diffLabel}}.
            NEVER claim these are real historical questions asked at {{job.Company.Name}}.
            Return ONLY a valid JSON array (no markdown fences):
            [
              {
                "topic": "ASP.NET Core",
                "category": "Technical",
                "difficulty": "Intermediate",
                "questionText": "...",
                "expectedAnswer": "...",
                "explanation": "...",
                "example": "...",
                "followUpQuestions": ["..."]
              }
            ]
            """;

        try
        {
            var raw = await _aiProvider.GenerateAsync(prompt, cancellationToken);
            var start = raw.IndexOf('[');
            var end = raw.LastIndexOf(']');
            if (start < 0 || end <= start) return ([], false);

            var parsed = JsonSerializer.Deserialize<List<AIQuestionJson>>(
                raw[start..(end + 1)],
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var valid = (parsed ?? [])
                .Where(q => !string.IsNullOrWhiteSpace(q.QuestionText))
                .ToList();

            return (valid, valid.Count > 0);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "AI interview question generation failed; using curated fallback bank.");
            return ([], false);
        }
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

    private static InterviewQuestionDto MapDto(InterviewQuestion q) =>
        new(
            q.Id,
            q.JobPostingId,
            q.CompanyId,
            q.Topic,
            q.Category,
            q.Difficulty,
            q.QuestionText,
            q.ExpectedAnswer,
            q.Explanation,
            q.Example,
            DeserializeList(q.FollowUpQuestionsJson),
            q.SourceClassification,
            q.IsPracticed,
            q.UserNotes,
            q.Sources.Select(s => new QuestionSourceDto(s.Id, s.SourceName, s.SourceUrl, s.SourceClassification, s.ReportedAtUtc)).ToList(),
            q.CreatedAtUtc);

    private static TEnum ParseEnum<TEnum>(string? value, TEnum fallback) where TEnum : struct =>
        !string.IsNullOrWhiteSpace(value) && Enum.TryParse<TEnum>(value.Trim(), ignoreCase: true, out var parsed)
            ? parsed
            : fallback;

    private static IReadOnlyList<string> DeserializeList(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];

    private static string Truncate(string val, int max) => val.Length > max ? val[..max] : val;

    private sealed class AIQuestionJson
    {
        public string? Topic { get; set; }
        public string? Category { get; set; }
        public string? Difficulty { get; set; }
        public string? QuestionText { get; set; }
        public string? ExpectedAnswer { get; set; }
        public string? Explanation { get; set; }
        public string? Example { get; set; }
        public List<string>? FollowUpQuestions { get; set; }
    }
}