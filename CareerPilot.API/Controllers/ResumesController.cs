using CareerPilot.API.Extensions;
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
    private readonly IResumeTailoringService _tailoringService;

    public ResumesController(
        IResumeService resumeService,
        IResumeTailoringService tailoringService)
    {
        _resumeService = resumeService;
        _tailoringService = tailoringService;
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
            User.GetRequiredUserId(),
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
        return Ok(await _resumeService.ListAsync(User.GetRequiredUserId(), cancellationToken));
    }

    [HttpGet("{resumeId:guid}")]
    [ProducesResponseType(typeof(ResumeDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeDetailDto>> GetById(Guid resumeId, CancellationToken cancellationToken)
    {
        return Ok(await _resumeService.GetByIdAsync(User.GetRequiredUserId(), resumeId, cancellationToken));
    }

    [HttpPost("{resumeId:guid}/analyze")]
    [ProducesResponseType(typeof(ResumeAnalysisDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeAnalysisDto>> Analyze(Guid resumeId, CancellationToken cancellationToken)
    {
        return Ok(await _resumeService.AnalyzeAsync(User.GetRequiredUserId(), resumeId, cancellationToken));
    }

    [HttpDelete("{resumeId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid resumeId, CancellationToken cancellationToken)
    {
        await _resumeService.DeleteAsync(User.GetRequiredUserId(), resumeId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{resumeId:guid}/tailor")]
    [ProducesResponseType(typeof(ResumeVersionDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ResumeVersionDetailDto>> TailorForJob(
        Guid resumeId,
        [FromBody] TailorResumeRequestDto request,
        CancellationToken cancellationToken)
    {
        var version = await _tailoringService.TailorForJobAsync(User.GetRequiredUserId(), resumeId, request, cancellationToken);
        return CreatedAtAction(nameof(GetVersion), new { resumeId, versionId = version.Id }, version);
    }

    [HttpGet("{resumeId:guid}/versions")]
    [ProducesResponseType(typeof(IReadOnlyList<ResumeVersionSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ResumeVersionSummaryDto>>> ListVersions(
        Guid resumeId,
        CancellationToken cancellationToken)
    {
        return Ok(await _tailoringService.ListVersionsAsync(User.GetRequiredUserId(), resumeId, cancellationToken));
    }

    [HttpGet("{resumeId:guid}/versions/{versionId:guid}")]
    [ProducesResponseType(typeof(ResumeVersionDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeVersionDetailDto>> GetVersion(
        Guid resumeId,
        Guid versionId,
        CancellationToken cancellationToken)
    {
        return Ok(await _tailoringService.GetVersionAsync(User.GetRequiredUserId(), resumeId, versionId, cancellationToken));
    }

    [HttpPut("{resumeId:guid}/versions/{versionId:guid}")]
    [ProducesResponseType(typeof(ResumeVersionDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumeVersionDetailDto>> UpdateVersion(
        Guid resumeId,
        Guid versionId,
        [FromBody] UpdateResumeVersionRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _tailoringService.UpdateVersionAsync(User.GetRequiredUserId(), resumeId, versionId, request, cancellationToken));
    }

    [HttpGet("{resumeId:guid}/versions/{versionId:guid}/export/pdf")]
    public async Task<IActionResult> ExportPdf(
        Guid resumeId,
        Guid versionId,
        [FromQuery] bool includeCoverLetter = false,
        CancellationToken cancellationToken = default)
    {
        var exported = await _tailoringService.ExportVersionPdfAsync(
            User.GetRequiredUserId(),
            resumeId,
            versionId,
            includeCoverLetter,
            cancellationToken);

        return File(exported.Content, exported.ContentType, exported.FileName);
    }

    [HttpGet("{resumeId:guid}/versions/{versionId:guid}/export/docx")]
    public async Task<IActionResult> ExportDocx(
        Guid resumeId,
        Guid versionId,
        [FromQuery] bool includeCoverLetter = false,
        CancellationToken cancellationToken = default)
    {
        var exported = await _tailoringService.ExportVersionDocxAsync(
            User.GetRequiredUserId(),
            resumeId,
            versionId,
            includeCoverLetter,
            cancellationToken);

        return File(exported.Content, exported.ContentType, exported.FileName);
    }
}