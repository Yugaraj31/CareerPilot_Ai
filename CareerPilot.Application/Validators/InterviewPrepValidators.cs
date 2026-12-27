using CareerPilot.Application.DTOs;
using CareerPilot.Domain.Enums;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class GenerateInterviewQuestionsRequestValidator : AbstractValidator<GenerateInterviewQuestionsRequestDto>
{
    public GenerateInterviewQuestionsRequestValidator()
    {
        RuleFor(x => x.JobPostingId).NotEmpty();
        RuleFor(x => x.Difficulty).IsInEnum().When(x => x.Difficulty.HasValue);
        RuleFor(x => x.MaxQuestions).InclusiveBetween(3, 20);
    }
}

public sealed class CreateInterviewQuestionRequestValidator : AbstractValidator<CreateInterviewQuestionRequestDto>
{
    public CreateInterviewQuestionRequestValidator()
    {
        RuleFor(x => x.Topic).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.QuestionText).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.ExpectedAnswer).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Explanation).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Example).MaximumLength(3000);
        RuleFor(x => x.SourceClassification).IsInEnum();
        RuleFor(x => x.SourceUrl).MaximumLength(500).MustBeValidHttpUrl();
        RuleFor(x => x)
            .Must(x => x.SourceClassification is not (QuestionSourceClassification.CommunityReported or QuestionSourceClassification.CandidateExperience)
                || !string.IsNullOrWhiteSpace(x.SourceName))
            .WithMessage("CommunityReported or CandidateExperience questions must include a SourceName.");
    }
}