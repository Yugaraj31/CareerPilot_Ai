using System;
using System.Collections.Generic;
using System.Text;

using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class CandidateSkill : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public SkillProficiency Proficiency { get; set; } = SkillProficiency.Intermediate;
    public decimal? YearsOfExperience { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
}