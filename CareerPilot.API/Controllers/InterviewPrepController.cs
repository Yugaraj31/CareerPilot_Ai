using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using CareerPilot.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/interview-prep")]
[Authorize]
public class InterviewPrepController : ControllerBase
{
    private readonly IInterviewPrepService _prepService;

    public InterviewPrepController(IInterviewPrepService prepService)
    {
        _prepService = prepService;
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(GenerateInterviewQuestionsResultDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<GenerateInterviewQuestionsResultDto>> Generate(
        [FromBody] GenerateInterviewQuestionsRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _prepService.GenerateForJobAsync(User.GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPost("questions")]
    [ProducesResponseType(typeof(InterviewQuestionDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<InterviewQuestionDto>> CreateCustom(
        [FromBody] CreateInterviewQuestionRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _prepService.CreateCustomQuestionAsync(User.GetRequiredUserId(), request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, created);
    }

    [HttpGet("questions")]
    [ProducesResponseType(typeof(PagedResultDto<InterviewQuestionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<InterviewQuestionDto>>> List(
        [FromQuery] Guid? jobPostingId,
        [FromQuery] string? topic,
        [FromQuery] QuestionCategory? category,
        [FromQuery] QuestionDifficulty? difficulty,
        [FromQuery] bool? isPracticed,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _prepService.ListQuestionsAsync(
            User.GetRequiredUserId(),
            jobPostingId,
            topic,
            category,
            difficulty,
            isPracticed,
            page,
            pageSize,
            cancellationToken));
    }

    [HttpPatch("questions/{questionId:guid}/practice")]
    [ProducesResponseType(typeof(InterviewQuestionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<InterviewQuestionDto>> UpdatePractice(
        Guid questionId,
        [FromBody] UpdateQuestionPracticeRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _prepService.UpdatePracticeStatusAsync(User.GetRequiredUserId(), questionId, request, cancellationToken));
    }

    [HttpDelete("questions/{questionId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid questionId, CancellationToken cancellationToken)
    {
        await _prepService.DeleteQuestionAsync(User.GetRequiredUserId(), questionId, cancellationToken);
        return NoContent();
    }
}