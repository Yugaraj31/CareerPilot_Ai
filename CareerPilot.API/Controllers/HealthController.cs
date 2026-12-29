using CareerPilot.Application.Common.Options;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IHostEnvironment _environment;
    private readonly ISystemHealthService _healthService;
    private readonly IAIProvider _aiProvider;
    private readonly AIOptions _aiOptions;

    public HealthController(
        IHostEnvironment environment,
        ISystemHealthService healthService,
        IAIProvider aiProvider,
        IOptions<AIOptions> aiOptions)
    {
        _environment = environment;
        _healthService = healthService;
        _aiProvider = aiProvider;
        _aiOptions = aiOptions.Value;
    }

    [HttpGet]
    [ProducesResponseType(typeof(HealthResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<HealthResponseDto>> Get(CancellationToken cancellationToken)
    {
        var response = await _healthService.CheckHealthAsync(
            _environment.EnvironmentName,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("ai-ping")]
    [ProducesResponseType(typeof(AIPingResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<AIPingResponseDto>> PingAI(
        [FromBody] AIPingRequestDto request,
        CancellationToken cancellationToken)
    {
        var activeModel = string.Equals(_aiOptions.Provider, "Gemini", StringComparison.OrdinalIgnoreCase)
            ? _aiOptions.GeminiModel
            : _aiOptions.OllamaModel;

        try
        {
            var reply = await _aiProvider.GenerateAsync(request.Prompt, cancellationToken);
            return Ok(new AIPingResponseDto(
                Provider: _aiOptions.Provider,
                Model: activeModel,
                Response: reply,
                TimestampUtc: DateTime.UtcNow));
        }
        catch (InvalidOperationException ex)
        {
            return Problem(
                title: "AI Service Unavailable",
                detail: ex.Message,
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}