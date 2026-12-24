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
public class ApplicationsController : ControllerBase
{
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApplicationDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApplicationDetailDto>> Create(
        [FromBody] CreateApplicationRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _applicationService.CreateAsync(User.GetRequiredUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { applicationId = created.Id }, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<ApplicationSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<ApplicationSummaryDto>>> List(
        [FromQuery] ApplicationStatus? status,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _applicationService.ListAsync(User.GetRequiredUserId(), status, search, page, pageSize, cancellationToken));
    }

    [HttpGet("{applicationId:guid}")]
    [ProducesResponseType(typeof(ApplicationDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(Guid applicationId, CancellationToken cancellationToken)
    {
        return Ok(await _applicationService.GetByIdAsync(User.GetRequiredUserId(), applicationId, cancellationToken));
    }

    [HttpPatch("{applicationId:guid}/status")]
    [ProducesResponseType(typeof(ApplicationDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApplicationDetailDto>> UpdateStatus(
        Guid applicationId,
        [FromBody] UpdateApplicationStatusRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _applicationService.UpdateStatusAsync(User.GetRequiredUserId(), applicationId, request, cancellationToken));
    }

    [HttpPost("{applicationId:guid}/documents")]
    [ProducesResponseType(typeof(ApplicationDocumentDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApplicationDocumentDto>> AttachDocument(
        Guid applicationId,
        [FromBody] AttachApplicationDocumentRequestDto request,
        CancellationToken cancellationToken)
    {
        var doc = await _applicationService.AttachDocumentAsync(User.GetRequiredUserId(), applicationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, doc);
    }

    [HttpPost("{applicationId:guid}/approval-request")]
    [ProducesResponseType(typeof(ApplicationApprovalDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApplicationApprovalDto>> RequestApproval(
        Guid applicationId,
        [FromBody] CreateApprovalRequestDto request,
        CancellationToken cancellationToken)
    {
        var approval = await _applicationService.RequestSubmissionApprovalAsync(User.GetRequiredUserId(), applicationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, approval);
    }

    [HttpPost("{applicationId:guid}/approvals/{approvalId:guid}/decide")]
    [ProducesResponseType(typeof(ApplicationApprovalDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApplicationApprovalDto>> DecideApproval(
        Guid applicationId,
        Guid approvalId,
        [FromBody] DecideApprovalRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _applicationService.DecideApprovalAsync(User.GetRequiredUserId(), applicationId, approvalId, request, cancellationToken));
    }

    [HttpPost("{applicationId:guid}/recruiters")]
    [ProducesResponseType(typeof(RecruiterContactDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RecruiterContactDto>> AddRecruiter(
        Guid applicationId,
        [FromBody] AddRecruiterContactRequestDto request,
        CancellationToken cancellationToken)
    {
        var contact = await _applicationService.AddRecruiterContactAsync(User.GetRequiredUserId(), applicationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, contact);
    }

    [HttpPost("{applicationId:guid}/interviews")]
    [ProducesResponseType(typeof(InterviewRoundDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<InterviewRoundDto>> AddInterviewRound(
        Guid applicationId,
        [FromBody] UpsertInterviewRoundRequestDto request,
        CancellationToken cancellationToken)
    {
        var round = await _applicationService.AddInterviewRoundAsync(User.GetRequiredUserId(), applicationId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, round);
    }

    [HttpPut("{applicationId:guid}/interviews/{roundId:guid}")]
    [ProducesResponseType(typeof(InterviewRoundDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<InterviewRoundDto>> UpdateInterviewRound(
        Guid applicationId,
        Guid roundId,
        [FromBody] UpsertInterviewRoundRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _applicationService.UpdateInterviewRoundAsync(User.GetRequiredUserId(), applicationId, roundId, request, cancellationToken));
    }

    [HttpDelete("{applicationId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid applicationId, CancellationToken cancellationToken)
    {
        await _applicationService.DeleteAsync(User.GetRequiredUserId(), applicationId, cancellationToken);
        return NoContent();
    }
}