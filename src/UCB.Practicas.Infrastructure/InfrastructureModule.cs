using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UCB.Practicas.Careers.Application.Abstractions;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.CareerConfig.Application.Abstractions;
using UCB.Practicas.Companies.Application.Abstractions;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Identity.Application.Abstractions;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Infrastructure.Auth;
using UCB.Practicas.Infrastructure.Careers;
using UCB.Practicas.Infrastructure.CareerConfig;
using UCB.Practicas.Infrastructure.Companies;
using UCB.Practicas.Infrastructure.Internships;
using UCB.Practicas.Internships.Application.Abstractions;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Infrastructure.Users;
using UCB.Practicas.Users.Application.Abstractions;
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
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICareerService, CareerService>();
        services.AddScoped<ICareerConfigurationService, CareerConfigurationService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IPracticeService, PracticeService>();
        services.AddScoped<IUserService, UserService>();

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
        await SeedDemoAsync(db, passwordHasher, configuration, cancellationToken);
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

        if (string.IsNullOrWhiteSpace(password) || await UserExistsAsync(db, email, cancellationToken))
        {
            return;
        }

        var admin = await CreateUserAsync(
            db,
            passwordHasher,
            email,
            "Administrador",
            "UCB",
            password,
            cancellationToken);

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

    private static async Task SeedDemoAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("Seed:DemoData"))
        {
            return;
        }

        var password = configuration["Seed:DemoPassword"];

        if (string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var career = await db.Careers.FirstOrDefaultAsync(
            candidate => candidate.Code == "ING-SIS",
            cancellationToken);

        if (career is null)
        {
            career = new Career
            {
                Code = "ING-SIS",
                Name = "Ingeniería de Sistemas",
                Description = "Carrera de demostración",
                IsActive = true,
            };

            db.Careers.Add(career);
            await db.SaveChangesAsync(cancellationToken);
        }

        var company = await db.Companies.FirstOrDefaultAsync(
            candidate => candidate.TaxId == "1234567",
            cancellationToken);

        if (company is null)
        {
            company = new Company
            {
                LegalName = "Empresa Demo S.R.L.",
                TradeName = "Empresa Demo",
                TaxId = "1234567",
                Sector = "Tecnología",
                City = "Santa Cruz de la Sierra",
                IsActive = true,
            };

            db.Companies.Add(company);
            await db.SaveChangesAsync(cancellationToken);
        }

        var teacher = await EnsureUserAsync(
            db, passwordHasher, "docente@ucb.edu.bo", "Docente", "Demo", password, cancellationToken);
        var director = await EnsureUserAsync(
            db, passwordHasher, "director@ucb.edu.bo", "Director", "Demo", password, cancellationToken);
        var student = await EnsureUserAsync(
            db, passwordHasher, "estudiante@ucb.edu.bo", "Estudiante", "Demo", password, cancellationToken);
        var tutor = await EnsureUserAsync(
            db, passwordHasher, "tutor@empresa-demo.com", "Tutor", "Demo", password, cancellationToken);

        await EnsureUserCareerAsync(db, teacher.Id, career.Id, null, cancellationToken);
        await EnsureUserCareerAsync(db, director.Id, career.Id, null, cancellationToken);
        await EnsureUserCareerAsync(db, student.Id, career.Id, "2021-0001", cancellationToken);

        await EnsureUserRoleAsync(db, teacher.Id, RoleIds.CareerTeacher, career.Id, cancellationToken);
        await EnsureUserRoleAsync(db, director.Id, RoleIds.CareerDirector, career.Id, cancellationToken);
        await EnsureUserRoleAsync(db, student.Id, RoleIds.Student, career.Id, cancellationToken);
        await EnsureUserRoleAsync(db, tutor.Id, RoleIds.CompanyTutor, null, cancellationToken);

        await EnsureCompanyTutorAsync(
            db, company.Id, tutor.Id, "Supervisor de prácticas", cancellationToken);
    }

    private static async Task<User> EnsureUserAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.ToLowerInvariant();

        var existing = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Email == normalizedEmail,
            cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        return await CreateUserAsync(
            db, passwordHasher, normalizedEmail, firstName, lastName, password, cancellationToken);
    }

    private static async Task<User> CreateUserAsync(
        AppDbContext db,
        IPasswordHasher<User> passwordHasher,
        string email,
        string firstName,
        string lastName,
        string password,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            Email = email.ToLowerInvariant(),
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
        };

        user.PasswordHash = passwordHasher.HashPassword(user, password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return user;
    }

    private static async Task EnsureUserCareerAsync(
        AppDbContext db,
        Guid userId,
        Guid careerId,
        string? studentCode,
        CancellationToken cancellationToken)
    {
        var exists = await db.UserCareers.AnyAsync(
            candidate => candidate.UserId == userId && candidate.CareerId == careerId,
            cancellationToken);

        if (exists)
        {
            return;
        }

        db.UserCareers.Add(new UserCareer
        {
            UserId = userId,
            CareerId = careerId,
            StudentCode = studentCode,
            IsActive = true,
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureUserRoleAsync(
        AppDbContext db,
        Guid userId,
        Guid roleId,
        Guid? careerId,
        CancellationToken cancellationToken)
    {
        var exists = await db.UserRoles.AnyAsync(
            candidate => candidate.UserId == userId
                && candidate.RoleId == roleId
                && candidate.CareerId == careerId,
            cancellationToken);

        if (exists)
        {
            return;
        }

        db.UserRoles.Add(new UserRole
        {
            UserId = userId,
            RoleId = roleId,
            CareerId = careerId,
            IsActive = true,
            AssignedAt = DateTimeOffset.UtcNow,
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task EnsureCompanyTutorAsync(
        AppDbContext db,
        Guid companyId,
        Guid userId,
        string position,
        CancellationToken cancellationToken)
    {
        var exists = await db.CompanyTutors.AnyAsync(
            candidate => candidate.CompanyId == companyId && candidate.UserId == userId,
            cancellationToken);

        if (exists)
        {
            return;
        }

        db.CompanyTutors.Add(new CompanyTutor
        {
            CompanyId = companyId,
            UserId = userId,
            Position = position,
            IsActive = true,
        });

        await db.SaveChangesAsync(cancellationToken);
    }

    private static Task<bool> UserExistsAsync(
        AppDbContext db,
        string email,
        CancellationToken cancellationToken) =>
        db.Users.AnyAsync(candidate => candidate.Email == email, cancellationToken);
}
