using CareerPilot.Application.Common.Exceptions;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Infrastructure.Services;

public sealed class ApplicationService : IApplicationService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly IServiceProvider _serviceProvider;

    public ApplicationService(CareerPilotDbContext dbContext, IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public async Task<ApplicationDetailDto> CreateAsync(
        Guid userId,
        CreateApplicationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);
        var job = await _dbContext.JobPostings
            .Include(j => j.Company)
            .FirstOrDefaultAsync(
                j => j.Id == request.JobPostingId && (j.CreatedByUserId == null || j.CreatedByUserId == userId),
                cancellationToken)
            ?? throw new KeyNotFoundException("Job posting was not found.");

        var exists = await _dbContext.JobApplications
            .AnyAsync(a => a.CandidateProfileId == profile.Id && a.JobPostingId == job.Id, cancellationToken);
        if (exists)
        {
            throw new ConflictException("An application record for this job already exists.");
        }

        var initialStatus = request.InitialStatus == ApplicationStatus.Applied
            ? ApplicationStatus.ReadyToApply
            : request.InitialStatus;

        var application = new JobApplication
        {
            CandidateProfileId = profile.Id,
            JobPostingId = job.Id,
            Status = initialStatus,
            PortalName = request.PortalName?.Trim(),
            FollowUpReminderUtc = request.FollowUpReminderUtc,
            SubmissionVerified = false,
            Notes = request.Notes?.Trim()
        };

        application.Events.Add(new ApplicationEvent
        {
            FromStatus = null,
            ToStatus = initialStatus,
            EventTitle = $"Application created ({initialStatus})",
            Notes = request.InitialStatus == ApplicationStatus.Applied
                ? "Initialized as ReadyToApply; explicit submission verification is required before marking Applied."
                : request.Notes?.Trim(),
            OccurredAtUtc = DateTime.UtcNow
        });

        _dbContext.JobApplications.Add(application);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(userId, application.Id, cancellationToken);
    }

    public async Task<PagedResultDto<ApplicationSummaryDto>> ListAsync(
        Guid userId,
        ApplicationStatus? status,
        string? search,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var profile = await GetOrCreateProfileAsync(userId, cancellationToken);

        var query = _dbContext.JobApplications
            .AsNoTracking()
            .Include(a => a.JobPosting).ThenInclude(j => j.Company)
            .Include(a => a.InterviewRounds)
            .Where(a => a.CandidateProfileId == profile.Id);

        if (status.HasValue)
        {
            query = query.Where(a => a.Status == status.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(a => a.JobPosting.Title.Contains(term) || a.JobPosting.Company.Name.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var rows = await query
            .OrderByDescending(a => a.UpdatedAtUtc ?? a.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new ApplicationSummaryDto(
                a.Id,
                a.JobPostingId,
                a.JobPosting.Title,
                a.JobPosting.Company.Name,
                a.Status,
                a.SubmissionVerified,
                a.AppliedAtUtc,
                a.FollowUpReminderUtc,
                a.InterviewRounds.Count,
                a.CreatedAtUtc,
                a.UpdatedAtUtc))
            .ToListAsync(cancellationToken);

        return new PagedResultDto<ApplicationSummaryDto>(rows, page, pageSize, totalCount);
    }

    public async Task<ApplicationDetailDto> GetByIdAsync(
        Guid userId,
        Guid applicationId,
        CancellationToken cancellationToken = default)
    {
        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        return MapDetail(app);
    }

    public async Task<ApplicationDetailDto> UpdateStatusAsync(
        Guid userId,
        Guid applicationId,
        UpdateApplicationStatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        if (request.Status == ApplicationStatus.Applied && !request.SubmissionVerified)
        {
            throw new ArgumentException("Set SubmissionVerified = true only after confirming the application was genuinely submitted.");
        }

        var previous = app.Status;
        app.Status = request.Status;
        app.FollowUpReminderUtc = request.FollowUpReminderUtc ?? app.FollowUpReminderUtc;
        app.Notes = request.Notes?.Trim() ?? app.Notes;
        app.OutcomeNotes = request.OutcomeNotes?.Trim() ?? app.OutcomeNotes;

        if (request.SubmissionVerified)
        {
            app.SubmissionVerified = true;
            app.AppliedAtUtc ??= request.AppliedAtUtc ?? DateTime.UtcNow;
        }

        if (previous != request.Status || !string.IsNullOrWhiteSpace(request.Notes))
        {
            _dbContext.ApplicationEvents.Add(new ApplicationEvent
            {
                JobApplicationId = app.Id,
                FromStatus = previous,
                ToStatus = request.Status,
                EventTitle = previous == request.Status
                    ? $"Updated note ({request.Status})"
                    : $"Status changed: {previous} → {request.Status}",
                Notes = request.Notes?.Trim(),
                OccurredAtUtc = DateTime.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(userId, applicationId, cancellationToken);
    }

    public async Task<ApplicationDocumentDto> AttachDocumentAsync(
        Guid userId,
        Guid applicationId,
        AttachApplicationDocumentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var version = await _dbContext.ResumeVersions
            .Include(v => v.Resume).ThenInclude(r => r.CandidateProfile)
            .FirstOrDefaultAsync(
                v => v.Id == request.ResumeVersionId && v.Resume.CandidateProfile.UserId == userId,
                cancellationToken)
            ?? throw new KeyNotFoundException("Resume version not found.");

        var doc = new ApplicationDocument
        {
            JobApplicationId = app.Id,
            ResumeVersionId = version.Id,
            DocumentType = request.DocumentType.Trim(),
            Notes = request.Notes?.Trim()
        };

        _dbContext.ApplicationDocuments.Add(doc);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new ApplicationDocumentDto(doc.Id, version.Id, version.VersionLabel, doc.DocumentType, doc.Notes, doc.CreatedAtUtc);
    }

    public async Task<ApplicationApprovalDto> RequestSubmissionApprovalAsync(
        Guid userId,
        Guid applicationId,
        CreateApprovalRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var instructions = string.IsNullOrWhiteSpace(app.JobPosting.OriginalUrl)
            ? $"Prepare your exported PDF/DOCX and submit manually on {app.JobPosting.Company.Name}'s career portal, then confirm approval."
            : $"Review your attached resume, open {app.JobPosting.OriginalUrl}, submit manually, and confirm approval once verified.";

        var approval = new ApplicationApproval
        {
            JobApplicationId = app.Id,
            ActionType = string.IsNullOrWhiteSpace(request.ActionType) ? "ManualSubmissionConfirmation" : request.ActionType.Trim(),
            Instructions = instructions,
            Status = ApprovalStatus.Pending,
            Notes = request.Notes?.Trim()
        };

        _dbContext.ApplicationApprovals.Add(approval);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapApproval(approval);
    }

    public async Task<ApplicationApprovalDto> DecideApprovalAsync(
        Guid userId,
        Guid applicationId,
        Guid approvalId,
        DecideApprovalRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var approval = app.Approvals.FirstOrDefault(a => a.Id == approvalId)
            ?? throw new KeyNotFoundException("Approval record not found.");

        approval.Status = request.Approved ? ApprovalStatus.Approved : ApprovalStatus.Rejected;
        approval.DecidedAtUtc = DateTime.UtcNow;
        approval.Notes = request.Notes?.Trim() ?? approval.Notes;

        if (request.Approved && request.SubmissionVerified)
        {
            var previous = app.Status;
            app.Status = ApplicationStatus.Applied;
            app.SubmissionVerified = true;
            app.AppliedAtUtc ??= DateTime.UtcNow;

            _dbContext.ApplicationEvents.Add(new ApplicationEvent
            {
                JobApplicationId = app.Id,
                FromStatus = previous,
                ToStatus = ApplicationStatus.Applied,
                EventTitle = "Application submission verified by candidate",
                Notes = approval.Notes,
                OccurredAtUtc = DateTime.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapApproval(approval);
    }

    public async Task<RecruiterContactDto> AddRecruiterContactAsync(
        Guid userId,
        Guid applicationId,
        AddRecruiterContactRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var contact = new RecruiterContact
        {
            JobApplicationId = app.Id,
            FullName = request.FullName.Trim(),
            Email = request.Email?.Trim(),
            Phone = request.Phone?.Trim(),
            LinkedInUrl = request.LinkedInUrl?.Trim(),
            Notes = request.Notes?.Trim()
        };

        _dbContext.RecruiterContacts.Add(contact);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return new RecruiterContactDto(contact.Id, contact.FullName, contact.Email, contact.Phone, contact.LinkedInUrl, contact.Notes);
    }

    public async Task<InterviewRoundDto> AddInterviewRoundAsync(
        Guid userId,
        Guid applicationId,
        UpsertInterviewRoundRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var round = new InterviewRound
        {
            JobApplicationId = app.Id,
            RoundNumber = request.RoundNumber,
            RoundTitle = request.RoundTitle.Trim(),
            ScheduledAtUtc = request.ScheduledAtUtc,
            InterviewerName = request.InterviewerName?.Trim(),
            MeetingUrl = request.MeetingUrl?.Trim(),
            Status = request.Status,
            FeedbackNotes = request.FeedbackNotes?.Trim()
        };

        _dbContext.InterviewRounds.Add(round);

        if (request.Status == InterviewRoundStatus.Scheduled && app.Status < ApplicationStatus.InterviewScheduled)
        {
            var previous = app.Status;
            app.Status = ApplicationStatus.InterviewScheduled;
            _dbContext.ApplicationEvents.Add(new ApplicationEvent
            {
                JobApplicationId = app.Id,
                FromStatus = previous,
                ToStatus = ApplicationStatus.InterviewScheduled,
                EventTitle = $"Interview round {round.RoundNumber} scheduled: {round.RoundTitle}",
                OccurredAtUtc = DateTime.UtcNow
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapRound(round);
    }

    public async Task<InterviewRoundDto> UpdateInterviewRoundAsync(
        Guid userId,
        Guid applicationId,
        Guid roundId,
        UpsertInterviewRoundRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        var round = app.InterviewRounds.FirstOrDefault(r => r.Id == roundId)
            ?? throw new KeyNotFoundException("Interview round not found.");

        round.RoundNumber = request.RoundNumber;
        round.RoundTitle = request.RoundTitle.Trim();
        round.ScheduledAtUtc = request.ScheduledAtUtc;
        round.InterviewerName = request.InterviewerName?.Trim();
        round.MeetingUrl = request.MeetingUrl?.Trim();
        round.Status = request.Status;
        round.FeedbackNotes = request.FeedbackNotes?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapRound(round);
    }

    public async Task DeleteAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default)
    {
        var app = await LoadOwnedApplicationAsync(userId, applicationId, cancellationToken);
        _dbContext.JobApplications.Remove(app);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<JobApplication> LoadOwnedApplicationAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken)
    {
        var app = await _dbContext.JobApplications
            .Include(a => a.CandidateProfile)
            .Include(a => a.JobPosting).ThenInclude(j => j.Company)
            .Include(a => a.Documents).ThenInclude(d => d.ResumeVersion)
            .Include(a => a.Events)
            .Include(a => a.Approvals)
            .Include(a => a.RecruiterContacts)
            .Include(a => a.InterviewRounds)
            .FirstOrDefaultAsync(a => a.Id == applicationId && a.CandidateProfile.UserId == userId, cancellationToken);

        return app ?? throw new KeyNotFoundException("Application record not found.");
    }

    private async Task<CandidateProfile> GetOrCreateProfileAsync(Guid userId, CancellationToken cancellationToken)
    {
        var profile = await _dbContext.CandidateProfiles.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is not null) return profile;

        profile = new CandidateProfile { UserId = userId, Preferences = new CandidatePreferences() };
        _dbContext.CandidateProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private static ApplicationDetailDto MapDetail(JobApplication a) =>
        new(
            a.Id,
            a.JobPostingId,
            a.JobPosting.Title,
            a.JobPosting.Company.Name,
            a.JobPosting.OriginalUrl,
            a.Status,
            a.AppliedAtUtc,
            a.FollowUpReminderUtc,
            a.PortalName,
            a.SubmissionVerified,
            a.Notes,
            a.OutcomeNotes,
            a.Documents.Select(d => new ApplicationDocumentDto(d.Id, d.ResumeVersionId, d.ResumeVersion.VersionLabel, d.DocumentType, d.Notes, d.CreatedAtUtc)).ToList(),
            a.Events.OrderByDescending(e => e.OccurredAtUtc).Select(e => new ApplicationEventDto(e.Id, e.FromStatus, e.ToStatus, e.EventTitle, e.Notes, e.OccurredAtUtc)).ToList(),
            a.Approvals.OrderByDescending(ap => ap.CreatedAtUtc).Select(MapApproval).ToList(),
            a.RecruiterContacts.Select(r => new RecruiterContactDto(r.Id, r.FullName, r.Email, r.Phone, r.LinkedInUrl, r.Notes)).ToList(),
            a.InterviewRounds.OrderBy(r => r.RoundNumber).Select(MapRound).ToList(),
            a.CreatedAtUtc,
            a.UpdatedAtUtc);

    private static ApplicationApprovalDto MapApproval(ApplicationApproval ap) =>
        new(ap.Id, ap.ActionType, ap.Instructions, ap.Status, ap.DecidedAtUtc, ap.Notes, ap.CreatedAtUtc);

    private static InterviewRoundDto MapRound(InterviewRound r) =>
        new(r.Id, r.RoundNumber, r.RoundTitle, r.ScheduledAtUtc, r.InterviewerName, r.MeetingUrl, r.Status, r.FeedbackNotes);
}