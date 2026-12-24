using System;
using System.Collections.Generic;
using System.Text;

using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class CandidateProfile : BaseEntity
{
    public Guid UserId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Location { get; set; }
    public string? CountryPreference { get; set; }
    public string? CurrentJobTitle { get; set; }
    public decimal TotalExperienceYears { get; set; }
    public string? Summary { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? LinkedInUrl { get; set; }

    public CandidatePreferences? Preferences { get; set; }
    public ICollection<CandidateSkill> Skills { get; set; } = new List<CandidateSkill>();
    public ICollection<CandidateExperience> Experiences { get; set; } = new List<CandidateExperience>();
    public ICollection<CandidateEducation> Education { get; set; } = new List<CandidateEducation>();
    public ICollection<CandidateCertification> Certifications { get; set; } = new List<CandidateCertification>();
}