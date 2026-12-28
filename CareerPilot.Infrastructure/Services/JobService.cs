using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using MySqlX.XDevAPI.Common;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace CareerPilot.Infrastructure.Services;

public sealed class JobService : IJobService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly JobRequirementExtractor _extractor;
    private readonly IServiceProvider _serviceProvider;

    public JobService(
        CareerPilotDbContext dbContext,
        JobRequirementExtractor extractor,
        IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _extractor = extractor;
        _serviceProvider = serviceProvider;
    }

    public async Task<JobDetailDto> CreateJobAsync(
        Guid userId,
        CreateJobPostingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var company = await GetOrCreateCompanyAsync(request.CompanyName.Trim(), cancellationToken);
        var source = await GetOrCreateManualSourceAsync(cancellationToken);

        var contentHash = ComputeHash($"{company.NormalizedName}|{request.Title.Trim().ToLowerInvariant()}|{request.Description.Trim()}");

        var job = new JobPosting
        {
            CompanyId = company.Id,
            JobSourceId = source.Id,
            CreatedByUserId = userId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Location = request.Location?.Trim(),
            Country = request.Country?.Trim(),
            RemoteType = request.RemoteType,
            EmploymentType = request.EmploymentType,
            SalaryRangeText = request.SalaryRangeText?.Trim(),
            OriginalUrl = request.OriginalUrl?.Trim(),
            ContentHash = contentHash,
            DiscoveredAtUtc = DateTime.UtcNow
        };

        var extracted = await _extractor.ExtractAsync(job.Title, job.Description, job.Location, cancellationToken);

        job.Requirement = new JobRequirement
        {
            RequiredExperienceYears = extracted.RequiredExperienceYears,
            RequiredSkillsJson = JsonSerializer.Serialize(extracted.RequiredSkills),
            PreferredSkillsJson = JsonSerializer.Serialize(extracted.PreferredSkills),
            ResponsibilitiesJson = JsonSerializer.Serialize(extracted.Responsibilities),
            EducationRequirementsJson = JsonSerializer.Serialize(extracted.EducationRequirements),
            CloudRequirementsJson = JsonSerializer.Serialize(extracted.CloudRequirements),
            FrameworksJson = JsonSerializer.Serialize(extracted.Frameworks),
            DatabasesJson = JsonSerializer.Serialize(extracted.Databases),
            ArchitectureRequirementsJson = JsonSerializer.Serialize(extracted.ArchitectureRequirements),
            LocationRequirement = extracted.LocationRequirement,
            UsedAI = extracted.UsedAI
        };

        _dbContext.JobPostings.Add(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapDetail(job, company.Name, isSaved: false, latestMatch: null);
    }

    public async Task<PagedResultDto<JobSummaryDto>> ListJobsAsync(
    Guid userId,
    string? search,
    string? company,
    string? country,
    JobRemoteType? remoteType,
    bool includeExpired,
    bool savedOnly,
    int page,
    int pageSize,
    CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var query = _dbContext.JobPostings
            .AsNoTracking()
            .Include(j => j.Company)
            .Where(j => j.CreatedByUserId == null || j.CreatedByUserId == userId);

        if (!includeExpired)
        {
            query = query.Where(j => !j.IsExpired);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(j => j.Title.Contains(term) || j.Description.Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(company))
        {
            var compTerm = company.Trim();
            query = query.Where(j => j.Company.Name.Contains(compTerm));
        }

        if (!string.IsNullOrWhiteSpace(country))
        {
            var countryTerm = country.Trim();
            query = query.Where(j => (j.Country != null && j.Country.Contains(countryTerm))
                || (j.Location != null && j.Location.Contains(countryTerm)));
        }

        if (remoteType.HasValue)
        {
            query = query.Where(j => j.RemoteType == remoteType.Value);
        }

        var savedIds = await _dbContext.SavedJobs
            .AsNoTracking()
            .Where(s => s.CandidateProfileId == profile.Id)
            .Select(s => s.JobPostingId)
            .ToHashSetAsync(cancellationToken);

        if (savedOnly)
        {
            query = query.Where(j => savedIds.Contains(j.Id));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var itemsRaw = await query
            .OrderByDescending(j => j.DiscoveredAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var jobIds = itemsRaw.Select(j => j.Id).ToList();
        var matchScores = await _dbContext.JobMatchScores
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id && jobIds.Contains(m.JobPostingId))
            .ToDictionaryAsync(m => m.JobPostingId, m => m.OverallScore, cancellationToken);

        var items = itemsRaw.Select(j => new JobSummaryDto(
            j.Id,
            j.Title,
            j.Company.Name,
            j.Location,
            j.RemoteType,
            j.EmploymentType,
            j.SalaryRangeText,
            savedIds.Contains(j.Id),
            matchScores.TryGetValue(j.Id, out var score) ? score : null,
            j.DiscoveredAtUtc)).ToList();

        return new PagedResultDto<JobSummaryDto>(items, page, pageSize, totalCount);
    }

    public async Task<JobDetailDto> GetByIdAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var job = await LoadAccessibleJobAsync(userId, jobId, cancellationToken);

        var isSaved = await _dbContext.SavedJobs
            .AsNoTracking()
            .AnyAsync(s => s.CandidateProfileId == profile.Id && s.JobPostingId == jobId, cancellationToken);

        var match = await _dbContext.JobMatchScores
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.CandidateProfileId == profile.Id && m.JobPostingId == jobId, cancellationToken);

        return MapDetail(job, job.Company.Name, isSaved, match is null ? null : MapMatch(match));
    }

    public async Task<JobMatchScoreDto> CalculateMatchAsync(
        Guid userId,
        Guid jobId,
        Guid? resumeId,
        CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.CandidateProfiles
            .Include(p => p.Preferences)
            .Include(p => p.Skills)
            .Include(p => p.Experiences)
            .Include(p => p.Education)
            .Include(p => p.Certifications)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken)
            ?? await GetOrCreateProfileAsync(userId, cancellationToken);

        var job = await LoadAccessibleJobAsync(userId, jobId, cancellationToken);
        var requirements = job.Requirement is null
            ? JobRequirementExtractor.ExtractFallback(job.Description, job.Location)
            : ToExtracted(job.Requirement);

        Resume? resume = null;
        if (resumeId.HasValue)
        {
            resume = await _dbContext.Resumes
                .Include(r => r.Skills)
                .FirstOrDefaultAsync(r => r.Id == resumeId.Value && r.CandidateProfileId == profile.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Specified resume was not found.");
        }
        else
        {
            resume = await _dbContext.Resumes
                .Include(r => r.Skills)
                .Where(r => r.CandidateProfileId == profile.Id)
                .OrderByDescending(r => r.IsPrimary)
                .ThenByDescending(r => r.CreatedAtUtc)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var calc = JobMatchCalculator.Calculate(profile, resume, job, requirements);

        var matchEntity = await _dbContext.JobMatchScores
            .FirstOrDefaultAsync(m => m.CandidateProfileId == profile.Id && m.JobPostingId == jobId, cancellationToken);

        if (matchEntity is null)
        {
            matchEntity = new JobMatchScore
            {
                CandidateProfileId = profile.Id,
                JobPostingId = jobId
            };
            _dbContext.JobMatchScores.Add(matchEntity);
        }

        matchEntity.ResumeId = resume?.Id;
        matchEntity.OverallScore = calc.OverallScore;
        matchEntity.TechnicalSkillsScore = calc.Breakdown.TechnicalSkillsScore;
        matchEntity.ExperienceScore = calc.Breakdown.ExperienceScore;
        matchEntity.ResponsibilitiesScore = calc.Breakdown.ResponsibilitiesScore;
        matchEntity.EducationScore = calc.Breakdown.EducationScore;
        matchEntity.LocationScore = calc.Breakdown.LocationScore;
        matchEntity.OtherRequirementsScore = calc.Breakdown.OtherRequirementsScore;
        matchEntity.MatchingSkillsJson = JsonSerializer.Serialize(calc.MatchingSkills);
        matchEntity.PartiallyMatchingSkillsJson = JsonSerializer.Serialize(calc.PartiallyMatchingSkills);
        matchEntity.MissingSkillsJson = JsonSerializer.Serialize(calc.MissingSkills);
        matchEntity.ExperienceGapsJson = JsonSerializer.Serialize(calc.ExperienceGaps);
        matchEntity.CandidateStrengthsJson = JsonSerializer.Serialize(calc.CandidateStrengths);
        matchEntity.SuggestionsJson = JsonSerializer.Serialize(calc.Suggestions);
        matchEntity.CalculatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapMatch(matchEntity);
    }

    public async Task SaveJobAsync(Guid userId, Guid jobId, string? notes, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        _ = await LoadAccessibleJobAsync(userId, jobId, cancellationToken);

        var existing = await _dbContext.SavedJobs
            .FirstOrDefaultAsync(s => s.CandidateProfileId == profile.Id && s.JobPostingId == jobId, cancellationToken);

        if (existing is null)
        {
            _dbContext.SavedJobs.Add(new SavedJob
            {
                CandidateProfileId = profile.Id,
                JobPostingId = jobId,
                Notes = notes?.Trim()
            });
        }
        else
        {
            existing.Notes = notes?.Trim();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UnsaveJobAsync(Guid userId, Guid jobId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var saved = await _dbContext.SavedJobs
            .FirstOrDefaultAsync(s => s.CandidateProfileId == profile.Id && s.JobPostingId == jobId, cancellationToken);

        if (saved is not null)
        {
            _dbContext.SavedJobs.Remove(saved);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task<JobPosting> LoadAccessibleJobAsync(Guid userId, Guid jobId, CancellationToken cancellationToken)
    {
        var job = await _dbContext.JobPostings
            .Include(j => j.Company)
            .Include(j => j.Requirement)
            .FirstOrDefaultAsync(
                j => j.Id == jobId && (j.CreatedByUserId == null || j.CreatedByUserId == userId),
                cancellationToken);

        return job ?? throw new KeyNotFoundException("Job posting was not found.");
    }

    private async Task<CandidateProfile> GetOrCreateProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _dbContext.CandidateProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

        if (profile is not null)
        {
            return profile;
        }

        profile = new CandidateProfile
        {
            UserId = userId,
            Preferences = new CandidatePreferences()
        };
        _dbContext.CandidateProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private async Task<Company> GetOrCreateCompanyAsync(string name, CancellationToken cancellationToken)
    {
        var normalized = name.Trim().ToUpperInvariant();
        var existing = await _dbContext.Companies
            .FirstOrDefaultAsync(c => c.NormalizedName == normalized, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var company = new Company { Name = name, NormalizedName = normalized };
        _dbContext.Companies.Add(company);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return company;
    }

    private async Task<JobSource> GetOrCreateManualSourceAsync(CancellationToken cancellationToken)
    {
        const string sourceName = "Manual Entry";
        var existing = await _dbContext.JobSources
            .FirstOrDefaultAsync(s => s.Name == sourceName, cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var source = new JobSource { Name = sourceName, SourceType = JobSourceType.Manual };
        _dbContext.JobSources.Add(source);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return source;
    }

    private static string ComputeHash(string input) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input)));

    private static ExtractedJobRequirements ToExtracted(JobRequirement req) =>
        new(
            req.RequiredExperienceYears,
            Deserialize(req.RequiredSkillsJson),
            Deserialize(req.PreferredSkillsJson),
            Deserialize(req.ResponsibilitiesJson),
            Deserialize(req.EducationRequirementsJson),
            Deserialize(req.CloudRequirementsJson),
            Deserialize(req.FrameworksJson),
            Deserialize(req.DatabasesJson),
            Deserialize(req.ArchitectureRequirementsJson),
            req.LocationRequirement,
            req.UsedAI);

    private static JobDetailDto MapDetail(JobPosting job, string companyName, bool isSaved, JobMatchScoreDto? latestMatch)
    {
        JobRequirementDto? reqDto = null;
        if (job.Requirement is not null)
        {
            var r = job.Requirement;
            reqDto = new JobRequirementDto(
                r.RequiredExperienceYears,
                Deserialize(r.RequiredSkillsJson),
                Deserialize(r.PreferredSkillsJson),
                Deserialize(r.ResponsibilitiesJson),
                Deserialize(r.EducationRequirementsJson),
                Deserialize(r.CloudRequirementsJson),
                Deserialize(r.FrameworksJson),
                Deserialize(r.DatabasesJson),
                Deserialize(r.ArchitectureRequirementsJson),
                r.LocationRequirement,
                r.UsedAI);
        }

        return new JobDetailDto(
            job.Id,
            job.Title,
            companyName,
            job.Location,
            job.Country,
            job.RemoteType,
            job.EmploymentType,
            job.SalaryRangeText,
            job.OriginalUrl,
            job.Description,
            isSaved,
            job.DiscoveredAtUtc,
            reqDto,
            latestMatch);
    }

    private static JobMatchScoreDto MapMatch(JobMatchScore m) =>
        new(
            m.JobPostingId,
            m.ResumeId,
            m.OverallScore,
            new MatchCriteriaBreakdownDto(
                m.TechnicalSkillsScore,
                m.ExperienceScore,
                m.ResponsibilitiesScore,
                m.EducationScore,
                m.LocationScore,
                m.OtherRequirementsScore),
            Deserialize(m.MatchingSkillsJson),
            Deserialize(m.PartiallyMatchingSkillsJson),
            Deserialize(m.MissingSkillsJson),
            Deserialize(m.ExperienceGapsJson),
            Deserialize(m.CandidateStrengthsJson),
            Deserialize(m.SuggestionsJson),
            JobMatchCalculator.MatchDisclaimer,
            m.CalculatedAtUtc);

    private static IReadOnlyList<string> Deserialize(string json) =>
        JsonSerializer.Deserialize<List<string>>(json) ?? [];

    public async Task<IReadOnlyList<JobSummaryDto>> GetMorningPicksAsync(
    Guid userId,
    int limit = 6,
    CancellationToken cancellationToken = default)
    {
        var profile = await _dbContext.CandidateProfiles
            .Include(p => p.Preferences)
            .Include(p => p.Skills)
            .Include(p => p.Experiences)
            .Include(p => p.Education)
            .Include(p => p.Certifications)
            .FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken)
            ?? await GetOrCreateProfileAsync(userId, cancellationToken);

        var resume = await _dbContext.Resumes
            .Include(r => r.Skills)
            .Where(r => r.CandidateProfileId == profile.Id)
            .OrderByDescending(r => r.IsPrimary)
            .ThenByDescending(r => r.CreatedAtUtc)
            .FirstOrDefaultAsync(cancellationToken);

        var recentJobs = await _dbContext.JobPostings
            .Include(j => j.Company)
            .Include(j => j.Requirement)
            .Where(j => !j.IsExpired && (j.CreatedByUserId == null || j.CreatedByUserId == userId))
            .OrderByDescending(j => j.DiscoveredAtUtc)
            .Take(25)
            .ToListAsync(cancellationToken);

        var savedIds = await _dbContext.SavedJobs
            .AsNoTracking()
            .Where(s => s.CandidateProfileId == profile.Id)
            .Select(s => s.JobPostingId)
            .ToHashSetAsync(cancellationToken);

        var existingScores = await _dbContext.JobMatchScores
            .AsNoTracking()
            .Where(m => m.CandidateProfileId == profile.Id)
            .ToDictionaryAsync(m => m.JobPostingId, m => m.OverallScore, cancellationToken);

        var scored = new List<JobSummaryDto>();
        foreach (var job in recentJobs)
        {
            if (!existingScores.TryGetValue(job.Id, out var score))
            {
                var reqs = job.Requirement is null
                    ? JobRequirementExtractor.ExtractFallback(job.Description, job.Location)
                    : ToExtracted(job.Requirement);
                score = JobMatchCalculator.Calculate(profile, resume, job, reqs).OverallScore;
            }

            scored.Add(new JobSummaryDto(
                job.Id,
                job.Title,
                job.Company.Name,
                job.Location,
                job.RemoteType,
                job.EmploymentType,
                job.SalaryRangeText,
                savedIds.Contains(job.Id),
                score,
                job.DiscoveredAtUtc));
        }

        return scored.OrderByDescending(s => s.LatestMatchScore).Take(Math.Clamp(limit, 1, 20)).ToList();
    }
}