using CareerPilot.Application.DTOs;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.Interfaces;

public interface IInterviewPrepService
{
    Task<GenerateInterviewQuestionsResultDto> GenerateForJobAsync(
        Guid userId,
        GenerateInterviewQuestionsRequestDto request,
        CancellationToken cancellationToken = default);

    Task<InterviewQuestionDto> CreateCustomQuestionAsync(
        Guid userId,
        CreateInterviewQuestionRequestDto request,
        CancellationToken cancellationToken = default);

    Task<PagedResultDto<InterviewQuestionDto>> ListQuestionsAsync(
        Guid userId,
        Guid? jobPostingId,
        string? topic,
        QuestionCategory? category,
        QuestionDifficulty? difficulty,
        bool? isPracticed,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<InterviewQuestionDto> UpdatePracticeStatusAsync(
        Guid userId,
        Guid questionId,
        UpdateQuestionPracticeRequestDto request,
        CancellationToken cancellationToken = default);

    Task DeleteQuestionAsync(Guid userId, Guid questionId, CancellationToken cancellationToken = default);
}