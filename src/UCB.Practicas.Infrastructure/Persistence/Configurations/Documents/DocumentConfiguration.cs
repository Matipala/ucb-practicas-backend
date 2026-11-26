using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Documents.Domain;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Documents;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.ToTable("documents", "documents", table =>
        {
            table.HasCheckConstraint("ck_documents_version", "version > 0");
            table.HasCheckConstraint("ck_documents_size", "size_bytes > 0");
            table.HasCheckConstraint("ck_documents_sha256", "length(sha256) = 64");
            table.HasCheckConstraint(
                "ck_documents_status",
                "status IN ('Pending', 'Approved', 'Rejected', 'Replaced')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OriginalFileName).HasMaxLength(255).IsRequired();
        builder.Property(x => x.StoragePath).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.ReviewNote).HasMaxLength(1000);

        builder.HasIndex(x => new { x.PracticeId, x.RequirementId, x.Version })
            .IsUnique()
            .HasDatabaseName("ux_documents_version");

        builder.HasIndex(x => new { x.PracticeId, x.RequirementId })
            .IsUnique()
            .HasFilter("status <> 'Replaced'")
            .HasDatabaseName("ux_documents_current");

        builder.HasIndex(x => new { x.PracticeId, x.Status })
            .HasDatabaseName("ix_documents_practice_status");

        // El documento debe pertenecer a la práctica y al requisito de la MISMA configuración.
        builder.HasOne<Practice>()
            .WithMany()
            .HasForeignKey(x => new { x.PracticeId, x.CareerConfigurationId })
            .HasPrincipalKey(x => new { x.Id, x.CareerConfigurationId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Requirement>()
            .WithMany()
            .HasForeignKey(x => new { x.RequirementId, x.CareerConfigurationId })
            .HasPrincipalKey(x => new { x.Id, x.CareerConfigurationId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.UploadedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ReviewedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
