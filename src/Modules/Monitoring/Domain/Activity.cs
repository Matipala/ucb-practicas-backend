using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Monitoring.Domain;

public enum ActivityStatus
{
    Recorded,
    Approved,
    Rejected,
}

/// <summary>Actividad realizada por el estudiante y sus horas.</summary>
public sealed class Activity : EntityBase
{
    public Guid PracticeId { get; set; }

    public DateOnly ActivityDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public decimal Hours { get; set; }

    public ActivityStatus Status { get; set; } = ActivityStatus.Recorded;

    public string? ReviewNote { get; set; }

    public Guid? ApprovedById { get; set; }

    public DateTimeOffset? ApprovedAt { get; set; }
}
