using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.Companies.Application.Abstractions;
using UCB.Practicas.Companies.Application.Contracts;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Shared.Pagination;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/companies")]
[Authorize]
[Produces("application/json")]
public sealed class CompaniesController(ICompanyService companyService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<CompanyDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<CompanyDto>>> GetCompanies(
        [FromQuery] CompanyQuery query,
        CancellationToken cancellationToken)
    {
        return Ok(await companyService.GetCompaniesAsync(
            query,
            includeInactive: User.IsAdmin(),
            cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CompanyDto>> GetCompany(
        Guid id,
        CancellationToken cancellationToken)
    {
        var company = await companyService.GetCompanyAsync(
            id,
            includeInactive: User.IsAdmin(),
            cancellationToken);

        return company is null ? NotFound() : Ok(company);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CompanyDto>> CreateCompany(
        [FromBody] CompanyUpsertRequest request,
        CancellationToken cancellationToken)
    {
        var result = await companyService.CreateCompanyAsync(request, cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        return CreatedAtAction(nameof(GetCompany), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CompanyDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyDto>> UpdateCompany(
        Guid id,
        [FromBody] CompanyUpsertRequest request,
        CancellationToken cancellationToken)
    {
        return HandleResult(await companyService.UpdateCompanyAsync(id, request, cancellationToken));
    }

    [HttpGet("{id:guid}/tutors")]
    [ProducesResponseType<IReadOnlyList<CompanyTutorDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CompanyTutorDto>>> GetTutors(
        Guid id,
        CancellationToken cancellationToken)
    {
        return HandleResult(await companyService.GetTutorsAsync(
            id,
            includeInactive: User.IsAdmin(),
            cancellationToken));
    }

    [HttpPost("{id:guid}/tutors")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CompanyTutorDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyTutorDto>> UpsertTutor(
        Guid id,
        [FromBody] CompanyTutorRequest request,
        CancellationToken cancellationToken)
    {
        return HandleResult(await companyService.UpsertTutorAsync(id, request, cancellationToken));
    }

    [HttpPut("{id:guid}/tutors/{tutorId:guid}")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType<CompanyTutorDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<CompanyTutorDto>> UpdateTutor(
        Guid id,
        Guid tutorId,
        [FromBody] CompanyTutorUpdateRequest request,
        CancellationToken cancellationToken)
    {
        return HandleResult(
            await companyService.UpdateTutorAsync(id, tutorId, request, cancellationToken));
    }
}
