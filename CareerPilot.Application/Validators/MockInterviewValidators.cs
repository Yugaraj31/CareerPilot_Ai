using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class StartMockInterviewRequestValidator : AbstractValidator<StartMockInterviewRequestDto>
{
    public StartMockInterviewRequestValidator()
    {
        RuleFor(x => x.InterviewType).IsInEnum();
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.QuestionCount).InclusiveBetween(2, 10);
    }
}

public sealed class SubmitMockAnswerRequestValidator : AbstractValidator<SubmitMockAnswerRequestDto>
{
    public SubmitMockAnswerRequestValidator()
    {
        RuleFor(x => x.AnswerText).NotEmpty().MinimumLength(10).MaximumLength(10000);
    }
}