using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class CandidateExperience : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? Location { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public bool IsCurrent { get; set; }
    public string? Description { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
}