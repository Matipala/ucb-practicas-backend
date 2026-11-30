using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.CareerConfig.Application.Abstractions;
using UCB.Practicas.CareerConfig.Application.Contracts;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/career-configurations")]
[Authorize]
[Produces("application/json")]
public sealed class CareerConfigurationsController(
    ICareerConfigurationService configurationService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CareerConfigurationSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CareerConfigurationSummaryDto>>> GetConfigurations(
        [FromQuery] Guid careerId,
        [FromQuery] Guid academicPeriodId,
        CancellationToken cancellationToken)
    {
        if (careerId == Guid.Empty || academicPeriodId == Guid.Empty)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Parámetros incompletos",
                Detail = "Debe indicar la carrera y el periodo académico.",
                Status = StatusCodes.Status400BadRequest,
            });
        }

        if (!CanRead(careerId))
        {
            return Forbid();
        }

        return Ok(await configurationService.GetConfigurationsAsync(
            careerId,
            academicPeriodId,
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CareerConfigurationDetailDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CareerConfigurationDetailDto>> GetConfiguration(
        Guid id,
        CancellationToken cancellationToken)
    {
        var configuration = await configurationService.GetConfigurationAsync(id, cancellationToken);

        if (configuration is null)
        {
            return NotFound();
        }

        if (!CanRead(configuration.CareerId))
        {
            return Forbid();
        }

        return Ok(configuration);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<CareerConfigurationDetailDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CareerConfigurationDetailDto>> CreateConfiguration(
        [FromBody] CareerConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        if (!CanWrite(request.CareerId))
        {
            return Forbid();
        }

        var result = await configurationService.CreateAsync(request, userId.Value, cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        return CreatedAtAction(
            nameof(GetConfiguration),
            new { id = result.Value!.Id },
            result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<CareerConfigurationDetailDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CareerConfigurationDetailDto>> UpdateConfiguration(
        Guid id,
        [FromBody] CareerConfigurationUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var current = await configurationService.GetConfigurationAsync(id, cancellationToken);

        if (current is null)
        {
            return NotFound();
        }

        if (!CanWrite(current.CareerId))
        {
            return Forbid();
        }

        return HandleResult(await configurationService.UpdateAsync(id, request, cancellationToken));
    }

    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<CareerConfigurationDetailDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CareerConfigurationDetailDto>> ActivateConfiguration(
        Guid id,
        CancellationToken cancellationToken)
    {
        var current = await configurationService.GetConfigurationAsync(id, cancellationToken);

        if (current is null)
        {
            return NotFound();
        }

        if (!CanWrite(current.CareerId))
        {
            return Forbid();
        }

        return HandleResult(await configurationService.ActivateAsync(id, cancellationToken));
    }

    private bool CanRead(Guid careerId) =>
        User.IsAdmin() ||
        User.HasRoleInCareer(RoleCodes.CareerTeacher, careerId) ||
        User.HasRoleInCareer(RoleCodes.CareerDirector, careerId);

    private bool CanWrite(Guid careerId) =>
        User.HasRoleInCareer(RoleCodes.CareerTeacher, careerId);
}
