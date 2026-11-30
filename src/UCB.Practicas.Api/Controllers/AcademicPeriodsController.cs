using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.Careers.Application.Abstractions;
using UCB.Practicas.Careers.Application.Contracts;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Shared.Pagination;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/academic-periods")]
[Authorize]
[Produces("application/json")]
public sealed class AcademicPeriodsController(ICareerService careerService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<AcademicPeriodDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<AcademicPeriodDto>>> GetAcademicPeriods(
        [FromQuery] AcademicPeriodQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await careerService.GetAcademicPeriodsAsync(query, cancellationToken));
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<AcademicPeriodDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<AcademicPeriodDto>> CreateAcademicPeriod(
        [FromBody] AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var result = await careerService.CreateAcademicPeriodAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        return Created($"/api/v1/academic-periods/{result.Value!.Id}", result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<AcademicPeriodDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AcademicPeriodDto>> UpdateAcademicPeriod(
        Guid id,
        [FromBody] AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken)
    {
        return HandleResult(
            await careerService.UpdateAcademicPeriodAsync(id, request, cancellationToken));
    }
}
