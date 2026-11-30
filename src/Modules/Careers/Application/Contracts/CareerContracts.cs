using System.ComponentModel.DataAnnotations;
using UCB.Practicas.Careers.Domain;

namespace UCB.Practicas.Careers.Application.Contracts;

public sealed class CareerQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public bool? IsActive { get; set; }
}

public sealed class CareerUpsertRequest
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(20)]
    [RegularExpression("^[A-Za-z0-9-]+$", ErrorMessage = "Use solo letras, números y guiones.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record CareerDto(
    Guid Id,
    string Code,
    string Name,
    string? Description,
    bool IsActive);

public sealed class AcademicPeriodQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }
}

public sealed class AcademicPeriodUpsertRequest
{
    [Required(ErrorMessage = "El código es obligatorio.")]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateOnly StartsOn { get; set; }

    [Required]
    public DateOnly EndsOn { get; set; }

    public AcademicPeriodStatus Status { get; set; } = AcademicPeriodStatus.Planned;
}

public sealed record AcademicPeriodDto(
    Guid Id,
    string Code,
    string Name,
    DateOnly StartsOn,
    DateOnly EndsOn,
    AcademicPeriodStatus Status);
