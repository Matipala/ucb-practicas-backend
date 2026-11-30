using System.ComponentModel.DataAnnotations;
using UCB.Practicas.CareerConfig.Domain;

namespace UCB.Practicas.CareerConfig.Application.Contracts;

public sealed class RequirementRequest
{
    [Required(ErrorMessage = "El nombre del requisito es obligatorio.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public bool RequiresDocument { get; set; }

    public bool IsMandatory { get; set; } = true;

    [MaxLength(100)]
    public string? AllowedFormats { get; set; }

    [Range(1, 100)]
    public int? MaxSizeMb { get; set; }
}

public sealed class EvaluationCriterionRequest
{
    [Required(ErrorMessage = "El nombre del criterio es obligatorio.")]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public CriterionScope Scope { get; set; }

    [Range(0.01, 1000)]
    public decimal MaxScore { get; set; }
}

public sealed class CareerConfigurationRequest
{
    [Required]
    public Guid CareerId { get; set; }

    [Required]
    public Guid AcademicPeriodId { get; set; }

    [Range(1, 10000, ErrorMessage = "Las horas requeridas deben ser mayores a cero.")]
    public int RequiredHours { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public List<RequirementRequest> Requirements { get; set; } = [];

    public List<EvaluationCriterionRequest> EvaluationCriteria { get; set; } = [];
}

public sealed class CareerConfigurationUpdateRequest
{
    [Range(1, 10000, ErrorMessage = "Las horas requeridas deben ser mayores a cero.")]
    public int RequiredHours { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public List<RequirementRequest> Requirements { get; set; } = [];

    public List<EvaluationCriterionRequest> EvaluationCriteria { get; set; } = [];
}

public sealed record RequirementDto(
    Guid Id,
    string Name,
    string? Description,
    bool RequiresDocument,
    bool IsMandatory,
    string? AllowedFormats,
    int? MaxSizeMb,
    int SortOrder,
    bool IsActive);

public sealed record EvaluationCriterionDto(
    Guid Id,
    string Name,
    string? Description,
    CriterionScope Scope,
    decimal MaxScore,
    int SortOrder,
    bool IsActive);

public sealed record CareerConfigurationSummaryDto(
    Guid Id,
    Guid CareerId,
    string CareerName,
    Guid AcademicPeriodId,
    string AcademicPeriodCode,
    string AcademicPeriodName,
    int Version,
    int RequiredHours,
    ConfigurationStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ActivatedAt,
    int RequirementCount,
    int EvaluationCriterionCount);

public sealed record CareerConfigurationDetailDto(
    Guid Id,
    Guid CareerId,
    string CareerName,
    Guid AcademicPeriodId,
    string AcademicPeriodCode,
    string AcademicPeriodName,
    int Version,
    int RequiredHours,
    string? Description,
    ConfigurationStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ActivatedAt,
    Guid CreatedById,
    IReadOnlyList<RequirementDto> Requirements,
    IReadOnlyList<EvaluationCriterionDto> EvaluationCriteria);
