using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/mock-interviews")]
[Authorize]
public class MockInterviewsController : ControllerBase
{
    private readonly IMockInterviewService _mockService;

    public MockInterviewsController(IMockInterviewService mockService)
    {
        _mockService = mockService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(MockInterviewSessionDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<MockInterviewSessionDto>> Start(
        [FromBody] StartMockInterviewRequestDto request,
        CancellationToken cancellationToken)
    {
        var session = await _mockService.StartAsync(User.GetRequiredUserId(), request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { sessionId = session.Id }, session);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<MockInterviewSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<MockInterviewSummaryDto>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _mockService.ListAsync(User.GetRequiredUserId(), cancellationToken));
    }

    [HttpGet("{sessionId:guid}")]
    [ProducesResponseType(typeof(MockInterviewSessionDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<MockInterviewSessionDto>> GetById(Guid sessionId, CancellationToken cancellationToken)
    {
        return Ok(await _mockService.GetByIdAsync(User.GetRequiredUserId(), sessionId, cancellationToken));
    }

    [HttpPost("{sessionId:guid}/answer")]
    [ProducesResponseType(typeof(SubmitMockAnswerResultDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SubmitMockAnswerResultDto>> SubmitAnswer(
        Guid sessionId,
        [FromBody] SubmitMockAnswerRequestDto request,
        CancellationToken cancellationToken)
    {
        return Ok(await _mockService.SubmitCurrentAnswerAsync(User.GetRequiredUserId(), sessionId, request, cancellationToken));
    }
}