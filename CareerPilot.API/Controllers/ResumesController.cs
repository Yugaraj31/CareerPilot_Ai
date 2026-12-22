using System.Security.Claims;
using CareerPilot.API.Models;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ResumesController : ControllerBase
{
    private readonly IResumeService _resumeService;

    public ResumesController(IResumeService resumeService)
    {
        _resumeService = resumeService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [ProducesResponseType(typeof(ResumeDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ResumeDetailDto>> Upload(
        [FromForm] UploadResumeForm form,
        CancellationToken cancellationToken)
    {
        await using var stream = form.File.OpenReadStream();
        var result = await _resumeService.UploadAsync(
            GetRequiredUserId(),
            stream,
            form.File.FileName,
            form.File.ContentType,
            form.File.Length,
            form.Title,
            form.SetAsPrimary,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { resumeId = result.Id }, result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ResumeSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResumeSummaryDto>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _resumeService.ListAsync(GetRequiredUserId(), cancellationToken));
    }

    [HttpGet("{resumeId:guid}")]
    [ProducesResponseType(typeof(ResumeDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeDetailDto>> GetById(Guid resumeId, CancellationToken cancellationToken)
    {
        return Ok(await _resumeService.GetByIdAsync(GetRequiredUserId(), resumeId, cancellationToken));
    }

    [HttpPost("{resumeId:guid}/analyze")]
    [ProducesResponseType(typeof(ResumeAnalysisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeAnalysisDto>> Analyze(Guid resumeId, CancellationToken cancellationToken)
    {
        return Ok(await _resumeService.AnalyzeAsync(GetRequiredUserId(), resumeId, cancellationToken));
    }

    [HttpDelete("{resumeId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid resumeId, CancellationToken cancellationToken)
    {
        await _resumeService.DeleteAsync(GetRequiredUserId(), resumeId, cancellationToken);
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