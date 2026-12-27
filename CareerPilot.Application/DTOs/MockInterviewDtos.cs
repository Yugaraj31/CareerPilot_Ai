using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record StartMockInterviewRequestDto(
    Guid? CompanyId,
    Guid? JobPostingId,
    MockInterviewType InterviewType,
    QuestionDifficulty Difficulty,
    int QuestionCount = 5);

public sealed record SubmitMockAnswerRequestDto(
    string AnswerText);

public sealed record EvaluationCriteriaScoresDto(
    int TechnicalCorrectness,
    int Understanding,
    int Communication,
    int ProblemSolving,
    int PracticalExperience,
    int Completeness,
    int ConfidenceOfExplanation);

public sealed record InterviewEvaluationDto(
    int OverallQuestionScore,
    EvaluationCriteriaScoresDto Criteria,
    IReadOnlyList<string> Strengths,
    IReadOnlyList<string> Weaknesses,
    string CorrectAnswerExplanation,
    string BetterSampleAnswer,
    string? FollowUpQuestion,
    IReadOnlyList<string> TopicsToRevise,
    IReadOnlyList<string> RecommendedExercises,
    bool UsedAI,
    string Disclaimer);

public sealed record MockInterviewQuestionDto(
    Guid Id,
    int QuestionOrder,
    string Topic,
    string QuestionText,
    string? CandidateAnswerText,
    InterviewEvaluationDto? Evaluation);

public sealed record MockInterviewSessionDto(
    Guid Id,
    Guid? CompanyId,
    string? CompanyName,
    Guid? JobPostingId,
    string? JobTitle,
    MockInterviewType InterviewType,
    QuestionDifficulty Difficulty,
    MockInterviewStatus Status,
    int CurrentQuestionIndex,
    int TotalQuestions,
    int? OverallScore,
    string? FinalFeedbackSummary,
    IReadOnlyList<string> WeakTopics,
    MockInterviewQuestionDto? CurrentQuestion,
    IReadOnlyList<MockInterviewQuestionDto> CompletedQuestions,
    string Disclaimer,
    DateTime StartedAtUtc,
    DateTime? CompletedAtUtc);

public sealed record MockInterviewSummaryDto(
    Guid Id,
    string? CompanyName,
    string? JobTitle,
    MockInterviewType InterviewType,
    QuestionDifficulty Difficulty,
    MockInterviewStatus Status,
    int? OverallScore,
    int AnsweredCount,
    int TotalQuestions,
    DateTime StartedAtUtc);

public sealed record SubmitMockAnswerResultDto(
    InterviewEvaluationDto Evaluation,
    MockInterviewSessionDto Session);