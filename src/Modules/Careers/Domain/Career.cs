using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Careers.Domain;

public sealed class Career : EntityBase
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
