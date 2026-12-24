using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class TailorResumeRequestValidator : AbstractValidator<TailorResumeRequestDto>
{
    public TailorResumeRequestValidator()
    {
        RuleFor(x => x.JobPostingId).NotEmpty();
        RuleFor(x => x.AdditionalNotes).MaximumLength(1000);
    }
}

public sealed class UpdateResumeVersionRequestValidator : AbstractValidator<UpdateResumeVersionRequestDto>
{
    public UpdateResumeVersionRequestValidator()
    {
        RuleFor(x => x.VersionLabel).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ContentText).NotEmpty().MaximumLength(40000);
        RuleFor(x => x.CoverLetterText).MaximumLength(15000);
    }
}