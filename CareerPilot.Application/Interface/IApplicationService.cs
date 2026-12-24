using CareerPilot.Application.DTOs;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.Interfaces;

public interface IApplicationService
{
    Task<ApplicationDetailDto> CreateAsync(Guid userId, CreateApplicationRequestDto request, CancellationToken cancellationToken = default);
    Task<PagedResultDto<ApplicationSummaryDto>> ListAsync(Guid userId, ApplicationStatus? status, string? search, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> GetByIdAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
    Task<ApplicationDetailDto> UpdateStatusAsync(Guid userId, Guid applicationId, UpdateApplicationStatusRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationDocumentDto> AttachDocumentAsync(Guid userId, Guid applicationId, AttachApplicationDocumentRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationApprovalDto> RequestSubmissionApprovalAsync(Guid userId, Guid applicationId, CreateApprovalRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationApprovalDto> DecideApprovalAsync(Guid userId, Guid applicationId, Guid approvalId, DecideApprovalRequestDto request, CancellationToken cancellationToken = default);
    Task<RecruiterContactDto> AddRecruiterContactAsync(Guid userId, Guid applicationId, AddRecruiterContactRequestDto request, CancellationToken cancellationToken = default);
    Task<InterviewRoundDto> AddInterviewRoundAsync(Guid userId, Guid applicationId, UpsertInterviewRoundRequestDto request, CancellationToken cancellationToken = default);
    Task<InterviewRoundDto> UpdateInterviewRoundAsync(Guid userId, Guid applicationId, Guid roundId, UpsertInterviewRoundRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid applicationId, CancellationToken cancellationToken = default);
}