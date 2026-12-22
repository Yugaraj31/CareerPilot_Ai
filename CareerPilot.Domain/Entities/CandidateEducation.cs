using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class CandidateEducation : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public string Institution { get; set; } = string.Empty;
    public string Degree { get; set; } = string.Empty;
    public string? FieldOfStudy { get; set; }
    public int StartYear { get; set; }
    public int? EndYear { get; set; }
    public string? Grade { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
}