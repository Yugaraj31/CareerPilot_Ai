using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface IStudyPlannerService
{
    Task<StudyPlanDetailDto> GeneratePlanAsync(Guid userId, GenerateStudyPlanRequestDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudyPlanSummaryDto>> ListPlansAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<StudyPlanDetailDto> GetByIdAsync(Guid userId, Guid planId, CancellationToken cancellationToken = default);
    Task<StudyPlanDetailDto> UpdateTopicAsync(Guid userId, Guid planId, Guid topicId, UpdateStudyTopicRequestDto request, CancellationToken cancellationToken = default);
    Task<StudyNoteDto> AddNoteAsync(Guid userId, Guid planId, CreateStudyNoteRequestDto request, CancellationToken cancellationToken = default);
    Task<FlashcardDto> UpdateFlashcardAsync(Guid userId, Guid planId, Guid flashcardId, UpdateFlashcardRequestDto request, CancellationToken cancellationToken = default);
    Task<CodingExerciseDto> UpdateExerciseAsync(Guid userId, Guid planId, Guid exerciseId, UpdateCodingExerciseRequestDto request, CancellationToken cancellationToken = default);
    Task DeletePlanAsync(Guid userId, Guid planId, CancellationToken cancellationToken = default);
}