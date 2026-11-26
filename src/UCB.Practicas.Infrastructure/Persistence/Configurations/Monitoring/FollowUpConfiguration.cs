using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Monitoring.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Monitoring;

public sealed class FollowUpConfiguration : IEntityTypeConfiguration<FollowUp>
{
    public void Configure(EntityTypeBuilder<FollowUp> builder)
    {
        builder.ToTable("follow_ups", "monitoring", table =>
        {
            table.HasCheckConstraint("ck_follow_ups_content", "length(trim(content)) > 0");
            table.HasCheckConstraint(
                "ck_follow_ups_scope",
                "scope IN ('Academic', 'Company')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Scope).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.Content).HasMaxLength(4000).IsRequired();

        builder.HasOne<Practice>()
            .WithMany()
            .HasForeignKey(x => x.PracticeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
