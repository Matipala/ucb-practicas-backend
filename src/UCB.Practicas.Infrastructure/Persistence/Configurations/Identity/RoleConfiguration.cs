using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Identity.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Identity;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    private static readonly DateTimeOffset SeedTimestamp =
        new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles", "identity");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(40).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(80).IsRequired();

        builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_roles_code");

        builder.HasData(
            new Role
            {
                Id = RoleIds.Admin,
                Code = "ADMIN",
                Name = "Administrador",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
            },
            new Role
            {
                Id = RoleIds.CareerTeacher,
                Code = "CAREER_TEACHER",
                Name = "Docente encargado",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
            },
            new Role
            {
                Id = RoleIds.CareerDirector,
                Code = "CAREER_DIRECTOR",
                Name = "Director de carrera",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
            },
            new Role
            {
                Id = RoleIds.Student,
                Code = "STUDENT",
                Name = "Estudiante",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
            },
            new Role
            {
                Id = RoleIds.CompanyTutor,
                Code = "COMPANY_TUTOR",
                Name = "Tutor empresarial",
                IsActive = true,
                CreatedAt = SeedTimestamp,
                UpdatedAt = SeedTimestamp,
            });
    }
}
