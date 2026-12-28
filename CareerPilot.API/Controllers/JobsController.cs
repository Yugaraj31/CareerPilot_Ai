using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly IJobService _jobService;

    public JobsController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(JobDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<JobDetailDto>> Create(
        [FromBody] CreateJobPostingRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _jobService.CreateJobAsync(User.GetRequiredUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { jobId = created.Id }, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<JobSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<JobSummaryDto>>> List(
        [FromQuery] string? search,
        [FromQuery] string? company,
        [FromQuery] string? country,
        [FromQuery] JobRemoteType? remoteType,
        [FromQuery] bool includeExpired = false,
        [FromQuery] bool savedOnly = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _jobService.ListJobsAsync(
            User.GetRequiredUserId(),
            search,
            company,
            country,
            remoteType,
            includeExpired,
            savedOnly,
            page,
            pageSize,
            cancellationToken));
    }

    [HttpGet("{jobId:guid}")]
    [ProducesResponseType(typeof(JobDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobDetailDto>> GetById(Guid jobId, CancellationToken cancellationToken)
    {
        return Ok(await _jobService.GetByIdAsync(User.GetRequiredUserId(), jobId, cancellationToken));
    }

    [HttpPost("{jobId:guid}/match")]
    [ProducesResponseType(typeof(JobMatchScoreDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobMatchScoreDto>> CalculateMatch(
        Guid jobId,
        [FromBody] CalculateMatchRequestDto? request,
        CancellationToken cancellationToken)
    {
        return Ok(await _jobService.CalculateMatchAsync(
            User.GetRequiredUserId(),
            jobId,
            request?.ResumeId,
            cancellationToken));
    }

    [HttpPost("{jobId:guid}/save")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Save(
        Guid jobId,
        [FromBody] SaveJobRequestDto? request,
        CancellationToken cancellationToken)
    {
        await _jobService.SaveJobAsync(User.GetRequiredUserId(), jobId, request?.Notes, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{jobId:guid}/save")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Unsave(Guid jobId, CancellationToken cancellationToken)
    {
        await _jobService.UnsaveJobAsync(User.GetRequiredUserId(), jobId, cancellationToken);
        return NoContent();
    }

    [HttpGet("morning-picks")]
    [ProducesResponseType(typeof(IReadOnlyList<JobSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobSummaryDto>>> GetMorningPicks(
    [FromQuery] int limit = 6,
    CancellationToken cancellationToken = default)
    {
        return Ok(await _jobService.GetMorningPicksAsync(User.GetRequiredUserId(), limit, cancellationToken));
    }
}