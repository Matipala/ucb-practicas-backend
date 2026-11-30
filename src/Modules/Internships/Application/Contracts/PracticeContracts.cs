using System.ComponentModel.DataAnnotations;
using UCB.Practicas.Internships.Domain;

namespace UCB.Practicas.Internships.Application.Contracts;

public sealed class PracticeQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public InternshipStatus? Status { get; set; }

    public Guid? CareerId { get; set; }

    public Guid? AcademicPeriodId { get; set; }
}

/// <summary>Alcance de datos que el usuario autenticado puede consultar.</summary>
public sealed record PracticeAccessScope(
    bool IsAdmin,
    Guid? StudentId,
    IReadOnlyCollection<Guid> TeacherCareerIds,
    IReadOnlyCollection<Guid> DirectorCareerIds,
    Guid? TutorUserId);

public sealed class PracticeCreateRequest
{
    [Required]
    public Guid CareerId { get; set; }

    [Required]
    public Guid AcademicPeriodId { get; set; }

    [Required]
    public Guid CompanyId { get; set; }

    public Guid? CompanyTutorId { get; set; }

    [Required]
    public DateOnly StartDate { get; set; }

    [Required]
    public DateOnly EndDate { get; set; }

    public Modality Modality { get; set; } = Modality.Onsite;
}

public sealed class AssignTutorRequest
{
    [Required(ErrorMessage = "Debe seleccionar un tutor.")]
    public Guid CompanyTutorId { get; set; }
}

public sealed record PracticeDto(
    Guid Id,
    Guid StudentId,
    string StudentName,
    string StudentEmail,
    Guid CareerId,
    string CareerName,
    Guid CompanyId,
    string CompanyName,
    Guid? CompanyTutorId,
    string? CompanyTutorName,
    Guid? CompanyTutorUserId,
    Guid? CareerTeacherId,
    string? CareerTeacherName,
    Guid AcademicPeriodId,
    string AcademicPeriodCode,
    Guid CareerConfigurationId,
    int ConfigurationVersion,
    int RequiredHours,
    InternshipStatus Status,
    DateOnly StartDate,
    DateOnly EndDate,
    Modality Modality,
    DateTimeOffset CreatedAt);
