using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Careers.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Careers;

public sealed class AcademicPeriodConfiguration : IEntityTypeConfiguration<AcademicPeriod>
{
    public void Configure(EntityTypeBuilder<AcademicPeriod> builder)
    {
        builder.ToTable("academic_periods", "careers", table =>
            table.HasCheckConstraint("ck_academic_periods_dates", "ends_on > starts_on"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_academic_periods_code");
    }
}
