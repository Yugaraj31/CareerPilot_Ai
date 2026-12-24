using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class AddResearchSourceRequestValidator : AbstractValidator<AddResearchSourceRequestDto>
{
    public AddResearchSourceRequestValidator()
    {
        RuleFor(x => x.SourceName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.SourceUrl).MaximumLength(500).MustBeValidHttpUrl();
        RuleFor(x => x.SourceType).IsInEnum();
        RuleFor(x => x.ConfidenceLevel).IsInEnum();
        RuleFor(x => x.Summary).MaximumLength(3000);
        RuleFor(x => x)
            .Must(x => !x.FetchFromUrl || !string.IsNullOrWhiteSpace(x.SourceUrl))
            .WithMessage("SourceUrl is required when FetchFromUrl is true.");
        RuleFor(x => x)
            .Must(x => x.FetchFromUrl || !string.IsNullOrWhiteSpace(x.Summary))
            .WithMessage("Provide a Summary when FetchFromUrl is false.");
    }
}