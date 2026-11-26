using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Identity;

public sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("user_roles", "identity");
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.UserId, x.RoleId, x.CareerId })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_user_roles_user_role_career");

        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.CareerId);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Role>()
            .WithMany()
            .HasForeignKey(x => x.RoleId)
            .OnDelete(DeleteBehavior.Restrict);

        // Un rol acotado a una carrera exige que el usuario esté vinculado a ella.
        builder.HasOne<UserCareer>()
            .WithMany()
            .HasForeignKey(x => new { x.UserId, x.CareerId })
            .HasPrincipalKey(x => new { x.UserId, x.CareerId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
