using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class ResumeVersion : BaseEntity
{
    public Guid ResumeId { get; set; }
    public int VersionNumber { get; set; }
    public string VersionLabel { get; set; } = string.Empty;
    public string ContentText { get; set; } = string.Empty;
    public bool IsOriginal { get; set; }

    public Resume Resume { get; set; } = null!;
}