using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

public sealed class CreateApplicationRequestValidator : AbstractValidator<CreateApplicationRequestDto>
{
    public CreateApplicationRequestValidator()
    {
        RuleFor(x => x.JobPostingId).NotEmpty();
        RuleFor(x => x.InitialStatus).IsInEnum();
        RuleFor(x => x.PortalName).MaximumLength(120);
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}

public sealed class UpdateApplicationStatusRequestValidator : AbstractValidator<UpdateApplicationStatusRequestDto>
{
    public UpdateApplicationStatusRequestValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Notes).MaximumLength(2000);
        RuleFor(x => x.OutcomeNotes).MaximumLength(2000);
    }
}

public sealed class AttachApplicationDocumentRequestValidator : AbstractValidator<AttachApplicationDocumentRequestDto>
{
    public AttachApplicationDocumentRequestValidator()
    {
        RuleFor(x => x.ResumeVersionId).NotEmpty();
        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(60);
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}

public sealed class AddRecruiterContactRequestValidator : AbstractValidator<AddRecruiterContactRequestDto>
{
    public AddRecruiterContactRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email)).MaximumLength(150);
        RuleFor(x => x.Phone).MaximumLength(30);
        RuleFor(x => x.LinkedInUrl).MaximumLength(300).MustBeValidHttpUrl();
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

public sealed class UpsertInterviewRoundRequestValidator : AbstractValidator<UpsertInterviewRoundRequestDto>
{
    public UpsertInterviewRoundRequestValidator()
    {
        RuleFor(x => x.RoundNumber).InclusiveBetween(1, 20);
        RuleFor(x => x.RoundTitle).NotEmpty().MaximumLength(150);
        RuleFor(x => x.InterviewerName).MaximumLength(150);
        RuleFor(x => x.MeetingUrl).MaximumLength(400).MustBeValidHttpUrl();
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.FeedbackNotes).MaximumLength(2000);
    }
}