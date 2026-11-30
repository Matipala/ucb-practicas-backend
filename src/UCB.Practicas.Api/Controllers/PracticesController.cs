using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Internships.Application.Abstractions;
using UCB.Practicas.Internships.Application.Contracts;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/practices")]
[Authorize]
[Produces("application/json")]
public sealed class PracticesController(IPracticeService practiceService) : ApiControllerBase
{
    [HttpGet]
    [ProducesResponseType<PagedResult<PracticeDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PracticeDto>>> GetPractices(
        [FromQuery] PracticeQuery query,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();

        var scope = new PracticeAccessScope(
            IsAdmin: User.IsAdmin(),
            StudentId: User.IsInRole(RoleCodes.Student) ? userId : null,
            TeacherCareerIds: User.GetCareerIdsForRole(RoleCodes.CareerTeacher),
            DirectorCareerIds: User.GetCareerIdsForRole(RoleCodes.CareerDirector),
            TutorUserId: User.IsInRole(RoleCodes.CompanyTutor) ? userId : null);

        return Ok(await practiceService.GetPracticesAsync(query, scope, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<PracticeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PracticeDto>> GetPractice(
        Guid id,
        CancellationToken cancellationToken)
    {
        var practice = await practiceService.GetPracticeAsync(id, cancellationToken);

        if (practice is null)
        {
            return NotFound();
        }

        if (!CanRead(practice))
        {
            return Forbid();
        }

        return Ok(practice);
    }

    [HttpPost]
    [Authorize(Policy = AuthPolicies.StudentOnly)]
    [ProducesResponseType<PracticeDto>(StatusCodes.Status201Created)]
    public async Task<ActionResult<PracticeDto>> CreatePractice(
        [FromBody] PracticeCreateRequest request,
        CancellationToken cancellationToken)
    {
        var studentId = User.GetUserId();

        if (studentId is null)
        {
            return Unauthorized();
        }

        var result = await practiceService.CreateAsync(studentId.Value, request, cancellationToken);

        if (result.IsFailure)
        {
            return HandleResult(result);
        }

        return CreatedAtAction(nameof(GetPractice), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPost("{id:guid}/tutor")]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<PracticeDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PracticeDto>> AssignTutor(
        Guid id,
        [FromBody] AssignTutorRequest request,
        CancellationToken cancellationToken)
    {
        var practice = await practiceService.GetPracticeAsync(id, cancellationToken);

        if (practice is null)
        {
            return NotFound();
        }

        if (!CanWrite(practice))
        {
            return Forbid();
        }

        return HandleResult(
            await practiceService.AssignTutorAsync(id, request.CompanyTutorId, cancellationToken));
    }

    [HttpPost("{id:guid}/approve")]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<PracticeDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PracticeDto>> ApprovePractice(
        Guid id,
        CancellationToken cancellationToken)
    {
        var teacherId = User.GetUserId();
        var practice = await practiceService.GetPracticeAsync(id, cancellationToken);

        if (teacherId is null)
        {
            return Unauthorized();
        }

        if (practice is null)
        {
            return NotFound();
        }

        if (!CanWrite(practice))
        {
            return Forbid();
        }

        return HandleResult(
            await practiceService.ApproveAsync(id, teacherId.Value, cancellationToken));
    }

    [HttpPost("{id:guid}/reject")]
    [Authorize(Policy = AuthPolicies.TeacherOnly)]
    [ProducesResponseType<PracticeDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PracticeDto>> RejectPractice(
        Guid id,
        CancellationToken cancellationToken)
    {
        var practice = await practiceService.GetPracticeAsync(id, cancellationToken);

        if (practice is null)
        {
            return NotFound();
        }

        if (!CanWrite(practice))
        {
            return Forbid();
        }

        return HandleResult(await practiceService.RejectAsync(id, cancellationToken));
    }

    private bool CanRead(PracticeDto practice)
    {
        var userId = User.GetUserId();

        return User.IsAdmin() ||
               (userId.HasValue &&
                (practice.StudentId == userId.Value ||
                 practice.CompanyTutorUserId == userId.Value)) ||
               User.HasRoleInCareer(RoleCodes.CareerTeacher, practice.CareerId) ||
               User.HasRoleInCareer(RoleCodes.CareerDirector, practice.CareerId);
    }

    private bool CanWrite(PracticeDto practice) =>
        User.HasRoleInCareer(RoleCodes.CareerTeacher, practice.CareerId);
}
