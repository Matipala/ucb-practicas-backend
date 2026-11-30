using System.Security.Claims;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Identity.Application;

public static class ClaimsPrincipalExtensions
{
    public static Guid? GetUserId(this ClaimsPrincipal principal) =>
        Guid.TryParse(principal.FindFirst(AuthClaimTypes.Subject)?.Value, out var id)
            ? id
            : null;

    public static bool IsAdmin(this ClaimsPrincipal principal) =>
        principal.HasClaim(AuthClaimTypes.Role, RoleCodes.Admin);

    /// <summary>Verifica que el usuario tenga ese rol específicamente dentro de la carrera.</summary>
    public static bool HasRoleInCareer(this ClaimsPrincipal principal, string role, Guid careerId) =>
        principal.HasClaim(AuthClaimTypes.CareerRole, $"{role}:{careerId}");

    /// <summary>Acceso de lectura a la carrera: administrador o cualquier vínculo con ella.</summary>
    public static bool CanAccessCareer(this ClaimsPrincipal principal, Guid careerId) =>
        principal.IsAdmin() ||
        principal.HasClaim(AuthClaimTypes.Career, careerId.ToString());

    public static IReadOnlyList<Guid> GetCareerIds(this ClaimsPrincipal principal) =>
        principal.FindAll(AuthClaimTypes.Career)
            .Select(claim => Guid.TryParse(claim.Value, out var id) ? id : (Guid?)null)
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();
}
