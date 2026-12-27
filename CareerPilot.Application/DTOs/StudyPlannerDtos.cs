using CareerPilot.Domain.Enums;

namespace CareerPilot.Application.DTOs;

public sealed record GenerateStudyPlanRequestDto(
    Guid? JobPostingId,
    string? Title,
    StudyPlanMode Mode,
    decimal DailyStudyHours,
    DateTime? InterviewDateUtc);

public sealed record UpdateStudyTopicRequestDto(
    bool IsCompleted,
    bool IsWeakTopic,
    int? ConfidenceRating,
    int MinutesSpent,
    DateTime? NextRevisionAtUtc);

public sealed record CreateStudyNoteRequestDto(
    Guid? StudyTopicId,
    string Title,
    string Content);

public sealed record UpdateFlashcardRequestDto(
    int MasteryLevel,
    DateTime? NextReviewAtUtc);

public sealed record UpdateCodingExerciseRequestDto(
    string? CandidateSolution,
    bool IsCompleted);

public sealed record StudyTopicDto(
    Guid Id,
    string TopicName,
    string LessonSummary,
    int EstimatedMinutes,
    bool IsCompleted,
    bool IsWeakTopic,
    int? ConfidenceRating,
    DateTime? CompletedAtUtc,
    DateTime? NextRevisionAtUtc);

public sealed record StudyDayDto(
    Guid Id,
    int DayNumber,
    DateOnly ScheduledDate,
    string Title,
    decimal TargetHours,
    bool IsCompleted,
    IReadOnlyList<StudyTopicDto> Topics);

public sealed record StudyNoteDto(
    Guid Id,
    Guid? StudyTopicId,
    string Title,
    string Content,
    DateTime CreatedAtUtc);

public sealed record FlashcardDto(
    Guid Id,
    string TopicName,
    string FrontQuestion,
    string BackAnswer,
    int MasteryLevel,
    DateTime? NextReviewAtUtc);

public sealed record CodingExerciseDto(
    Guid Id,
    string TopicName,
    string Title,
    QuestionDifficulty Difficulty,
    string Prompt,
    string? Hints,
    string? SampleSolution,
    string? CandidateSolution,
    bool IsCompleted);

public sealed record StudyPlanSummaryDto(
    Guid Id,
    Guid? JobPostingId,
    string Title,
    StudyPlanMode Mode,
    int TotalDays,
    decimal DailyStudyHours,
    DateTime? InterviewDateUtc,
    int CompletionPercent,
    int WeakTopicCount,
    DateTime CreatedAtUtc);

public sealed record StudyPlanDetailDto(
    Guid Id,
    Guid? JobPostingId,
    string Title,
    StudyPlanMode Mode,
    int TotalDays,
    decimal DailyStudyHours,
    DateTime? InterviewDateUtc,
    int CompletionPercent,
    IReadOnlyList<string> WeakTopics,
    IReadOnlyList<StudyDayDto> Days,
    IReadOnlyList<FlashcardDto> Flashcards,
    IReadOnlyList<CodingExerciseDto> CodingExercises,
    IReadOnlyList<StudyNoteDto> Notes,
    DateTime CreatedAtUtc);