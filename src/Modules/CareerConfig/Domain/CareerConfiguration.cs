using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.CareerConfig.Domain;

public enum ConfigurationStatus
{
    Draft,
    Active,
    Archived,
}

/// <summary>
/// Versión de la configuración de prácticas de una carrera para un periodo.
/// Una vez usada por una práctica no se edita: se crea una versión nueva.
/// </summary>
public sealed class CareerConfiguration : EntityBase
{
    public Guid CareerId { get; set; }

    public Guid AcademicPeriodId { get; set; }

    public int Version { get; set; } = 1;

    public int RequiredHours { get; set; }

    public string? Description { get; set; }

    public ConfigurationStatus Status { get; set; } = ConfigurationStatus.Draft;

    public Guid CreatedById { get; set; }

    public DateTimeOffset? ActivatedAt { get; set; }
}
