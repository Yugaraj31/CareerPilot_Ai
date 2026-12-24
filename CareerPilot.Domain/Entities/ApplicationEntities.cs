using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class JobApplication : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid JobPostingId { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Saved;
    public DateTime? AppliedAtUtc { get; set; }
    public DateTime? FollowUpReminderUtc { get; set; }
    public string? PortalName { get; set; }
    public bool SubmissionVerified { get; set; }
    public string? Notes { get; set; }
    public string? OutcomeNotes { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public JobPosting JobPosting { get; set; } = null!;
    public ICollection<ApplicationDocument> Documents { get; set; } = new List<ApplicationDocument>();
    public ICollection<ApplicationEvent> Events { get; set; } = new List<ApplicationEvent>();
    public ICollection<ApplicationApproval> Approvals { get; set; } = new List<ApplicationApproval>();
    public ICollection<RecruiterContact> RecruiterContacts { get; set; } = new List<RecruiterContact>();
    public ICollection<InterviewRound> InterviewRounds { get; set; } = new List<InterviewRound>();
}

public class ApplicationDocument : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public Guid ResumeVersionId { get; set; }
    public string DocumentType { get; set; } = "TailoredResume";
    public string? Notes { get; set; }

    public JobApplication JobApplication { get; set; } = null!;
    public ResumeVersion ResumeVersion { get; set; } = null!;
}

public class ApplicationEvent : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public ApplicationStatus? FromStatus { get; set; }
    public ApplicationStatus ToStatus { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;

    public JobApplication JobApplication { get; set; } = null!;
}

public class ApplicationApproval : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public string ActionType { get; set; } = "ManualSubmissionConfirmation";
    public string Instructions { get; set; } = string.Empty;
    public ApprovalStatus Status { get; set; } = ApprovalStatus.Pending;
    public DateTime? DecidedAtUtc { get; set; }
    public string? Notes { get; set; }

    public JobApplication JobApplication { get; set; } = null!;
}

public class RecruiterContact : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? Notes { get; set; }

    public JobApplication JobApplication { get; set; } = null!;
}

public class InterviewRound : BaseEntity
{
    public Guid JobApplicationId { get; set; }
    public int RoundNumber { get; set; }
    public string RoundTitle { get; set; } = string.Empty;
    public DateTime? ScheduledAtUtc { get; set; }
    public string? InterviewerName { get; set; }
    public string? MeetingUrl { get; set; }
    public InterviewRoundStatus Status { get; set; } = InterviewRoundStatus.Scheduled;
    public string? FeedbackNotes { get; set; }

    public JobApplication JobApplication { get; set; } = null!;
}