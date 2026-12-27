using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class GenerateStudyPlanRequestValidator : AbstractValidator<GenerateStudyPlanRequestDto>
{
    public GenerateStudyPlanRequestValidator()
    {
        RuleFor(x => x.Title).MaximumLength(200);
        RuleFor(x => x.Mode).IsInEnum();
        RuleFor(x => x.DailyStudyHours).InclusiveBetween(0.5m, 12m);
    }
}

public sealed class UpdateStudyTopicRequestValidator : AbstractValidator<UpdateStudyTopicRequestDto>
{
    public UpdateStudyTopicRequestValidator()
    {
        RuleFor(x => x.ConfidenceRating).InclusiveBetween(1, 5).When(x => x.ConfidenceRating.HasValue);
        RuleFor(x => x.MinutesSpent).InclusiveBetween(0, 720);
    }
}

public sealed class CreateStudyNoteRequestValidator : AbstractValidator<CreateStudyNoteRequestDto>
{
    public CreateStudyNoteRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Content).NotEmpty().MaximumLength(8000);
    }
}

public sealed class UpdateFlashcardRequestValidator : AbstractValidator<UpdateFlashcardRequestDto>
{
    public UpdateFlashcardRequestValidator()
    {
        RuleFor(x => x.MasteryLevel).InclusiveBetween(0, 5);
    }
}

public sealed class UpdateCodingExerciseRequestValidator : AbstractValidator<UpdateCodingExerciseRequestDto>
{
    public UpdateCodingExerciseRequestValidator()
    {
        RuleFor(x => x.CandidateSolution).MaximumLength(15000);
    }
}