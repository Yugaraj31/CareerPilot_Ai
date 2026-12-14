using CareerPilot.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IHostEnvironment _environment;

    public HealthController(IHostEnvironment environment)
    {
        _environment = environment;
    }

    [HttpGet]
    [ProducesResponseType(typeof(HealthResponseDto), StatusCodes.Status200OK)]
    public ActionResult<HealthResponseDto> Get()
    {
        var response = new HealthResponseDto(
            Status: "Healthy",
            Service: "CareerPilot.API",
            Environment: _environment.EnvironmentName,
            TimestampUtc: DateTime.UtcNow);

        return Ok(response);
    }
}