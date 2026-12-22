using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.DTOs;
using FluentValidation;

namespace CareerPilot.Application.Validators;

internal static class UrlValidationExtensions
{
    public static IRuleBuilderOptions<T, string?> MustBeValidHttpUrl<T>(
        this IRuleBuilder<T, string?> ruleBuilder)
    {
        return ruleBuilder
            .Must(url => string.IsNullOrWhiteSpace(url)
                || (Uri.TryCreate(url, UriKind.Absolute, out var uri)
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
            .WithMessage("Must be a valid http or https URL.");
    }
}

public sealed class UpsertCandidateProfileRequestValidator : AbstractValidator<UpsertCandidateProfileRequestDto>
{
    public UpsertCandidateProfileRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.Location).MaximumLength(150);
        RuleFor(x => x.CountryPreference).MaximumLength(100);
        RuleFor(x => x.CurrentJobTitle).MaximumLength(150);
        RuleFor(x => x.TotalExperienceYears).InclusiveBetween(0m, 60m);
        RuleFor(x => x.Summary).MaximumLength(2000);
        RuleFor(x => x.PortfolioUrl).MaximumLength(300).MustBeValidHttpUrl();
        RuleFor(x => x.GitHubUrl).MaximumLength(300).MustBeValidHttpUrl();
        RuleFor(x => x.LinkedInUrl).MaximumLength(300).MustBeValidHttpUrl();

        RuleFor(x => x.Preferences).NotNull();
        When(x => x.Preferences is not null, () =>
        {
            RuleFor(x => x.Preferences.ExpectedSalary)
                .GreaterThanOrEqualTo(0m)
                .When(x => x.Preferences.ExpectedSalary.HasValue);

            RuleFor(x => x.Preferences.SalaryCurrency).NotEmpty().MaximumLength(10);

            RuleFor(x => x.Preferences.NoticePeriodDays)
                .InclusiveBetween(0, 365)
                .When(x => x.Preferences.NoticePeriodDays.HasValue);

            RuleFor(x => x.Preferences.PreferredJobLocations).MaximumLength(300);
            RuleFor(x => x.Preferences.PreferredEmploymentType).IsInEnum();
            RuleFor(x => x.Preferences.RemotePreference).IsInEnum();
        });
    }
}

public sealed class UpsertSkillRequestValidator : AbstractValidator<UpsertSkillRequestDto>
{
    public UpsertSkillRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Category).MaximumLength(80);
        RuleFor(x => x.Proficiency).IsInEnum();
        RuleFor(x => x.YearsOfExperience)
            .InclusiveBetween(0m, 50m)
            .When(x => x.YearsOfExperience.HasValue);
    }
}

public sealed class UpsertExperienceRequestValidator : AbstractValidator<UpsertExperienceRequestDto>
{
    public UpsertExperienceRequestValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Location).MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(3000);
        RuleFor(x => x.EndDate)
            .Must((req, endDate) => !endDate.HasValue || endDate.Value >= req.StartDate)
            .WithMessage("End date must be on or after start date.");
    }
}

public sealed class UpsertEducationRequestValidator : AbstractValidator<UpsertEducationRequestDto>
{
    public UpsertEducationRequestValidator()
    {
        RuleFor(x => x.Institution).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Degree).NotEmpty().MaximumLength(150);
        RuleFor(x => x.FieldOfStudy).MaximumLength(150);
        RuleFor(x => x.StartYear).InclusiveBetween(1950, 2100);
        RuleFor(x => x.EndYear)
            .InclusiveBetween(1950, 2100)
            .GreaterThanOrEqualTo(x => x.StartYear)
            .When(x => x.EndYear.HasValue);
        RuleFor(x => x.Grade).MaximumLength(50);
    }
}

public sealed class UpsertCertificationRequestValidator : AbstractValidator<UpsertCertificationRequestDto>
{
    public UpsertCertificationRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IssuingOrganization).NotEmpty().MaximumLength(150);
        RuleFor(x => x.CredentialId).MaximumLength(120);
        RuleFor(x => x.CredentialUrl).MaximumLength(300).MustBeValidHttpUrl();
        RuleFor(x => x.ExpiryDate)
            .Must((req, expiry) => !expiry.HasValue || !req.IssueDate.HasValue || expiry.Value >= req.IssueDate.Value)
            .WithMessage("Expiry date must be on or after issue date.");
    }
}