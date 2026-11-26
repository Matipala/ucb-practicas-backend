using Microsoft.EntityFrameworkCore;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Documents.Domain;
using UCB.Practicas.Evaluation.Domain;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Monitoring.Domain;
using UCB.Practicas.Shared.Domain;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Persistence;

/// <summary>
/// Contexto único de persistencia del monolito. Cada módulo mapea sus tablas a
/// un schema PostgreSQL propio; las fronteras se respetan por configuración.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<UserCareer> UserCareers => Set<UserCareer>();

    public DbSet<Role> Roles => Set<Role>();

    public DbSet<UserRole> UserRoles => Set<UserRole>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Career> Careers => Set<Career>();

    public DbSet<AcademicPeriod> AcademicPeriods => Set<AcademicPeriod>();

    public DbSet<CareerConfiguration> CareerConfigurations => Set<CareerConfiguration>();

    public DbSet<Requirement> Requirements => Set<Requirement>();

    public DbSet<EvaluationCriterion> EvaluationCriteria => Set<EvaluationCriterion>();

    public DbSet<Company> Companies => Set<Company>();

    public DbSet<CompanyTutor> CompanyTutors => Set<CompanyTutor>();

    public DbSet<Practice> Practices => Set<Practice>();

    public DbSet<Document> Documents => Set<Document>();

    public DbSet<FollowUp> FollowUps => Set<FollowUp>();

    public DbSet<Activity> Activities => Set<Activity>();

    public DbSet<PracticeEvaluation> Evaluations => Set<PracticeEvaluation>();

    public DbSet<EvaluationScore> EvaluationScores => Set<EvaluationScore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        // Todas las entidades usan la columna de sistema xmin como token de
        // concurrencia optimista. El shadow property no existe en el dominio.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(EntityBase).IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType)
                    .Property<uint>("Xmin")
                    .HasColumnName("xmin")
                    .HasColumnType("xid")
                    .IsRowVersion();
            }
        }

        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplyAuditTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ApplyAuditTimestamps()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<EntityBase>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.UpdatedAt = now;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }
}
