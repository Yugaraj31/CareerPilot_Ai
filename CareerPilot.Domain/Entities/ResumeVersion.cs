using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class ResumeVersion : BaseEntity
{
    public Guid ResumeId { get; set; }
    public Guid? JobPostingId { get; set; }
    public int VersionNumber { get; set; }
    public string VersionLabel { get; set; } = string.Empty;
    public string ContentText { get; set; } = string.Empty;
    public string? CoverLetterText { get; set; }
    public string? ChangesExplanation { get; set; }
    public string HighlightedKeywordsJson { get; set; } = "[]";
    public bool IsOriginal { get; set; }
    public bool UsedAI { get; set; }

    public Resume Resume { get; set; } = null!;
    public JobPosting? JobPosting { get; set; }
}