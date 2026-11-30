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
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Internships.Domain;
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
        var period = await EnsureAcademicPeriodAsync(db, cancellationToken);

        await SeedAdminAsync(db, passwordHasher, configuration, cancellationToken);
        await SeedDemoAsync(db, passwordHasher, configuration, period, cancellationToken);
    }

    private static async Task<AcademicPeriod> EnsureAcademicPeriodAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var period = await db.AcademicPeriods.FirstOrDefaultAsync(
            candidate => candidate.Code == "2027-1",
            cancellationToken);

        if (period is not null)
        {
            return period;
        }

        period = new AcademicPeriod
        {
            Code = "2027-1",
            Name = "Semestre I - 2027",
            StartsOn = new DateOnly(2027, 2, 1),
            EndsOn = new DateOnly(2027, 6, 30),
            Status = AcademicPeriodStatus.Planned,
        };

        db.AcademicPeriods.Add(period);
        await db.SaveChangesAsync(cancellationToken);

        return period;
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
        AcademicPeriod period,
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

        var adminEmail = (configuration["Seed:AdminEmail"] ?? "admin@ucb.edu.bo").ToLowerInvariant();
        var admin = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Email == adminEmail,
            cancellationToken);

        if (admin is null)
        {
            return;
        }

        var sis = await EnsureCareerAsync(
            db, "ING-SIS", "Ingeniería de Sistemas", "Carrera de demostración", cancellationToken);
        var civil = await EnsureCareerAsync(
            db, "ING-CIV", "Ingeniería Civil", "Carrera de demostración", cancellationToken);

        var company = await EnsureCompanyAsync(db, cancellationToken);

        var teacher = await EnsureUserAsync(
            db, passwordHasher, "docente@ucb.edu.bo", "Docente", "Demo", password, cancellationToken);
        var director = await EnsureUserAsync(
            db, passwordHasher, "director@ucb.edu.bo", "Director", "Demo", password, cancellationToken);
        var student = await EnsureUserAsync(
            db, passwordHasher, "estudiante@ucb.edu.bo", "Estudiante", "Demo", password, cancellationToken);
        var civilTeacher = await EnsureUserAsync(
            db, passwordHasher, "docente.civ@ucb.edu.bo", "Docente", "Civil", password, cancellationToken);
        var civilStudent = await EnsureUserAsync(
            db, passwordHasher, "estudiante.civ@ucb.edu.bo", "Estudiante", "Civil", password, cancellationToken);
        var tutor = await EnsureUserAsync(
            db, passwordHasher, "tutor@empresa-demo.com", "Tutor", "Demo", password, cancellationToken);

        await EnsureUserCareerAsync(db, teacher.Id, sis.Id, null, cancellationToken);
        await EnsureUserCareerAsync(db, director.Id, sis.Id, null, cancellationToken);
        await EnsureUserCareerAsync(db, student.Id, sis.Id, "2021-0001", cancellationToken);
        await EnsureUserCareerAsync(db, civilTeacher.Id, civil.Id, null, cancellationToken);
        await EnsureUserCareerAsync(db, civilStudent.Id, civil.Id, "2021-0002", cancellationToken);

        await EnsureUserRoleAsync(db, teacher.Id, RoleIds.CareerTeacher, sis.Id, cancellationToken);
        await EnsureUserRoleAsync(db, director.Id, RoleIds.CareerDirector, sis.Id, cancellationToken);
        await EnsureUserRoleAsync(db, student.Id, RoleIds.Student, sis.Id, cancellationToken);
        await EnsureUserRoleAsync(db, civilTeacher.Id, RoleIds.CareerTeacher, civil.Id, cancellationToken);
        await EnsureUserRoleAsync(db, civilStudent.Id, RoleIds.Student, civil.Id, cancellationToken);
        await EnsureUserRoleAsync(db, tutor.Id, RoleIds.CompanyTutor, null, cancellationToken);

        var tutorLink = await EnsureCompanyTutorAsync(
            db, company.Id, tutor.Id, "Supervisor de prácticas", cancellationToken);

        var careerConfiguration = await EnsureActiveConfigurationAsync(
            db, sis, period, admin, cancellationToken);

        await EnsureDemoPracticeAsync(
            db,
            student,
            sis,
            company,
            tutorLink,
            careerConfiguration,
            cancellationToken);
    }

    private static async Task<Career> EnsureCareerAsync(
        AppDbContext db,
        string code,
        string name,
        string description,
        CancellationToken cancellationToken)
    {
        var career = await db.Careers.FirstOrDefaultAsync(
            candidate => candidate.Code == code,
            cancellationToken);

        if (career is not null)
        {
            return career;
        }

        career = new Career
        {
            Code = code,
            Name = name,
            Description = description,
            IsActive = true,
        };

        db.Careers.Add(career);
        await db.SaveChangesAsync(cancellationToken);

        return career;
    }

    private static async Task<Company> EnsureCompanyAsync(
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var company = await db.Companies.FirstOrDefaultAsync(
            candidate => candidate.TaxId == "1234567",
            cancellationToken);

        if (company is not null)
        {
            return company;
        }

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

        return company;
    }

    private static async Task<CareerConfiguration> EnsureActiveConfigurationAsync(
        AppDbContext db,
        Career career,
        AcademicPeriod period,
        User admin,
        CancellationToken cancellationToken)
    {
        var active = await db.CareerConfigurations.FirstOrDefaultAsync(
            candidate => candidate.CareerId == career.Id
                && candidate.AcademicPeriodId == period.Id
                && candidate.Status == ConfigurationStatus.Active,
            cancellationToken);

        if (active is not null)
        {
            return active;
        }

        var nextVersion = (await db.CareerConfigurations
            .Where(candidate => candidate.CareerId == career.Id
                && candidate.AcademicPeriodId == period.Id)
            .MaxAsync(candidate => (int?)candidate.Version, cancellationToken) ?? 0) + 1;

        var configuration = new CareerConfiguration
        {
            CareerId = career.Id,
            AcademicPeriodId = period.Id,
            Version = nextVersion,
            RequiredHours = 480,
            Description = "Configuración de demostración del semestre I-2027",
            Status = ConfigurationStatus.Active,
            CreatedById = admin.Id,
            ActivatedAt = DateTimeOffset.UtcNow,
        };

        db.CareerConfigurations.Add(configuration);

        db.Requirements.AddRange(
            new Requirement
            {
                CareerConfigurationId = configuration.Id,
                Name = "Carta de aceptación",
                Description = "Documento firmado por la empresa receptora",
                RequiresDocument = true,
                IsMandatory = true,
                AllowedFormats = "pdf",
                MaxSizeMb = 5,
                SortOrder = 0,
                IsActive = true,
            },
            new Requirement
            {
                CareerConfigurationId = configuration.Id,
                Name = "Seguro de accidentes",
                Description = "Vigente durante todo el periodo de la práctica",
                RequiresDocument = true,
                IsMandatory = false,
                AllowedFormats = "pdf,jpg,png",
                MaxSizeMb = 3,
                SortOrder = 1,
                IsActive = true,
            },
            new Requirement
            {
                CareerConfigurationId = configuration.Id,
                Name = "Informe de avance",
                RequiresDocument = true,
                IsMandatory = true,
                AllowedFormats = "pdf",
                MaxSizeMb = 10,
                SortOrder = 2,
                IsActive = true,
            });

        db.EvaluationCriteria.AddRange(
            new EvaluationCriterion
            {
                CareerConfigurationId = configuration.Id,
                Name = "Desempeño",
                Description = "Evaluación del tutor empresarial",
                Scope = CriterionScope.Company,
                MaxScore = 40,
                SortOrder = 0,
                IsActive = true,
            },
            new EvaluationCriterion
            {
                CareerConfigurationId = configuration.Id,
                Name = "Informe final",
                Scope = CriterionScope.Academic,
                MaxScore = 60,
                SortOrder = 1,
                IsActive = true,
            });

        await db.SaveChangesAsync(cancellationToken);

        return configuration;
    }

    private static async Task EnsureDemoPracticeAsync(
        AppDbContext db,
        User student,
        Career career,
        Company company,
        CompanyTutor? tutorLink,
        CareerConfiguration configuration,
        CancellationToken cancellationToken)
    {
        var exists = await db.Practices.AnyAsync(
            candidate => candidate.StudentId == student.Id
                && candidate.CareerId == career.Id,
            cancellationToken);

        if (exists)
        {
            return;
        }

        db.Practices.Add(new Practice
        {
            StudentId = student.Id,
            CareerId = career.Id,
            CompanyId = company.Id,
            CompanyTutorId = tutorLink?.Id,
            CareerConfigurationId = configuration.Id,
            Status = InternshipStatus.Registered,
            StartDate = new DateOnly(2027, 3, 1),
            EndDate = new DateOnly(2027, 6, 15),
            RequiredHours = configuration.RequiredHours,
            Modality = Modality.Onsite,
        });

        await db.SaveChangesAsync(cancellationToken);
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

    private static async Task<CompanyTutor?> EnsureCompanyTutorAsync(
        AppDbContext db,
        Guid companyId,
        Guid userId,
        string position,
        CancellationToken cancellationToken)
    {
        var existing = await db.CompanyTutors.FirstOrDefaultAsync(
            candidate => candidate.CompanyId == companyId && candidate.UserId == userId,
            cancellationToken);

        if (existing is not null)
        {
            return existing;
        }

        var tutor = new CompanyTutor
        {
            CompanyId = companyId,
            UserId = userId,
            Position = position,
            IsActive = true,
        };

        db.CompanyTutors.Add(tutor);
        await db.SaveChangesAsync(cancellationToken);

        return tutor;
    }

    private static Task<bool> UserExistsAsync(
        AppDbContext db,
        string email,
        CancellationToken cancellationToken) =>
        db.Users.AnyAsync(candidate => candidate.Email == email, cancellationToken);
}
