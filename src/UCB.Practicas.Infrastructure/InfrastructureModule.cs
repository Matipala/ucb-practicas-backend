using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName))
            .UseSnakeCaseNamingConvention());

        services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

        return services;
    }

    /// <summary>
    /// Aplica migraciones y datos iniciales. Solo se invoca en Development.
    /// En producción las migraciones se ejecutan de forma controlada.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync();
        await DatabaseSeeder.SeedAsync(
            db,
            scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>(),
            scope.ServiceProvider.GetRequiredService<IConfiguration>());
    }
}

internal static class DatabaseSeeder
{
    public static async Task SeedAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        await SeedAcademicPeriodAsync(db, cancellationToken);
        await SeedAdminAsync(db, passwordHasher, configuration, cancellationToken);
    }

    private static async Task SeedAcademicPeriodAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        if (await db.AcademicPeriods.AnyAsync(cancellationToken))
        {
            return;
        }

        db.AcademicPeriods.Add(new AcademicPeriod
        {
            Code = "2027-1",
            Name = "Semestre I - 2027",
            StartsOn = new DateOnly(2027, 2, 1),
            EndsOn = new DateOnly(2027, 6, 30),
            Status = AcademicPeriodStatus.Planned,
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedAdminAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var email = (configuration["Seed:AdminEmail"] ?? "admin@ucb.edu.bo").ToLowerInvariant();
        var password = configuration["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (await db.Users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            return;
        }

        var admin = new User
        {
            Email = email,
            FirstName = "Administrador",
            LastName = "UCB",
            IsActive = true,
        };

        admin.PasswordHash = passwordHasher.HashPassword(admin, password);

        db.Users.Add(admin);
        db.UserRoles.Add(new UserRole
        {
            UserId = admin.Id,
            RoleId = RoleIds.Admin,
            CareerId = null,
            IsActive = true,
            AssignedAt = DateTimeOffset.UtcNow,
        });

        await db.SaveChangesAsync(cancellationToken);
    }
}
