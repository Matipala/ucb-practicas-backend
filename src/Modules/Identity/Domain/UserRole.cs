using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Identity.Domain;

/// <summary>
/// Asignación de rol. Si <see cref="CareerId"/> es NULL, el rol es global
/// (solo el Administrador); si tiene valor, el rol queda acotado a esa carrera.
/// </summary>
public sealed class UserRole : EntityBase
{
    public Guid UserId { get; set; }

    public Guid RoleId { get; set; }

    public Guid? CareerId { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset AssignedAt { get; set; }
}
