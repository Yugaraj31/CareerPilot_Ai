using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record GenerateInterviewQuestionsRequestDto(
    Guid JobPostingId,
    QuestionDifficulty? Difficulty,
    int MaxQuestions = 10);

public sealed record CreateInterviewQuestionRequestDto(
    Guid? JobPostingId,
    Guid? CompanyId,
    string Topic,
    QuestionCategory Category,
    QuestionDifficulty Difficulty,
    string QuestionText,
    string ExpectedAnswer,
    string Explanation,
    string? Example,
    IReadOnlyList<string> FollowUpQuestions,
    QuestionSourceClassification SourceClassification,
    string? SourceName,
    string? SourceUrl);

public sealed record UpdateQuestionPracticeRequestDto(
    bool IsPracticed,
    string? UserNotes);

public sealed record QuestionSourceDto(
    Guid Id,
    string SourceName,
    string? SourceUrl,
    QuestionSourceClassification SourceClassification,
    DateTime? ReportedAtUtc);

public sealed record InterviewQuestionDto(
    Guid Id,
    Guid? JobPostingId,
    Guid? CompanyId,
    string Topic,
    QuestionCategory Category,
    QuestionDifficulty Difficulty,
    string QuestionText,
    string ExpectedAnswer,
    string Explanation,
    string? Example,
    IReadOnlyList<string> FollowUpQuestions,
    QuestionSourceClassification SourceClassification,
    bool IsPracticed,
    string? UserNotes,
    IReadOnlyList<QuestionSourceDto> Sources,
    DateTime CreatedAtUtc);

public sealed record GenerateInterviewQuestionsResultDto(
    Guid JobPostingId,
    IReadOnlyList<string> RelevantTechnologies,
    int GeneratedCount,
    bool UsedAI,
    IReadOnlyList<InterviewQuestionDto> Questions);