using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Monitoring.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence.Configurations.Monitoring;

public sealed class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.ToTable("activities", "monitoring", table =>
        {
            table.HasCheckConstraint("ck_activities_hours", "hours > 0 AND hours <= 24");
            table.HasCheckConstraint("ck_activities_description", "length(trim(description)) > 0");
            table.HasCheckConstraint(
                "ck_activities_status",
                "status IN ('Recorded', 'Approved', 'Rejected')");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Hours).HasPrecision(5, 2);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.ReviewNote).HasMaxLength(1000);

        builder.HasIndex(x => new { x.PracticeId, x.ActivityDate })
            .HasDatabaseName("ix_activities_practice_date");

        builder.HasOne<Practice>()
            .WithMany()
            .HasForeignKey(x => x.PracticeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.ApprovedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
