using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class CreateJobSourceRequestValidator : AbstractValidator<CreateJobSourceRequestDto>
{
    private static readonly string[] AllowedProviders = ["Greenhouse", "Lever", "Rss"];

    public CreateJobSourceRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ProviderKey)
            .NotEmpty()
            .Must(p => AllowedProviders.Contains(p, StringComparer.OrdinalIgnoreCase))
            .WithMessage("ProviderKey must be Greenhouse, Lever, or Rss.");
        RuleFor(x => x.BoardTokenOrFeedUrl).NotEmpty().MaximumLength(400);
        RuleFor(x => x.CompanyWebsiteUrl).MaximumLength(300).MustBeValidHttpUrl();
    }
}