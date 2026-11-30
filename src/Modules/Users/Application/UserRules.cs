using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Users.Application;

/// <summary>Reglas de negocio puras, sin dependencia de base de datos ni HTTP.</summary>
public static class UserRules
{
    /// <summary>Roles que solo pueden existir acotados a una carrera.</summary>
    public static bool IsCareerScoped(string roleCode) =>
        roleCode is RoleCodes.CareerTeacher or RoleCodes.CareerDirector or RoleCodes.Student;

    /// <summary>Roles que no se acotan a una carrera.</summary>
    public static bool IsGlobalRole(string roleCode) =>
        roleCode is RoleCodes.Admin or RoleCodes.CompanyTutor;

    /// <summary>
    /// Las cuentas con algún rol institucional deben usar el dominio de la universidad.
    /// El tutor empresarial es externo y queda exceptuado si es su único rol.
    /// </summary>
    public static bool RequiresInstitutionalEmail(IEnumerable<string> roleCodes) =>
        roleCodes.Any(roleCode => !string.Equals(roleCode, RoleCodes.CompanyTutor, StringComparison.Ordinal));

    public static bool IsInstitutionalEmail(string email) =>
        email.Trim().EndsWith("@ucb.edu.bo", StringComparison.OrdinalIgnoreCase);

    public static string? ValidateRoleScope(string roleCode, Guid? careerId)
    {
        if (IsCareerScoped(roleCode) && careerId is null)
        {
            return $"El rol {roleCode} requiere una carrera.";
        }

        if (IsGlobalRole(roleCode) && careerId is not null)
        {
            return $"El rol {roleCode} es global y no se acota a una carrera.";
        }

        return null;
    }
}
