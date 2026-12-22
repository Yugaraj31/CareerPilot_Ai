using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class Resume : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string ExtractedText { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public ICollection<ResumeVersion> Versions { get; set; } = new List<ResumeVersion>();
    public ICollection<ResumeSkill> Skills { get; set; } = new List<ResumeSkill>();
    public ResumeAnalysis? Analysis { get; set; }
}