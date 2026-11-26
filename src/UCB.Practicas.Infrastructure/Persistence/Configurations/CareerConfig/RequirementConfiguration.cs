using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.CareerConfig.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.CareerConfig;

public sealed class RequirementConfiguration : IEntityTypeConfiguration<Requirement>
{
    public void Configure(EntityTypeBuilder<Requirement> builder)
    {
        builder.ToTable("requirements", "career_config", table =>
        {
            table.HasCheckConstraint(
                "ck_requirements_max_size",
                "max_size_mb IS NULL OR max_size_mb > 0");
            table.HasCheckConstraint("ck_requirements_sort_order", "sort_order >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.AllowedFormats).HasMaxLength(100);

        builder.HasAlternateKey(x => new { x.Id, x.CareerConfigurationId })
            .HasName("ak_requirements_id_configuration");

        builder.HasIndex(x => new { x.CareerConfigurationId, x.Name })
            .IsUnique()
            .HasDatabaseName("ux_requirements_name");

        builder.HasOne<CareerConfiguration>()
            .WithMany()
            .HasForeignKey(x => x.CareerConfigurationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
