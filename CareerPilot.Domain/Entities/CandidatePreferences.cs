using System;
using System.Collections.Generic;
using System.Text;

using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class CandidatePreferences : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public decimal? ExpectedSalary { get; set; }
    public string SalaryCurrency { get; set; } = "USD";
    public int? NoticePeriodDays { get; set; }
    public string? PreferredJobLocations { get; set; }
    public EmploymentType PreferredEmploymentType { get; set; } = EmploymentType.FullTime;
    public RemotePreference RemotePreference { get; set; } = RemotePreference.Any;

    public CandidateProfile CandidateProfile { get; set; } = null!;
}