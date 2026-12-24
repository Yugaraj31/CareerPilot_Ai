using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DiscoveryController : ControllerBase
{
    private readonly IJobDiscoveryService _discoveryService;

    public DiscoveryController(IJobDiscoveryService discoveryService)
    {
        _discoveryService = discoveryService;
    }

    [HttpGet("sources")]
    [ProducesResponseType(typeof(IReadOnlyList<JobSourceDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobSourceDto>>> ListSources(CancellationToken cancellationToken)
    {
        return Ok(await _discoveryService.ListSourcesAsync(cancellationToken));
    }

    [HttpPost("sources")]
    [ProducesResponseType(typeof(JobSourceDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<JobSourceDto>> CreateSource(
        [FromBody] CreateJobSourceRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _discoveryService.CreateSourceAsync(request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpPost("sync/{sourceId:guid}")]
    [ProducesResponseType(typeof(JobSyncResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<JobSyncResultDto>> SyncSource(Guid sourceId, CancellationToken cancellationToken)
    {
        return Ok(await _discoveryService.SyncSourceAsync(sourceId, cancellationToken));
    }

    [HttpPost("sync-all")]
    [ProducesResponseType(typeof(IReadOnlyList<JobSyncResultDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<JobSyncResultDto>>> SyncAll(CancellationToken cancellationToken)
    {
        return Ok(await _discoveryService.SyncAllActiveSourcesAsync(cancellationToken));
    }
}