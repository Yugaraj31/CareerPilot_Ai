using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class CreateJobPostingRequestValidator : AbstractValidator<CreateJobPostingRequestDto>
{
    public CreateJobPostingRequestValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(30).MaximumLength(30000);
        RuleFor(x => x.Location).MaximumLength(150);
        RuleFor(x => x.Country).MaximumLength(100);
        RuleFor(x => x.RemoteType).IsInEnum();
        RuleFor(x => x.EmploymentType).IsInEnum();
        RuleFor(x => x.SalaryRangeText).MaximumLength(120);
        RuleFor(x => x.OriginalUrl).MaximumLength(500).MustBeValidHttpUrl();
    }
}