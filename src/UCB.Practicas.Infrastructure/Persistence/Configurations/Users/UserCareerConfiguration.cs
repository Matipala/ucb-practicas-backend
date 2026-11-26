using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Users;

public sealed class UserCareerConfiguration : IEntityTypeConfiguration<UserCareer>
{
    public void Configure(EntityTypeBuilder<UserCareer> builder)
    {
        builder.ToTable("user_careers", "users");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StudentCode).HasMaxLength(30);

        builder.HasAlternateKey(x => new { x.UserId, x.CareerId })
            .HasName("ak_user_careers_user_career");

        builder.HasIndex(x => new { x.CareerId, x.StudentCode })
            .IsUnique()
            .HasFilter("student_code IS NOT NULL")
            .HasDatabaseName("ux_user_careers_student_code");

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Career>()
            .WithMany()
            .HasForeignKey(x => x.CareerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
