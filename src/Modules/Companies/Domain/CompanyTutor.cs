using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Companies.Domain;

/// <summary>Usuario externo que supervisa prácticas en una empresa.</summary>
public sealed class CompanyTutor : EntityBase
{
    public Guid CompanyId { get; set; }

    public Guid UserId { get; set; }

    public string Position { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
