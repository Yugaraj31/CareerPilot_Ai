using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record CreateApplicationRequestDto(
    Guid JobPostingId,
    ApplicationStatus InitialStatus,
    string? PortalName,
    DateTime? FollowUpReminderUtc,
    string? Notes);

public sealed record UpdateApplicationStatusRequestDto(
    ApplicationStatus Status,
    DateTime? AppliedAtUtc,
    bool SubmissionVerified,
    DateTime? FollowUpReminderUtc,
    string? Notes,
    string? OutcomeNotes);

public sealed record AttachApplicationDocumentRequestDto(
    Guid ResumeVersionId,
    string DocumentType,
    string? Notes);

public sealed record CreateApprovalRequestDto(
    string ActionType,
    string? Notes);

public sealed record DecideApprovalRequestDto(
    bool Approved,
    bool SubmissionVerified,
    string? Notes);

public sealed record AddRecruiterContactRequestDto(
    string FullName,
    string? Email,
    string? Phone,
    string? LinkedInUrl,
    string? Notes);

public sealed record UpsertInterviewRoundRequestDto(
    int RoundNumber,
    string RoundTitle,
    DateTime? ScheduledAtUtc,
    string? InterviewerName,
    string? MeetingUrl,
    InterviewRoundStatus Status,
    string? FeedbackNotes);

public sealed record ApplicationDocumentDto(
    Guid Id,
    Guid ResumeVersionId,
    string VersionLabel,
    string DocumentType,
    string? Notes,
    DateTime CreatedAtUtc);

public sealed record ApplicationEventDto(
    Guid Id,
    ApplicationStatus? FromStatus,
    ApplicationStatus ToStatus,
    string EventTitle,
    string? Notes,
    DateTime OccurredAtUtc);

public sealed record ApplicationApprovalDto(
    Guid Id,
    string ActionType,
    string Instructions,
    ApprovalStatus Status,
    DateTime? DecidedAtUtc,
    string? Notes,
    DateTime CreatedAtUtc);

public sealed record RecruiterContactDto(
    Guid Id,
    string FullName,
    string? Email,
    string? Phone,
    string? LinkedInUrl,
    string? Notes);

public sealed record InterviewRoundDto(
    Guid Id,
    int RoundNumber,
    string RoundTitle,
    DateTime? ScheduledAtUtc,
    string? InterviewerName,
    string? MeetingUrl,
    InterviewRoundStatus Status,
    string? FeedbackNotes);

public sealed record ApplicationSummaryDto(
    Guid Id,
    Guid JobPostingId,
    string JobTitle,
    string CompanyName,
    ApplicationStatus Status,
    bool SubmissionVerified,
    DateTime? AppliedAtUtc,
    DateTime? FollowUpReminderUtc,
    int InterviewRoundCount,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record ApplicationDetailDto(
    Guid Id,
    Guid JobPostingId,
    string JobTitle,
    string CompanyName,
    string? JobUrl,
    ApplicationStatus Status,
    DateTime? AppliedAtUtc,
    DateTime? FollowUpReminderUtc,
    string? PortalName,
    bool SubmissionVerified,
    string? Notes,
    string? OutcomeNotes,
    IReadOnlyList<ApplicationDocumentDto> Documents,
    IReadOnlyList<ApplicationEventDto> Events,
    IReadOnlyList<ApplicationApprovalDto> Approvals,
    IReadOnlyList<RecruiterContactDto> RecruiterContacts,
    IReadOnlyList<InterviewRoundDto> InterviewRounds,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);