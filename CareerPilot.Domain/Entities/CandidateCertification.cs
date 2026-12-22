using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Common;

namespace CareerPilot.Domain.Entities;

public class CandidateCertification : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IssuingOrganization { get; set; } = string.Empty;
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public string? CredentialId { get; set; }
    public string? CredentialUrl { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
}