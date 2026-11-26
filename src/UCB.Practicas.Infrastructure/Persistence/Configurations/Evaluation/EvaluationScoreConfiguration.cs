using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Evaluation.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Evaluation;

public sealed class EvaluationScoreConfiguration : IEntityTypeConfiguration<EvaluationScore>
{
    public void Configure(EntityTypeBuilder<EvaluationScore> builder)
    {
        builder.ToTable("evaluation_scores", "evaluation", table =>
            table.HasCheckConstraint("ck_evaluation_scores_score", "score >= 0"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Score).HasPrecision(5, 2);
        builder.Property(x => x.Comments).HasMaxLength(500);

        builder.HasIndex(x => new { x.EvaluationId, x.CriterionId })
            .IsUnique()
            .HasDatabaseName("ux_evaluation_scores_criterion");

        builder.HasOne<PracticeEvaluation>()
            .WithMany()
            .HasForeignKey(x => x.EvaluationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<EvaluationCriterion>()
            .WithMany()
            .HasForeignKey(x => x.CriterionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
