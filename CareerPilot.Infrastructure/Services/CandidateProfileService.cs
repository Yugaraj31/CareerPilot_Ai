using CareerPilot.Application.Common.Exceptions;
using CareerPilot.Application.Common.Validation;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Entities;
using CareerPilot.Domain.Enums;
using CareerPilot.Infrastructure.Identity;
using CareerPilot.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CareerPilot.Infrastructure.Services;

public sealed class CandidateProfileService : ICandidateProfileService
{
    private readonly CareerPilotDbContext _dbContext;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IServiceProvider _serviceProvider;

    public CandidateProfileService(
        CareerPilotDbContext dbContext,
        UserManager<ApplicationUser> userManager,
        IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _userManager = userManager;
        _serviceProvider = serviceProvider;
    }

    public async Task<CandidateProfileDto> GetProfileAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetActiveUserAsync(userId);
        var profile = await GetOrCreateProfileAsync(userId, includeChildren: true, cancellationToken);

        return MapProfile(user, profile);
    }

    public async Task<CandidateProfileDto> UpsertProfileAsync(
        Guid userId,
        UpsertCandidateProfileRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var user = await GetActiveUserAsync(userId);
        if (!string.Equals(user.FullName, request.FullName.Trim(), StringComparison.Ordinal))
        {
            user.FullName = request.FullName.Trim();
            user.UpdatedAtUtc = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
        }

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: true, cancellationToken);
        profile.PhoneNumber = request.PhoneNumber?.Trim();
        profile.Location = request.Location?.Trim();
        profile.CountryPreference = request.CountryPreference?.Trim();
        profile.CurrentJobTitle = request.CurrentJobTitle?.Trim();
        profile.TotalExperienceYears = request.TotalExperienceYears;
        profile.Summary = request.Summary?.Trim();
        profile.PortfolioUrl = request.PortfolioUrl?.Trim();
        profile.GitHubUrl = request.GitHubUrl?.Trim();
        profile.LinkedInUrl = request.LinkedInUrl?.Trim();
        profile.UpdatedAtUtc = DateTime.UtcNow;

        profile.Preferences ??= new CandidatePreferences { CandidateProfileId = profile.Id };
        profile.Preferences.ExpectedSalary = request.Preferences.ExpectedSalary;
        profile.Preferences.SalaryCurrency = request.Preferences.SalaryCurrency.Trim().ToUpperInvariant();
        profile.Preferences.NoticePeriodDays = request.Preferences.NoticePeriodDays;
        profile.Preferences.PreferredJobLocations = request.Preferences.PreferredJobLocations?.Trim();
        profile.Preferences.PreferredEmploymentType = request.Preferences.PreferredEmploymentType;
        profile.Preferences.RemotePreference = request.Preferences.RemotePreference;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapProfile(user, profile);
    }

    public async Task<CandidateSkillDto> AddSkillAsync(
        Guid userId,
        UpsertSkillRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var normalizedName = request.Name.Trim();

        var exists = await _dbContext.CandidateSkills
            .AnyAsync(s => s.CandidateProfileId == profile.Id && s.Name == normalizedName, cancellationToken);
        if (exists)
        {
            throw new ConflictException($"Skill '{normalizedName}' is already added to your profile.");
        }

        var skill = new CandidateSkill
        {
            CandidateProfileId = profile.Id,
            Name = normalizedName,
            Category = request.Category?.Trim(),
            Proficiency = request.Proficiency,
            YearsOfExperience = request.YearsOfExperience
        };

        _dbContext.CandidateSkills.Add(skill);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapSkill(skill);
    }

    public async Task<CandidateSkillDto> UpdateSkillAsync(
        Guid userId,
        Guid skillId,
        UpsertSkillRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var skill = await _dbContext.CandidateSkills
            .FirstOrDefaultAsync(s => s.Id == skillId && s.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Skill not found.");

        var normalizedName = request.Name.Trim();
        var duplicate = await _dbContext.CandidateSkills
            .AnyAsync(s => s.CandidateProfileId == profile.Id && s.Id != skillId && s.Name == normalizedName, cancellationToken);
        if (duplicate)
        {
            throw new ConflictException($"Skill '{normalizedName}' already exists on your profile.");
        }

        skill.Name = normalizedName;
        skill.Category = request.Category?.Trim();
        skill.Proficiency = request.Proficiency;
        skill.YearsOfExperience = request.YearsOfExperience;

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapSkill(skill);
    }

    public async Task DeleteSkillAsync(Guid userId, Guid skillId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var skill = await _dbContext.CandidateSkills
            .FirstOrDefaultAsync(s => s.Id == skillId && s.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Skill not found.");

        _dbContext.CandidateSkills.Remove(skill);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CandidateExperienceDto> AddExperienceAsync(
        Guid userId,
        UpsertExperienceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var experience = new CandidateExperience
        {
            CandidateProfileId = profile.Id,
            CompanyName = request.CompanyName.Trim(),
            JobTitle = request.JobTitle.Trim(),
            Location = request.Location?.Trim(),
            StartDate = request.StartDate,
            EndDate = request.IsCurrent ? null : request.EndDate,
            IsCurrent = request.IsCurrent,
            Description = request.Description?.Trim()
        };

        _dbContext.CandidateExperiences.Add(experience);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapExperience(experience);
    }

    public async Task<CandidateExperienceDto> UpdateExperienceAsync(
        Guid userId,
        Guid experienceId,
        UpsertExperienceRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var experience = await _dbContext.CandidateExperiences
            .FirstOrDefaultAsync(e => e.Id == experienceId && e.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Experience entry not found.");

        experience.CompanyName = request.CompanyName.Trim();
        experience.JobTitle = request.JobTitle.Trim();
        experience.Location = request.Location?.Trim();
        experience.StartDate = request.StartDate;
        experience.EndDate = request.IsCurrent ? null : request.EndDate;
        experience.IsCurrent = request.IsCurrent;
        experience.Description = request.Description?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapExperience(experience);
    }

    public async Task DeleteExperienceAsync(Guid userId, Guid experienceId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var experience = await _dbContext.CandidateExperiences
            .FirstOrDefaultAsync(e => e.Id == experienceId && e.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Experience entry not found.");

        _dbContext.CandidateExperiences.Remove(experience);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CandidateEducationDto> AddEducationAsync(
        Guid userId,
        UpsertEducationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var education = new CandidateEducation
        {
            CandidateProfileId = profile.Id,
            Institution = request.Institution.Trim(),
            Degree = request.Degree.Trim(),
            FieldOfStudy = request.FieldOfStudy?.Trim(),
            StartYear = request.StartYear,
            EndYear = request.EndYear,
            Grade = request.Grade?.Trim()
        };

        _dbContext.CandidateEducation.Add(education);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapEducation(education);
    }

    public async Task<CandidateEducationDto> UpdateEducationAsync(
        Guid userId,
        Guid educationId,
        UpsertEducationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var education = await _dbContext.CandidateEducation
            .FirstOrDefaultAsync(e => e.Id == educationId && e.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Education entry not found.");

        education.Institution = request.Institution.Trim();
        education.Degree = request.Degree.Trim();
        education.FieldOfStudy = request.FieldOfStudy?.Trim();
        education.StartYear = request.StartYear;
        education.EndYear = request.EndYear;
        education.Grade = request.Grade?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapEducation(education);
    }

    public async Task DeleteEducationAsync(Guid userId, Guid educationId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var education = await _dbContext.CandidateEducation
            .FirstOrDefaultAsync(e => e.Id == educationId && e.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Education entry not found.");

        _dbContext.CandidateEducation.Remove(education);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<CandidateCertificationDto> AddCertificationAsync(
        Guid userId,
        UpsertCertificationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var certification = new CandidateCertification
        {
            CandidateProfileId = profile.Id,
            Name = request.Name.Trim(),
            IssuingOrganization = request.IssuingOrganization.Trim(),
            IssueDate = request.IssueDate,
            ExpiryDate = request.ExpiryDate,
            CredentialId = request.CredentialId?.Trim(),
            CredentialUrl = request.CredentialUrl?.Trim()
        };

        _dbContext.CandidateCertifications.Add(certification);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapCertification(certification);
    }

    public async Task<CandidateCertificationDto> UpdateCertificationAsync(
        Guid userId,
        Guid certificationId,
        UpsertCertificationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        await ValidationHelper.ValidateOrThrowAsync(_serviceProvider, request, cancellationToken);

        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var certification = await _dbContext.CandidateCertifications
            .FirstOrDefaultAsync(c => c.Id == certificationId && c.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Certification entry not found.");

        certification.Name = request.Name.Trim();
        certification.IssuingOrganization = request.IssuingOrganization.Trim();
        certification.IssueDate = request.IssueDate;
        certification.ExpiryDate = request.ExpiryDate;
        certification.CredentialId = request.CredentialId?.Trim();
        certification.CredentialUrl = request.CredentialUrl?.Trim();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return MapCertification(certification);
    }

    public async Task DeleteCertificationAsync(Guid userId, Guid certificationId, CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(userId, includeChildren: false, cancellationToken);
        var certification = await _dbContext.CandidateCertifications
            .FirstOrDefaultAsync(c => c.Id == certificationId && c.CandidateProfileId == profile.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Certification entry not found.");

        _dbContext.CandidateCertifications.Remove(certification);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<ApplicationUser> GetActiveUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || !user.IsActive)
        {
            throw new KeyNotFoundException("User account was not found.");
        }

        return user;
    }

    private async Task<CandidateProfile> GetOrCreateProfileAsync(
        Guid userId,
        bool includeChildren,
        CancellationToken cancellationToken)
    {
        IQueryable<CandidateProfile> query = _dbContext.CandidateProfiles;
        if (includeChildren)
        {
            query = query
                .Include(p => p.Preferences)
                .Include(p => p.Skills)
                .Include(p => p.Experiences)
                .Include(p => p.Education)
                .Include(p => p.Certifications);
        }

        var profile = await query.FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (profile is not null)
        {
            return profile;
        }

        profile = new CandidateProfile
        {
            UserId = userId,
            Preferences = new CandidatePreferences()
        };

        _dbContext.CandidateProfiles.Add(profile);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return profile;
    }

    private static CandidateProfileDto MapProfile(ApplicationUser user, CandidateProfile profile)
    {
        var prefs = profile.Preferences ?? new CandidatePreferences();

        return new CandidateProfileDto(
            ProfileId: profile.Id,
            UserId: profile.UserId,
            FullName: user.FullName,
            Email: user.Email ?? string.Empty,
            PhoneNumber: profile.PhoneNumber,
            Location: profile.Location,
            CountryPreference: profile.CountryPreference,
            CurrentJobTitle: profile.CurrentJobTitle,
            TotalExperienceYears: profile.TotalExperienceYears,
            Summary: profile.Summary,
            PortfolioUrl: profile.PortfolioUrl,
            GitHubUrl: profile.GitHubUrl,
            LinkedInUrl: profile.LinkedInUrl,
            Preferences: new CandidatePreferencesDto(
                prefs.ExpectedSalary,
                prefs.SalaryCurrency,
                prefs.NoticePeriodDays,
                prefs.PreferredJobLocations,
                prefs.PreferredEmploymentType,
                prefs.RemotePreference),
            Skills: profile.Skills.OrderBy(s => s.Name).Select(MapSkill).ToList(),
            Experiences: profile.Experiences.OrderByDescending(e => e.StartDate).Select(MapExperience).ToList(),
            Education: profile.Education.OrderByDescending(e => e.StartYear).Select(MapEducation).ToList(),
            Certifications: profile.Certifications.OrderByDescending(c => c.IssueDate).Select(MapCertification).ToList(),
            UpdatedAtUtc: profile.UpdatedAtUtc ?? profile.CreatedAtUtc);
    }

    private static CandidateSkillDto MapSkill(CandidateSkill s) =>
        new(s.Id, s.Name, s.Category, s.Proficiency, s.YearsOfExperience);

    private static CandidateExperienceDto MapExperience(CandidateExperience e) =>
        new(e.Id, e.CompanyName, e.JobTitle, e.Location, e.StartDate, e.EndDate, e.IsCurrent, e.Description);

    private static CandidateEducationDto MapEducation(CandidateEducation e) =>
        new(e.Id, e.Institution, e.Degree, e.FieldOfStudy, e.StartYear, e.EndYear, e.Grade);

    private static CandidateCertificationDto MapCertification(CandidateCertification c) =>
        new(c.Id, c.Name, c.IssuingOrganization, c.IssueDate, c.ExpiryDate, c.CredentialId, c.CredentialUrl);
}