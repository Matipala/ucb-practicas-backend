using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Monitoring.Domain;

public enum FollowUpScope
{
    Academic,
    Company,
}

/// <summary>Observación o registro de seguimiento sobre una práctica.</summary>
public sealed class FollowUp : EntityBase
{
    public Guid PracticeId { get; set; }

    public Guid AuthorId { get; set; }

    public FollowUpScope Scope { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTimeOffset FollowUpDate { get; set; }
}
