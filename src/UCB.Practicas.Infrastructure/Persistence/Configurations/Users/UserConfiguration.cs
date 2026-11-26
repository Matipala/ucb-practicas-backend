using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Users;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", "users", table =>
            table.HasCheckConstraint("ck_users_email_lowercase", "email = lower(email)"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Email).HasMaxLength(254).IsRequired();
        builder.Property(x => x.PasswordHash).IsRequired();
        builder.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.DocumentNumber).HasMaxLength(20);
        builder.Property(x => x.Phone).HasMaxLength(20);

        builder.HasIndex(x => x.Email).IsUnique().HasDatabaseName("ux_users_email");
        builder.HasIndex(x => x.DocumentNumber)
            .IsUnique()
            .HasFilter("document_number IS NOT NULL")
            .HasDatabaseName("ux_users_document_number");
    }
}
