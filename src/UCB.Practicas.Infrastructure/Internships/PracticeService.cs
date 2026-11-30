using Microsoft.EntityFrameworkCore;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Internships.Application.Abstractions;
using UCB.Practicas.Internships.Application.Contracts;
using UCB.Practicas.Internships.Domain;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Internships;

public sealed class PracticeService(
    AppDbContext db,
    TimeProvider timeProvider) : IPracticeService
{
    public async Task<PagedResult<PracticeDto>> GetPracticesAsync(
        PracticeQuery query,
        PracticeAccessScope scope,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var practices = db.Practices.AsNoTracking();

        if (!scope.IsAdmin)
        {
            var studentId = scope.StudentId;
            var teacherCareerIds = scope.TeacherCareerIds.ToArray();
            var directorCareerIds = scope.DirectorCareerIds.ToArray();
            var tutorUserId = scope.TutorUserId;

            practices = practices.Where(practice =>
                (studentId.HasValue && practice.StudentId == studentId.Value) ||
                teacherCareerIds.Contains(practice.CareerId) ||
                directorCareerIds.Contains(practice.CareerId) ||
                (tutorUserId.HasValue && db.CompanyTutors.Any(tutor =>
                    tutor.Id == practice.CompanyTutorId && tutor.UserId == tutorUserId.Value)));
        }

        if (query.Status is { } status)
        {
            practices = practices.Where(practice => practice.Status == status);
        }

        if (query.CareerId is { } careerId)
        {
            practices = practices.Where(practice => practice.CareerId == careerId);
        }

        if (query.AcademicPeriodId is { } academicPeriodId)
        {
            practices = practices.Where(practice =>
                db.CareerConfigurations.Any(configuration =>
                    configuration.Id == practice.CareerConfigurationId &&
                    configuration.AcademicPeriodId == academicPeriodId));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";

            practices = practices.Where(practice =>
                db.Users.Any(student =>
                    student.Id == practice.StudentId &&
                    (EF.Functions.ILike(student.FirstName, term) ||
                     EF.Functions.ILike(student.LastName, term) ||
                     EF.Functions.ILike(student.Email, term))) ||
                db.Companies.Any(company =>
                    company.Id == practice.CompanyId &&
                    EF.Functions.ILike(company.LegalName, term)));
        }

        var totalItems = await practices.CountAsync(cancellationToken);

        var pageItems = await practices
            .OrderByDescending(practice => practice.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = await MapPracticesAsync(pageItems, cancellationToken);

        return new PagedResult<PracticeDto>(items, page, pageSize, totalItems);
    }

    public async Task<PracticeDto?> GetPracticeAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var practice = await db.Practices
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (practice is null)
        {
            return null;
        }

        var mapped = await MapPracticesAsync([practice], cancellationToken);
        return mapped[0];
    }

    public async Task<Result<PracticeDto>> CreateAsync(
        Guid studentId,
        PracticeCreateRequest request,
        CancellationToken cancellationToken = default)
    {
        var student = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == studentId && candidate.IsActive,
            cancellationToken);

        if (student is null)
        {
            return Result.Failure<PracticeDto>(
                "El estudiante no existe o está inactivo.",
                ResultErrorType.NotFound);
        }

        var enrollment = await db.UserCareers.AnyAsync(
            userCareer => userCareer.UserId == studentId
                && userCareer.CareerId == request.CareerId
                && userCareer.IsActive,
            cancellationToken);

        if (!enrollment)
        {
            return Result.Failure<PracticeDto>(
                "No está inscrito en la carrera seleccionada.",
                ResultErrorType.Forbidden);
        }

        var career = await db.Careers.FirstOrDefaultAsync(
            candidate => candidate.Id == request.CareerId && candidate.IsActive,
            cancellationToken);

        if (career is null)
        {
            return Result.Failure<PracticeDto>(
                "La carrera no existe o está inactiva.",
                ResultErrorType.NotFound);
        }

        var period = await db.AcademicPeriods.FirstOrDefaultAsync(
            candidate => candidate.Id == request.AcademicPeriodId,
            cancellationToken);

        if (period is null)
        {
            return Result.Failure<PracticeDto>(
                "El periodo académico no existe.",
                ResultErrorType.NotFound);
        }

        if (period.Status == AcademicPeriodStatus.Closed)
        {
            return Result.Failure<PracticeDto>(
                "No se puede registrar una práctica en un periodo cerrado.");
        }

        var configuration = await db.CareerConfigurations.FirstOrDefaultAsync(
            candidate => candidate.CareerId == request.CareerId
                && candidate.AcademicPeriodId == request.AcademicPeriodId
                && candidate.Status == ConfigurationStatus.Active,
            cancellationToken);

        if (configuration is null)
        {
            return Result.Failure<PracticeDto>(
                "No hay una configuración vigente para esa carrera y periodo. " +
                "Solicite al docente encargado que la active.",
                ResultErrorType.Conflict);
        }

        var company = await db.Companies.FirstOrDefaultAsync(
            candidate => candidate.Id == request.CompanyId && candidate.IsActive,
            cancellationToken);

        if (company is null)
        {
            return Result.Failure<PracticeDto>(
                "La empresa no existe o está inactiva.",
                ResultErrorType.NotFound);
        }

        if (request.CompanyTutorId is { } tutorId)
        {
            var tutor = await db.CompanyTutors.FirstOrDefaultAsync(
                candidate => candidate.Id == tutorId
                    && candidate.CompanyId == request.CompanyId
                    && candidate.IsActive,
                cancellationToken);

            if (tutor is null)
            {
                return Result.Failure<PracticeDto>(
                    "El tutor seleccionado no pertenece a la empresa.");
            }
        }

        if (request.EndDate <= request.StartDate)
        {
            return Result.Failure<PracticeDto>(
                "La fecha de fin debe ser posterior a la fecha de inicio.");
        }

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        if (request.StartDate < today)
        {
            return Result.Failure<PracticeDto>(
                "La fecha de inicio no puede ser anterior a hoy.");
        }

        var practice = new Practice
        {
            StudentId = studentId,
            CareerId = request.CareerId,
            CompanyId = request.CompanyId,
            CompanyTutorId = request.CompanyTutorId,
            CareerConfigurationId = configuration.Id,
            Status = InternshipStatus.Registered,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RequiredHours = configuration.RequiredHours,
            Modality = request.Modality,
        };

        db.Practices.Add(practice);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetPracticeAsync(practice.Id, cancellationToken))!);
    }

    public async Task<Result<PracticeDto>> AssignTutorAsync(
        Guid id,
        Guid companyTutorId,
        CancellationToken cancellationToken = default)
    {
        var practice = await db.Practices.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (practice is null)
        {
            return Result.Failure<PracticeDto>(
                "La práctica no existe.",
                ResultErrorType.NotFound);
        }

        if (practice.Status is not (InternshipStatus.Registered or InternshipStatus.InProgress))
        {
            return Result.Failure<PracticeDto>(
                "No se puede asignar tutor en el estado actual de la práctica.",
                ResultErrorType.Conflict);
        }

        var tutor = await db.CompanyTutors.FirstOrDefaultAsync(
            candidate => candidate.Id == companyTutorId
                && candidate.CompanyId == practice.CompanyId
                && candidate.IsActive,
            cancellationToken);

        if (tutor is null)
        {
            return Result.Failure<PracticeDto>(
                "El tutor no pertenece a la empresa de la práctica.");
        }

        practice.CompanyTutorId = tutor.Id;
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetPracticeAsync(practice.Id, cancellationToken))!);
    }

    public async Task<Result<PracticeDto>> ApproveAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var practice = await db.Practices.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (practice is null)
        {
            return Result.Failure<PracticeDto>(
                "La práctica no existe.",
                ResultErrorType.NotFound);
        }

        if (practice.Status != InternshipStatus.Registered)
        {
            return Result.Failure<PracticeDto>(
                "Solo se puede aprobar una práctica registrada.",
                ResultErrorType.Conflict);
        }

        practice.Status = InternshipStatus.InProgress;
        practice.CareerTeacherId = teacherId;

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetPracticeAsync(practice.Id, cancellationToken))!);
    }

    public async Task<Result<PracticeDto>> RejectAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var practice = await db.Practices.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (practice is null)
        {
            return Result.Failure<PracticeDto>(
                "La práctica no existe.",
                ResultErrorType.NotFound);
        }

        if (practice.Status != InternshipStatus.Registered)
        {
            return Result.Failure<PracticeDto>(
                "Solo se puede rechazar una práctica registrada.",
                ResultErrorType.Conflict);
        }

        practice.Status = InternshipStatus.Rejected;
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetPracticeAsync(practice.Id, cancellationToken))!);
    }

    private async Task<IReadOnlyList<PracticeDto>> MapPracticesAsync(
        IReadOnlyCollection<Practice> practices,
        CancellationToken cancellationToken)
    {
        if (practices.Count == 0)
        {
            return [];
        }

        var studentIds = practices.Select(practice => practice.StudentId).Distinct().ToArray();
        var careerIds = practices.Select(practice => practice.CareerId).Distinct().ToArray();
        var companyIds = practices.Select(practice => practice.CompanyId).Distinct().ToArray();
        var configurationIds = practices
            .Select(practice => practice.CareerConfigurationId)
            .Distinct()
            .ToArray();

        var tutorLinkIds = practices
            .Where(practice => practice.CompanyTutorId.HasValue)
            .Select(practice => practice.CompanyTutorId!.Value)
            .Distinct()
            .ToArray();

        var teacherIds = practices
            .Where(practice => practice.CareerTeacherId.HasValue)
            .Select(practice => practice.CareerTeacherId!.Value)
            .Distinct()
            .ToArray();

        var students = await db.Users
            .Where(user => studentIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);

        var careers = await db.Careers
            .Where(career => careerIds.Contains(career.Id))
            .ToDictionaryAsync(career => career.Id, career => career.Name, cancellationToken);

        var companies = await db.Companies
            .Where(company => companyIds.Contains(company.Id))
            .ToDictionaryAsync(company => company.Id, company => company.LegalName, cancellationToken);

        var configurations = await db.CareerConfigurations
            .Where(configuration => configurationIds.Contains(configuration.Id))
            .ToDictionaryAsync(configuration => configuration.Id, cancellationToken);

        var periodIds = configurations.Values
            .Select(configuration => configuration.AcademicPeriodId)
            .Distinct()
            .ToArray();

        var periods = await db.AcademicPeriods
            .Where(period => periodIds.Contains(period.Id))
            .ToDictionaryAsync(period => period.Id, cancellationToken);

        var tutorLinks = await db.CompanyTutors
            .Where(tutor => tutorLinkIds.Contains(tutor.Id))
            .ToDictionaryAsync(tutor => tutor.Id, cancellationToken);

        var tutorUserIds = tutorLinks.Values.Select(tutor => tutor.UserId).Distinct().ToArray();

        var tutorUsers = await db.Users
            .Where(user => tutorUserIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);

        var teachers = await db.Users
            .Where(user => teacherIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, cancellationToken);

        return practices
            .Select(practice =>
            {
                students.TryGetValue(practice.StudentId, out var student);
                careers.TryGetValue(practice.CareerId, out var careerName);
                companies.TryGetValue(practice.CompanyId, out var companyName);
                configurations.TryGetValue(practice.CareerConfigurationId, out var configuration);

                AcademicPeriod? period = null;

                if (configuration is not null &&
                    periods.TryGetValue(configuration.AcademicPeriodId, out var foundPeriod))
                {
                    period = foundPeriod;
                }

                CompanyTutor? tutorLink = null;
                User? tutorUser = null;

                if (practice.CompanyTutorId is { } tutorLinkId &&
                    tutorLinks.TryGetValue(tutorLinkId, out var foundTutorLink))
                {
                    tutorLink = foundTutorLink;

                    if (tutorUsers.TryGetValue(tutorLink.UserId, out var foundTutorUser))
                    {
                        tutorUser = foundTutorUser;
                    }
                }

                User? teacher = null;

                if (practice.CareerTeacherId is { } teacherId &&
                    teachers.TryGetValue(teacherId, out var foundTeacher))
                {
                    teacher = foundTeacher;
                }

                return new PracticeDto(
                    practice.Id,
                    practice.StudentId,
                    student is null ? string.Empty : $"{student.FirstName} {student.LastName}".Trim(),
                    student?.Email ?? string.Empty,
                    practice.CareerId,
                    careerName ?? string.Empty,
                    practice.CompanyId,
                    companyName ?? string.Empty,
                    practice.CompanyTutorId,
                    tutorUser is null
                        ? null
                        : $"{tutorUser.FirstName} {tutorUser.LastName}".Trim(),
                    tutorUser?.Id,
                    practice.CareerTeacherId,
                    teacher is null
                        ? null
                        : $"{teacher.FirstName} {teacher.LastName}".Trim(),
                    configuration?.AcademicPeriodId ?? Guid.Empty,
                    period?.Code ?? string.Empty,
                    practice.CareerConfigurationId,
                    configuration?.Version ?? 0,
                    practice.RequiredHours,
                    practice.Status,
                    practice.StartDate,
                    practice.EndDate,
                    practice.Modality,
                    practice.CreatedAt);
            })
            .ToList();
    }
}
