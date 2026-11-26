using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Companies;

public sealed class CompanyTutorConfiguration : IEntityTypeConfiguration<CompanyTutor>
{
    public void Configure(EntityTypeBuilder<CompanyTutor> builder)
    {
        builder.ToTable("company_tutors", "companies");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Position).HasMaxLength(120).IsRequired();

        builder.HasAlternateKey(x => new { x.Id, x.CompanyId })
            .HasName("ak_company_tutors_id_company");

        builder.HasIndex(x => new { x.CompanyId, x.UserId })
            .IsUnique()
            .HasDatabaseName("ux_company_tutors_company_user");

        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
