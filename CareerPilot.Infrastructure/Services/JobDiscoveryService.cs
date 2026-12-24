using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CareerPilot.Application.Common.Exceptions;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CareerPilot.Infrastructure.Services;

public sealed class JobDiscoveryService : IJobDiscoveryService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<JobDiscoveryService> _logger;

    public JobDiscoveryService(
        CareerPilotDbContext dbContext,
        IHttpClientFactory httpClientFactory,
        IServiceProvider serviceProvider,
        ILogger<JobDiscoveryService> logger)
    {
        _dbContext = dbContext;
        _httpClientFactory = httpClientFactory;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<JobSourceDto> CreateSourceAsync(
        CreateJobSourceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var name = request.Name.Trim();
        if (await _dbContext.JobSources.AnyAsync(s => s.Name == name, cancellationToken))
        {
            throw new ConflictException($"Job source '{name}' already exists.");
        }

        var provider = NormalizeProvider(request.ProviderKey);
        var tokenOrUrl = request.BoardTokenOrFeedUrl.Trim();
        if (provider == "Rss")
        {
            await PublicJobFeedParser.EnsureSafeExternalUrlAsync(tokenOrUrl, cancellationToken);
        }

        var source = new JobSource
        {
            Name = name,
            ProviderKey = provider,
            SourceType = provider == "Rss" ? JobSourceType.RssFeed : JobSourceType.PublicBoard,
            BoardTokenOrFeedUrl = tokenOrUrl,
            BaseUrl = request.CompanyWebsiteUrl?.Trim(),
            IsActive = true
        };

        _dbContext.JobSources.Add(source);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapSource(source);
    }

    public async Task<IReadOnlyList<JobSourceDto>> ListSourcesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.JobSources
            .AsNoTracking()
            .Where(s => s.SourceType != JobSourceType.Manual)
            .OrderBy(s => s.Name)
            .Select(s => MapSource(s))
            .ToListAsync(cancellationToken);
    }

    public async Task<JobSyncResultDto> SyncSourceAsync(Guid sourceId, CancellationToken cancellationToken = default)
    {
        var source = await _dbContext.JobSources.FirstOrDefaultAsync(s => s.Id == sourceId, cancellationToken)
            ?? throw new KeyNotFoundException("Job source not found.");

        if (string.IsNullOrWhiteSpace(source.BoardTokenOrFeedUrl) || string.IsNullOrWhiteSpace(source.ProviderKey))
        {
            throw new ArgumentException("This source does not have a feed URL or board token configured.");
        }

        var items = await FetchFromSourceAsync(source, cancellationToken);
        var company = await GetOrCreateCompanyAsync(source.Name, source.BaseUrl, cancellationToken);
        var now = DateTime.UtcNow;

        var existingForSource = await _dbContext.JobPostings
            .Where(j => j.JobSourceId == source.Id)
            .ToListAsync(cancellationToken);

        var seenExternalIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int added = 0, updated = 0;

        foreach (var item in items)
        {
            seenExternalIds.Add(item.ExternalJobId);
            var hash = ComputeHash($"{company.NormalizedName}|{item.Title.ToLowerInvariant()}|{item.Location?.ToLowerInvariant()}");

            var existing = existingForSource.FirstOrDefault(j => j.ExternalJobId == item.ExternalJobId)
                ?? await _dbContext.JobPostings.FirstOrDefaultAsync(j => j.ContentHash == hash, cancellationToken);

            if (existing is not null)
            {
                existing.LastSeenAtUtc = now;
                existing.IsExpired = false;
                existing.Description = item.Description;
                existing.OriginalUrl = item.OriginalUrl ?? existing.OriginalUrl;
                updated++;
                continue;
            }

            var extracted = JobRequirementExtractor.ExtractFallback(item.Description, item.Location);
            var posting = new JobPosting
            {
                CompanyId = company.Id,
                JobSourceId = source.Id,
                CreatedByUserId = null,
                ExternalJobId = item.ExternalJobId,
                Title = item.Title.Length > 200 ? item.Title[..200] : item.Title,
                Description = item.Description,
                Location = item.Location?.Length > 150 ? item.Location[..150] : item.Location,
                RemoteType = item.RemoteType,
                EmploymentType = EmploymentType.FullTime,
                OriginalUrl = item.OriginalUrl,
                ContentHash = hash,
                DiscoveredAtUtc = now,
                LastSeenAtUtc = now,
                IsExpired = false,
                Requirement = new JobRequirement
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
                    UsedAI = false
                }
            };

            _dbContext.JobPostings.Add(posting);
            added++;
        }

        int expired = 0;
        if (source.SourceType == JobSourceType.PublicBoard && items.Count > 0)
        {
            foreach (var old in existingForSource.Where(j => !j.IsExpired && j.ExternalJobId != null && !seenExternalIds.Contains(j.ExternalJobId)))
            {
                old.IsExpired = true;
                expired++;
            }
        }

        source.LastSyncedAtUtc = now;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new JobSyncResultDto(source.Id, source.Name, items.Count, added, updated, expired, now);
    }

    public async Task<IReadOnlyList<JobSyncResultDto>> SyncAllActiveSourcesAsync(CancellationToken cancellationToken = default)
    {
        var sourceIds = await _dbContext.JobSources
            .AsNoTracking()
            .Where(s => s.IsActive && s.SourceType != JobSourceType.Manual)
            .Select(s => s.Id)
            .ToListAsync(cancellationToken);

        var results = new List<JobSyncResultDto>();
        foreach (var id in sourceIds)
        {
            try
            {
                results.Add(await SyncSourceAsync(id, cancellationToken));
                await Task.Delay(300, cancellationToken); // Polite pacing across external boards
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed syncing job source {SourceId}.", id);
            }
        }

        return results;
    }

    private async Task<IReadOnlyList<DiscoveredJobItem>> FetchFromSourceAsync(JobSource source, CancellationToken cancellationToken)
    {
        var client = _httpClientFactory.CreateClient("JobDiscovery");
        var tokenOrUrl = source.BoardTokenOrFeedUrl!;

        var url = source.ProviderKey switch
        {
            "Greenhouse" => $"https://boards-api.greenhouse.io/v1/boards/{Uri.EscapeDataString(tokenOrUrl)}/jobs?content=true",
            "Lever" => $"https://api.lever.co/v0/postings/{Uri.EscapeDataString(tokenOrUrl)}?mode=json",
            "Rss" => tokenOrUrl,
            _ => throw new ArgumentException($"Unsupported provider '{source.ProviderKey}'.")
        };

        if (source.ProviderKey == "Rss")
        {
            await PublicJobFeedParser.EnsureSafeExternalUrlAsync(url, cancellationToken);
        }

        var body = await client.GetStringAsync(url, cancellationToken);
        return source.ProviderKey switch
        {
            "Greenhouse" => PublicJobFeedParser.ParseGreenhouseJson(body, source.Name),
            "Lever" => PublicJobFeedParser.ParseLeverJson(body, source.Name),
            "Rss" => PublicJobFeedParser.ParseRssOrAtomXml(body, source.Name),
            _ => []
        };
    }

    private async Task<Company> GetOrCreateCompanyAsync(string name, string? websiteUrl, CancellationToken cancellationToken)
    {
        var normalized = name.Trim().ToUpperInvariant();
        var existing = await _dbContext.Companies.FirstOrDefaultAsync(c => c.NormalizedName == normalized, cancellationToken);
        if (existing is not null) return existing;

        var company = new Company { Name = name, NormalizedName = normalized, WebsiteUrl = websiteUrl };
        _dbContext.Companies.Add(company);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return company;
    }

    private static string NormalizeProvider(string key) => key.Trim().ToLowerInvariant() switch
    {
        "greenhouse" => "Greenhouse",
        "lever" => "Lever",
        "rss" => "Rss",
        _ => throw new ArgumentException("ProviderKey must be Greenhouse, Lever, or Rss.")
    };

    private static string ComputeHash(string input) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(input)));

    private static JobSourceDto MapSource(JobSource s) =>
        new(s.Id, s.Name, s.SourceType, s.ProviderKey, s.BoardTokenOrFeedUrl, s.IsActive, s.LastSyncedAtUtc);
}