using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Identity.Application.Abstractions;
using UCB.Practicas.Identity.Application.Contracts;

namespace UCB.Practicas.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    private const string RefreshCookieName = "ucb_refresh_token";
    private const string SessionMarkerCookieName = "ucb_session";
    private const string RefreshCookiePath = "/api/v1/auth";

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("auth")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var outcome = await authService.LoginAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (!outcome.Succeeded || outcome.Tokens is null || outcome.User is null)
        {
            return UnauthorizedProblem();
        }

        SetRefreshCookie(outcome.Tokens);

        return Ok(new AuthResponse(
            outcome.Tokens.AccessToken,
            outcome.Tokens.AccessTokenExpiresAt,
            outcome.User));
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[RefreshCookieName];

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return UnauthorizedProblem();
        }

        var outcome = await authService.RefreshAsync(refreshToken, cancellationToken);

        if (!outcome.Succeeded || outcome.Tokens is null || outcome.User is null)
        {
            DeleteRefreshCookie();
            return UnauthorizedProblem();
        }

        SetRefreshCookie(outcome.Tokens);

        return Ok(new AuthResponse(
            outcome.Tokens.AccessToken,
            outcome.Tokens.AccessTokenExpiresAt,
            outcome.User));
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var refreshToken = Request.Cookies[RefreshCookieName];

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            await authService.LogoutAsync(refreshToken, cancellationToken);
        }

        DeleteRefreshCookie();

        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<AuthUserResponse>(StatusCodes.Status200OK)]
    public ActionResult<AuthUserResponse> Me()
    {
        var userId = User.GetUserId();

        if (userId is null)
        {
            return Unauthorized();
        }

        var roles = User
            .FindAll(AuthClaimTypes.Role)
            .Select(claim => claim.Value)
            .Distinct()
            .ToList();

        var careerRoles = User
            .FindAll(AuthClaimTypes.CareerRole)
            .Select(claim => claim.Value.Split(':', 2))
            .Where(parts => parts.Length == 2 && Guid.TryParse(parts[1], out _))
            .Select(parts => new CareerRoleResponse(parts[0], Guid.Parse(parts[1])))
            .ToList();

        return Ok(new AuthUserResponse(
            userId.Value,
            User.FindFirst(AuthClaimTypes.Email)?.Value ?? string.Empty,
            User.FindFirst(AuthClaimTypes.Name)?.Value ?? string.Empty,
            roles,
            careerRoles));
    }

    private void SetRefreshCookie(AuthTokens tokens)
    {
        Response.Cookies.Append(RefreshCookieName, tokens.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = RefreshCookiePath,
            Expires = tokens.RefreshTokenExpiresAt,
            IsEssential = true,
        });

        // Marcador legible por el frontend: indica que existe una sesión que se puede restaurar.
        Response.Cookies.Append(SessionMarkerCookieName, "1", new CookieOptions
        {
            HttpOnly = false,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = tokens.RefreshTokenExpiresAt,
            IsEssential = true,
        });
    }

    private void DeleteRefreshCookie()
    {
        Response.Cookies.Delete(RefreshCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = RefreshCookiePath,
        });

        Response.Cookies.Delete(SessionMarkerCookieName, new CookieOptions
        {
            HttpOnly = false,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
        });
    }

    private ObjectResult UnauthorizedProblem() => Problem(
        title: "No autorizado",
        detail: "Credenciales inválidas o sesión expirada.",
        statusCode: StatusCodes.Status401Unauthorized);
}
