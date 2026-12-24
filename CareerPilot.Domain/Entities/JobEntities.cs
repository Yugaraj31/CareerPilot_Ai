using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class JobSource : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public JobSourceType SourceType { get; set; }
    public string? BaseUrl { get; set; }
    public string? ProviderKey { get; set; } // "Greenhouse", "Lever", or "Rss"
    public string? BoardTokenOrFeedUrl { get; set; }
    public DateTime? LastSyncedAtUtc { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Company : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string NormalizedName { get; set; } = string.Empty;
    public string? WebsiteUrl { get; set; }
    public string? Industry { get; set; }

    public ICollection<JobPosting> JobPostings { get; set; } = new List<JobPosting>();
}

public class JobPosting : BaseEntity
{
    public Guid CompanyId { get; set; }
    public Guid JobSourceId { get; set; }
    public Guid? CreatedByUserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Country { get; set; }
    public JobRemoteType RemoteType { get; set; } = JobRemoteType.Unknown;
    public EmploymentType EmploymentType { get; set; } = EmploymentType.FullTime;
    public string? SalaryRangeText { get; set; }
    public string? OriginalUrl { get; set; }
    public string ContentHash { get; set; } = string.Empty;
    public DateTime DiscoveredAtUtc { get; set; } = DateTime.UtcNow;
    public string? ExternalJobId { get; set; }
    public DateTime? LastSeenAtUtc { get; set; }
    public bool IsExpired { get; set; }

    public Company Company { get; set; } = null!;
    public JobSource JobSource { get; set; } = null!;
    public JobRequirement? Requirement { get; set; }
}

public class JobRequirement : BaseEntity
{
    public Guid JobPostingId { get; set; }
    public decimal? RequiredExperienceYears { get; set; }
    public string RequiredSkillsJson { get; set; } = "[]";
    public string PreferredSkillsJson { get; set; } = "[]";
    public string ResponsibilitiesJson { get; set; } = "[]";
    public string EducationRequirementsJson { get; set; } = "[]";
    public string CloudRequirementsJson { get; set; } = "[]";
    public string FrameworksJson { get; set; } = "[]";
    public string DatabasesJson { get; set; } = "[]";
    public string ArchitectureRequirementsJson { get; set; } = "[]";
    public string? LocationRequirement { get; set; }
    public bool UsedAI { get; set; }

    public JobPosting JobPosting { get; set; } = null!;
}

public class JobMatchScore : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid JobPostingId { get; set; }
    public Guid? ResumeId { get; set; }

    public int OverallScore { get; set; }
    public int TechnicalSkillsScore { get; set; }
    public int ExperienceScore { get; set; }
    public int ResponsibilitiesScore { get; set; }
    public int EducationScore { get; set; }
    public int LocationScore { get; set; }
    public int OtherRequirementsScore { get; set; }

    public string MatchingSkillsJson { get; set; } = "[]";
    public string PartiallyMatchingSkillsJson { get; set; } = "[]";
    public string MissingSkillsJson { get; set; } = "[]";
    public string ExperienceGapsJson { get; set; } = "[]";
    public string CandidateStrengthsJson { get; set; } = "[]";
    public string SuggestionsJson { get; set; } = "[]";
    public DateTime CalculatedAtUtc { get; set; } = DateTime.UtcNow;

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public JobPosting JobPosting { get; set; } = null!;
}

public class SavedJob : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid JobPostingId { get; set; }
    public string? Notes { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public JobPosting JobPosting { get; set; } = null!;
}