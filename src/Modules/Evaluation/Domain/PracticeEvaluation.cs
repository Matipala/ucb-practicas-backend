using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Evaluation.Domain;

public enum EvaluationType
{
    Company,
    Academic,
}

/// <summary>Evaluación de una práctica: una empresarial y una académica.</summary>
public sealed class PracticeEvaluation : EntityBase
{
    public Guid PracticeId { get; set; }

    public Guid EvaluatorId { get; set; }

    public EvaluationType Type { get; set; }

    public decimal Score { get; set; }

    public decimal MaxScore { get; set; } = 100m;

    public string? Comments { get; set; }

    public DateTimeOffset EvaluatedAt { get; set; }
}
