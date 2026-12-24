using CareerPilot.API.Extensions;
using CareerPilot.Application.DTOs;
using CareerPilot.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CareerPilot.API.Controllers;

[ApiController]
[Route("api/companies")]
[Authorize]
public class CompanyResearchController : ControllerBase
{
    private readonly ICompanyResearchService _researchService;

    public CompanyResearchController(ICompanyResearchService researchService)
    {
        _researchService = researchService;
    }

    [HttpGet("{companyId:guid}/research")]
    [ProducesResponseType(typeof(CompanyResearchDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyResearchDto>> GetResearch(Guid companyId, CancellationToken cancellationToken)
    {
        return Ok(await _researchService.GetByCompanyIdAsync(companyId, cancellationToken));
    }

    [HttpPost("{companyId:guid}/sources")]
    [ProducesResponseType(typeof(ResearchSourceDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<ResearchSourceDto>> AddSource(
        Guid companyId,
        [FromBody] AddResearchSourceRequestDto request,
        CancellationToken cancellationToken)
    {
        var source = await _researchService.AddSourceAsync(companyId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, source);
    }

    [HttpDelete("{companyId:guid}/sources/{sourceId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteSource(Guid companyId, Guid sourceId, CancellationToken cancellationToken)
    {
        await _researchService.DeleteSourceAsync(companyId, sourceId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{companyId:guid}/research/synthesize")]
    [ProducesResponseType(typeof(CompanyResearchDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyResearchDto>> Synthesize(Guid companyId, CancellationToken cancellationToken)
    {
        return Ok(await _researchService.SynthesizeAsync(companyId, cancellationToken));
    }

    [HttpPost("research-from-application/{applicationId:guid}")]
    [ProducesResponseType(typeof(CompanyResearchDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyResearchDto>> ResearchFromApplication(
        Guid applicationId,
        CancellationToken cancellationToken)
    {
        return Ok(await _researchService.ResearchFromApplicationAsync(User.GetRequiredUserId(), applicationId, cancellationToken));
    }
}