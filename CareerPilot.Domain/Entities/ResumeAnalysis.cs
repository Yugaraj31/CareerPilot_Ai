using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class ResumeAnalysis : BaseEntity
{
    public Guid ResumeId { get; set; }
    public int OverallScore { get; set; }
    public string Summary { get; set; } = string.Empty;
    public string? ExperienceSummary { get; set; }
    public string? EducationSummary { get; set; }
    public string ProjectsJson { get; set; } = "[]";
    public string MissingInformationJson { get; set; } = "[]";
    public string SuggestionsJson { get; set; } = "[]";
    public bool UsedAI { get; set; }
    public DateTime AnalyzedAtUtc { get; set; } = DateTime.UtcNow;

    public Resume Resume { get; set; } = null!;
}