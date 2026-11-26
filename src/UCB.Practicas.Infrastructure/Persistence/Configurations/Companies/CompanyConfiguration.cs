using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Companies.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Companies;

public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies", "companies");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.LegalName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.TradeName).HasMaxLength(200);
        builder.Property(x => x.TaxId).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Sector).HasMaxLength(100);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.ContactEmail).HasMaxLength(254);

        builder.HasIndex(x => x.TaxId).IsUnique().HasDatabaseName("ux_companies_tax_id");
    }
}
