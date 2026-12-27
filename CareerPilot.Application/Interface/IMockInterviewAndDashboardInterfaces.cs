using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface IMockInterviewService
{
    Task<MockInterviewSessionDto> StartAsync(Guid userId, StartMockInterviewRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MockInterviewSummaryDto>> ListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<MockInterviewSessionDto> GetByIdAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);
    Task<SubmitMockAnswerResultDto> SubmitCurrentAnswerAsync(Guid userId, Guid sessionId, SubmitMockAnswerRequestDto request, CancellationToken cancellationToken = default);
}

public interface IDashboardService
{
    Task<InterviewReadinessDto> GetReadinessAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<AnalyticsDashboardDto> GetAnalyticsAsync(Guid userId, CancellationToken cancellationToken = default);
}