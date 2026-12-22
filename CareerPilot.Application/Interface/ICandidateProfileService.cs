using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Application.DTOs;

namespace CareerPilot.Application.Interfaces;

public interface ICandidateProfileService
{
    Task<CandidateProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<CandidateProfileDto> UpsertProfileAsync(Guid userId, UpsertCandidateProfileRequestDto request, CancellationToken cancellationToken = default);

    Task<CandidateSkillDto> AddSkillAsync(Guid userId, UpsertSkillRequestDto request, CancellationToken cancellationToken = default);
    Task<CandidateSkillDto> UpdateSkillAsync(Guid userId, Guid skillId, UpsertSkillRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteSkillAsync(Guid userId, Guid skillId, CancellationToken cancellationToken = default);

    Task<CandidateExperienceDto> AddExperienceAsync(Guid userId, UpsertExperienceRequestDto request, CancellationToken cancellationToken = default);
    Task<CandidateExperienceDto> UpdateExperienceAsync(Guid userId, Guid experienceId, UpsertExperienceRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteExperienceAsync(Guid userId, Guid experienceId, CancellationToken cancellationToken = default);

    Task<CandidateEducationDto> AddEducationAsync(Guid userId, UpsertEducationRequestDto request, CancellationToken cancellationToken = default);
    Task<CandidateEducationDto> UpdateEducationAsync(Guid userId, Guid educationId, UpsertEducationRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteEducationAsync(Guid userId, Guid educationId, CancellationToken cancellationToken = default);

    Task<CandidateCertificationDto> AddCertificationAsync(Guid userId, UpsertCertificationRequestDto request, CancellationToken cancellationToken = default);
    Task<CandidateCertificationDto> UpdateCertificationAsync(Guid userId, Guid certificationId, UpsertCertificationRequestDto request, CancellationToken cancellationToken = default);
    Task DeleteCertificationAsync(Guid userId, Guid certificationId, CancellationToken cancellationToken = default);
}