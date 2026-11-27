using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace UCB.Practicas.Api.Controllers;

/// <summary>
/// Endpoint de diagnóstico de la plataforma. No expone información sensible.
/// </summary>
[ApiController]
[Route("api/v1/system")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SystemController(IHostEnvironment environment) : ControllerBase
{
    [HttpGet("info")]
    [ProducesResponseType<SystemInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<SystemInfoResponse> GetInfo() =>
        Ok(new SystemInfoResponse(
            Application: "Plataforma de Prácticas Preprofesionales",
            Version: "0.1.0",
            Environment: environment.EnvironmentName,
            ServerTimeUtc: DateTimeOffset.UtcNow));
}

public sealed record SystemInfoResponse(
    string Application,
    string Version,
    string Environment,
    DateTimeOffset ServerTimeUtc);
