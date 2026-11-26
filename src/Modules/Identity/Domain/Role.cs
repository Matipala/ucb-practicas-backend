using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Identity.Domain;

public sealed class Role : EntityBase
{
    /// <summary>Código técnico: ADMIN, CAREER_TEACHER, CAREER_DIRECTOR, STUDENT, COMPANY_TUTOR.</summary>
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
