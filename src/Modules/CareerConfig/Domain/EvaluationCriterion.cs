using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.CareerConfig.Domain;

public enum CriterionScope
{
    Company,
    Academic,
}

/// <summary>Criterio de evaluación definido por la carrera para este periodo.</summary>
public sealed class EvaluationCriterion : EntityBase
{
    public Guid CareerConfigurationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public CriterionScope Scope { get; set; }

    public decimal MaxScore { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
