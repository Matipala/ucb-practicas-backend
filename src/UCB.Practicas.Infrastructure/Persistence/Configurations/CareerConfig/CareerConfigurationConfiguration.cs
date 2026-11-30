using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.CareerConfig;

public sealed class CareerConfigurationConfiguration : IEntityTypeConfiguration<CareerConfiguration>
{
    public void Configure(EntityTypeBuilder<CareerConfiguration> builder)
    {
        builder.ToTable("career_configurations", "career_config", table =>
        {
            table.HasCheckConstraint("ck_career_configurations_version", "version > 0");
            table.HasCheckConstraint("ck_career_configurations_hours", "required_hours > 0");
            table.HasCheckConstraint(
                "ck_career_configurations_status",
                "status IN ('Draft', 'Active', 'Archived')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasAlternateKey(x => new { x.Id, x.CareerId })
            .HasName("ak_career_configurations_id_career");

        builder.HasIndex(x => new { x.CareerId, x.AcademicPeriodId, x.Version })
            .IsUnique()
            .HasDatabaseName("ux_career_configurations_version");

        builder.HasIndex(x => new { x.CareerId, x.AcademicPeriodId })
            .IsUnique()
            .HasFilter("status = 'Active'")
            .HasDatabaseName("ux_career_configurations_active");

        builder.HasIndex(x => new { x.CareerId, x.AcademicPeriodId })
            .IsUnique()
            .HasFilter("status = 'Draft'")
            .HasDatabaseName("ux_career_configurations_draft");

        builder.HasOne<Career>()
            .WithMany()
            .HasForeignKey(x => x.CareerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<AcademicPeriod>()
            .WithMany()
            .HasForeignKey(x => x.AcademicPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
