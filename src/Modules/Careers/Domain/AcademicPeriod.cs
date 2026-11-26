using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Careers.Domain;

public enum AcademicPeriodStatus
{
    Planned,
    Active,
    Closed,
}

public sealed class AcademicPeriod : EntityBase
{
    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateOnly StartsOn { get; set; }

    public DateOnly EndsOn { get; set; }

    public AcademicPeriodStatus Status { get; set; } = AcademicPeriodStatus.Planned;
}
