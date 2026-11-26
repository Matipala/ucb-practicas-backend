using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Evaluation.Domain;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Evaluation;

public sealed class EvaluationConfiguration : IEntityTypeConfiguration<PracticeEvaluation>
{
    public void Configure(EntityTypeBuilder<PracticeEvaluation> builder)
    {
        builder.ToTable("evaluations", "evaluation", table =>
        {
            table.HasCheckConstraint("ck_evaluations_max_score", "max_score > 0");
            table.HasCheckConstraint(
                "ck_evaluations_score",
                "score >= 0 AND score <= max_score");
            table.HasCheckConstraint(
                "ck_evaluations_type",
                "type IN ('Company', 'Academic')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Score).HasPrecision(5, 2);
        builder.Property(x => x.MaxScore).HasPrecision(5, 2);
        builder.Property(x => x.Comments).HasMaxLength(2000);

        builder.HasIndex(x => new { x.PracticeId, x.Type })
            .IsUnique()
            .HasDatabaseName("ux_evaluations_practice_type");

        builder.HasOne<Practice>()
            .WithMany()
            .HasForeignKey(x => x.PracticeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.EvaluatorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
