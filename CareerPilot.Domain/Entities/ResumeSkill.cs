using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class ResumeSkill : BaseEntity
{
    public Guid ResumeId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public string? Category { get; set; }

    public Resume Resume { get; set; } = null!;
}