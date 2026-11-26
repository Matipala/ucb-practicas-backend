using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.CareerConfig.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.CareerConfig;

public sealed class EvaluationCriterionConfiguration : IEntityTypeConfiguration<EvaluationCriterion>
{
    public void Configure(EntityTypeBuilder<EvaluationCriterion> builder)
    {
        builder.ToTable("evaluation_criteria", "career_config", table =>
        {
            table.HasCheckConstraint("ck_evaluation_criteria_max_score", "max_score > 0");
            table.HasCheckConstraint("ck_evaluation_criteria_sort_order", "sort_order >= 0");
            table.HasCheckConstraint(
                "ck_evaluation_criteria_scope",
                "scope IN ('Company', 'Academic')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.Scope).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.MaxScore).HasPrecision(5, 2);

        builder.HasIndex(x => new { x.CareerConfigurationId, x.Scope, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_evaluation_criteria_name");

        builder.HasOne<CareerConfiguration>()
            .WithMany()
            .HasForeignKey(x => x.CareerConfigurationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
