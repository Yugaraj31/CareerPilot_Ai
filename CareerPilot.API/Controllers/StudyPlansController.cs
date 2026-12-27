using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/study-plans")]
[Authorize]
public class StudyPlansController : ControllerBase
{
    private readonly IStudyPlannerService _plannerService;

    public StudyPlansController(IStudyPlannerService plannerService)
    {
        _plannerService = plannerService;
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(StudyPlanDetailDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<StudyPlanDetailDto>> Generate(
        [FromBody] GenerateStudyPlanRequestDto request,
        CancellationToken cancellationToken)
    {
        var created = await _plannerService.GeneratePlanAsync(User.GetRequiredUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { planId = created.Id }, created);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<StudyPlanSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<StudyPlanSummaryDto>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _plannerService.ListPlansAsync(User.GetRequiredUserId(), cancellationToken));
    }

    [HttpGet("{planId:guid}")]
    [ProducesResponseType(typeof(StudyPlanDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StudyPlanDetailDto>> GetById(Guid planId, CancellationToken cancellationToken)
    {
        return Ok(await _plannerService.GetByIdAsync(User.GetRequiredUserId(), planId, cancellationToken));
    }

    [HttpPatch("{planId:guid}/topics/{topicId:guid}")]
    [ProducesResponseType(typeof(StudyPlanDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StudyPlanDetailDto>> UpdateTopic(
        Guid planId,
        Guid topicId,
        [FromBody] UpdateStudyTopicRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _plannerService.UpdateTopicAsync(User.GetRequiredUserId(), planId, topicId, request, cancellationToken));
    }

    [HttpPost("{planId:guid}/notes")]
    [ProducesResponseType(typeof(StudyNoteDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<StudyNoteDto>> AddNote(
        Guid planId,
        [FromBody] CreateStudyNoteRequestDto request,
        CancellationToken cancellationToken)
    {
        var note = await _plannerService.AddNoteAsync(User.GetRequiredUserId(), planId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, note);
    }

    [HttpPatch("{planId:guid}/flashcards/{flashcardId:guid}")]
    [ProducesResponseType(typeof(FlashcardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<FlashcardDto>> UpdateFlashcard(
        Guid planId,
        Guid flashcardId,
        [FromBody] UpdateFlashcardRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _plannerService.UpdateFlashcardAsync(User.GetRequiredUserId(), planId, flashcardId, request, cancellationToken));
    }

    [HttpPatch("{planId:guid}/exercises/{exerciseId:guid}")]
    [ProducesResponseType(typeof(CodingExerciseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CodingExerciseDto>> UpdateExercise(
        Guid planId,
        Guid exerciseId,
        [FromBody] UpdateCodingExerciseRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _plannerService.UpdateExerciseAsync(User.GetRequiredUserId(), planId, exerciseId, request, cancellationToken));
    }

    [HttpDelete("{planId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid planId, CancellationToken cancellationToken)
    {
        await _plannerService.DeletePlanAsync(User.GetRequiredUserId(), planId, cancellationToken);
        return NoContent();
    }
}