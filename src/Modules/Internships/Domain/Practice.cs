using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Internships.Domain;

public enum InternshipStatus
{
    Registered,
    InProgress,
    Finished,
    Approved,
    Rejected,
    Cancelled,
}

public enum Modality
{
    Onsite,
    Remote,
    Hybrid,
}

/// <summary>
/// Práctica preprofesional. Conserva la configuración con la que fue registrada
/// y las horas exigidas en ese momento.
/// </summary>
public sealed class Practice : EntityBase
{
    public Guid StudentId { get; set; }

    public Guid CareerId { get; set; }

    public Guid CompanyId { get; set; }

    public Guid? CompanyTutorId { get; set; }

    /// <summary>Docente encargado asignado al seguimiento.</summary>
    public Guid? CareerTeacherId { get; set; }

    public Guid CareerConfigurationId { get; set; }

    public InternshipStatus Status { get; set; } = InternshipStatus.Registered;

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public DateOnly? ActualStartDate { get; set; }

    public DateOnly? ActualEndDate { get; set; }

    public int RequiredHours { get; set; }

    public Modality Modality { get; set; } = Modality.Onsite;
}
