using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.Careers.Application.Abstractions;
using UCB.Practicas.Careers.Application.Contracts;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Shared.Pagination;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/careers")]
[Authorize]
[Produces("application/json")]
public sealed class CareersController(ICareerService careerService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<CareerDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CareerDto>>> GetCareers(
        [FromQuery] CareerQuery query,
        CancellationToken cancellationToken)
    {
        var allowedCareerIds = User.IsAdmin() ? null : User.GetCareerIds();

        return Ok(await careerService.GetCareersAsync(query, allowedCareerIds, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CareerDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CareerDto>> GetCareer(
        Guid id,
        CancellationToken cancellationToken)
    {
        var allowedCareerIds = User.IsAdmin() ? null : User.GetCareerIds();
        var career = await careerService.GetCareerAsync(id, allowedCareerIds, cancellationToken);

        return career is null ? NotFound() : Ok(career);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CareerDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<CareerDto>> CreateCareer(
        [FromBody] CareerUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var result = await careerService.CreateCareerAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        return CreatedAtAction(nameof(GetCareer), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CareerDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CareerDto>> UpdateCareer(
        Guid id,
        [FromBody] CareerUpsertRequest request,
        CancellationToken cancellationToken)
    {
        return HandleResult(await careerService.UpdateCareerAsync(id, request, cancellationToken));
    }
}
