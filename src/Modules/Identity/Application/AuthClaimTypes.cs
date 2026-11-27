namespace UCB.Practicas.Identity.Application;

/// <summary>Nombres de claims propios del token. Se usan literales para evitar el mapeo automático de .NET.</summary>
public static class AuthClaimTypes
{
    public const string Subject = "sub";
    public const string Email = "email";
    public const string Name = "name";
    public const string Role = "role";

    /// <summary>Rol acotado a una carrera, con formato "ROL:careerId".</summary>
    public const string CareerRole = "career_role";

    /// <summary>Carreras a las que el usuario está vinculado.</summary>
    public const string Career = "career";
}
