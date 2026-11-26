using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Evaluation.Domain;

/// <summary>Puntaje de un criterio dentro de una evaluación.</summary>
public sealed class EvaluationScore : EntityBase
{
    public Guid EvaluationId { get; set; }

    public Guid CriterionId { get; set; }

    public decimal Score { get; set; }

    public string? Comments { get; set; }
}
