using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("readiness")]
    [ProducesResponseType(typeof(InterviewReadinessDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<InterviewReadinessDto>> GetReadiness(CancellationToken cancellationToken)
    {
        return Ok(await _dashboardService.GetReadinessAsync(User.GetRequiredUserId(), cancellationToken));
    }

    [HttpGet("analytics")]
    [ProducesResponseType(typeof(AnalyticsDashboardDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<AnalyticsDashboardDto>> GetAnalytics(CancellationToken cancellationToken)
    {
        return Ok(await _dashboardService.GetAnalyticsAsync(User.GetRequiredUserId(), cancellationToken));
    }
}