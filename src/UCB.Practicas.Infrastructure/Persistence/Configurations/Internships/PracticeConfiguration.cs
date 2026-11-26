using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Internships;

public sealed class PracticeConfiguration : IEntityTypeConfiguration<Practice>
{
    public void Configure(EntityTypeBuilder<Practice> builder)
    {
        builder.ToTable("practices", "internships", table =>
        {
            table.HasCheckConstraint("ck_practices_dates", "end_date > start_date");
            table.HasCheckConstraint(
                "ck_practices_actual_dates",
                "actual_end_date IS NULL OR actual_start_date IS NULL OR actual_end_date >= actual_start_date");
            table.HasCheckConstraint("ck_practices_required_hours", "required_hours > 0");
            table.HasCheckConstraint(
                "ck_practices_status",
                "status IN ('Registered', 'InProgress', 'Finished', 'Approved', 'Rejected', 'Cancelled')");
            table.HasCheckConstraint(
                "ck_practices_modality",
                "modality IN ('Onsite', 'Remote', 'Hybrid')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Modality).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasAlternateKey(x => new { x.Id, x.CareerConfigurationId })
            .HasName("ak_practices_id_configuration");

        builder.HasIndex(x => new { x.CareerId, x.Status })
            .HasDatabaseName("ix_practices_career_status");
        builder.HasIndex(x => new { x.StudentId, x.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("ix_practices_student_created");
        builder.HasIndex(x => x.CompanyTutorId)
            .HasDatabaseName("ix_practices_company_tutor");

        builder.HasOne<Career>()
            .WithMany()
            .HasForeignKey(x => x.CareerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        // El estudiante debe estar inscrito en la carrera de la práctica.
        builder.HasOne<UserCareer>()
            .WithMany()
            .HasForeignKey(x => new { x.StudentId, x.CareerId })
            .HasPrincipalKey(x => new { x.UserId, x.CareerId })
            .OnDelete(DeleteBehavior.Restrict);

        // El docente asignado debe pertenecer a la carrera.
        builder.HasOne<UserCareer>()
            .WithMany()
            .HasForeignKey(x => new { x.CareerTeacherId, x.CareerId })
            .HasPrincipalKey(x => new { x.UserId, x.CareerId })
            .OnDelete(DeleteBehavior.Restrict);

        // El tutor debe pertenecer a la empresa de la práctica.
        builder.HasOne<CompanyTutor>()
            .WithMany()
            .HasForeignKey(x => new { x.CompanyTutorId, x.CompanyId })
            .HasPrincipalKey(x => new { x.Id, x.CompanyId })
            .OnDelete(DeleteBehavior.Restrict);

        // La configuración debe ser de la carrera de la práctica.
        builder.HasOne<CareerConfiguration>()
            .WithMany()
            .HasForeignKey(x => new { x.CareerConfigurationId, x.CareerId })
            .HasPrincipalKey(x => new { x.Id, x.CareerId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
