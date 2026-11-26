using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Users.Domain;

/// <summary>Vínculo entre un usuario y una carrera. Para estudiantes incluye el registro universitario.</summary>
public sealed class UserCareer : EntityBase
{
    public Guid UserId { get; set; }

    public Guid CareerId { get; set; }

    public string? StudentCode { get; set; }

    public bool IsActive { get; set; } = true;
}
