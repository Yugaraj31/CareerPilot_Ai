using System.Security.Claims;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly ICandidateProfileService _profileService;

    public ProfileController(ICandidateProfileService profileService)
    {
        _profileService = profileService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(CandidateProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateProfileDto>> Get(CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        return Ok(await _profileService.GetProfileAsync(userId, cancellationToken));
    }

    [HttpPut]
    [ProducesResponseType(typeof(CandidateProfileDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateProfileDto>> Upsert(
        [FromBody] UpsertCandidateProfileRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetRequiredUserId();
        return Ok(await _profileService.UpsertProfileAsync(userId, request, cancellationToken));
    }

    [HttpPost("skills")]
    [ProducesResponseType(typeof(CandidateSkillDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CandidateSkillDto>> AddSkill(
        [FromBody] UpsertSkillRequestDto request,
        CancellationToken cancellationToken)
    {
        var skill = await _profileService.AddSkillAsync(GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, skill);
    }

    [HttpPut("skills/{skillId:guid}")]
    [ProducesResponseType(typeof(CandidateSkillDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateSkillDto>> UpdateSkill(
        Guid skillId,
        [FromBody] UpsertSkillRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _profileService.UpdateSkillAsync(GetRequiredUserId(), skillId, request, cancellationToken));
    }

    [HttpDelete("skills/{skillId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteSkill(Guid skillId, CancellationToken cancellationToken)
    {
        await _profileService.DeleteSkillAsync(GetRequiredUserId(), skillId, cancellationToken);
        return NoContent();
    }

    [HttpPost("experiences")]
    [ProducesResponseType(typeof(CandidateExperienceDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CandidateExperienceDto>> AddExperience(
        [FromBody] UpsertExperienceRequestDto request,
        CancellationToken cancellationToken)
    {
        var experience = await _profileService.AddExperienceAsync(GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, experience);
    }

    [HttpPut("experiences/{experienceId:guid}")]
    [ProducesResponseType(typeof(CandidateExperienceDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateExperienceDto>> UpdateExperience(
        Guid experienceId,
        [FromBody] UpsertExperienceRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _profileService.UpdateExperienceAsync(GetRequiredUserId(), experienceId, request, cancellationToken));
    }

    [HttpDelete("experiences/{experienceId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteExperience(Guid experienceId, CancellationToken cancellationToken)
    {
        await _profileService.DeleteExperienceAsync(GetRequiredUserId(), experienceId, cancellationToken);
        return NoContent();
    }

    [HttpPost("education")]
    [ProducesResponseType(typeof(CandidateEducationDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CandidateEducationDto>> AddEducation(
        [FromBody] UpsertEducationRequestDto request,
        CancellationToken cancellationToken)
    {
        var education = await _profileService.AddEducationAsync(GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, education);
    }

    [HttpPut("education/{educationId:guid}")]
    [ProducesResponseType(typeof(CandidateEducationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateEducationDto>> UpdateEducation(
        Guid educationId,
        [FromBody] UpsertEducationRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _profileService.UpdateEducationAsync(GetRequiredUserId(), educationId, request, cancellationToken));
    }

    [HttpDelete("education/{educationId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteEducation(Guid educationId, CancellationToken cancellationToken)
    {
        await _profileService.DeleteEducationAsync(GetRequiredUserId(), educationId, cancellationToken);
        return NoContent();
    }

    [HttpPost("certifications")]
    [ProducesResponseType(typeof(CandidateCertificationDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CandidateCertificationDto>> AddCertification(
        [FromBody] UpsertCertificationRequestDto request,
        CancellationToken cancellationToken)
    {
        var cert = await _profileService.AddCertificationAsync(GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, cert);
    }

    [HttpPut("certifications/{certificationId:guid}")]
    [ProducesResponseType(typeof(CandidateCertificationDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CandidateCertificationDto>> UpdateCertification(
        Guid certificationId,
        [FromBody] UpsertCertificationRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _profileService.UpdateCertificationAsync(GetRequiredUserId(), certificationId, request, cancellationToken));
    }

    [HttpDelete("certifications/{certificationId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteCertification(Guid certificationId, CancellationToken cancellationToken)
    {
        await _profileService.DeleteCertificationAsync(GetRequiredUserId(), certificationId, cancellationToken);
        return NoContent();
    }

    private Guid GetRequiredUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(claim, out var userId))
        {
            throw new UnauthorizedAccessException("Authenticated user identifier is missing.");
        }

        return userId;
    }
}