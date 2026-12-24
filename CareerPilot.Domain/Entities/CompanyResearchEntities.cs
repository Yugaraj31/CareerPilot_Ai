using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class CompanyResearch : BaseEntity
{
    public Guid CompanyId { get; set; }
    public string? Overview { get; set; }
    public string? Industry { get; set; }
    public string? ProductsAndServices { get; set; }
    public string? EngineeringTechStack { get; set; }
    public string? InterviewProcessSummary { get; set; }
    public string? RelevantJobRequirementsSummary { get; set; }
    public int CompletenessPercent { get; set; }
    public bool UsedAI { get; set; }
    public DateTime LastResearchedAtUtc { get; set; } = DateTime.UtcNow;

    public Company Company { get; set; } = null!;
    public ICollection<ResearchSource> Sources { get; set; } = new List<ResearchSource>();
}

public class ResearchSource : BaseEntity
{
    public Guid CompanyResearchId { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public ResearchSourceType SourceType { get; set; }
    public ResearchConfidenceLevel ConfidenceLevel { get; set; } = ResearchConfidenceLevel.Medium;
    public DateTime? PublishedAtUtc { get; set; }
    public DateTime CollectedAtUtc { get; set; } = DateTime.UtcNow;
    public string Summary { get; set; } = string.Empty;
    public string? RawExcerpt { get; set; }

    public CompanyResearch CompanyResearch { get; set; } = null!;
}