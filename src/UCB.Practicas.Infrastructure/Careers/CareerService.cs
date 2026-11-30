using Microsoft.EntityFrameworkCore;
using UCB.Practicas.Careers.Application.Abstractions;
using UCB.Practicas.Careers.Application.Contracts;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Infrastructure.Careers;

public sealed class CareerService(AppDbContext db) : ICareerService
{
    public async Task<PagedResult<CareerDto>> GetCareersAsync(
        CareerQuery query,
        IReadOnlyCollection<Guid>? allowedCareerIds,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        if (allowedCareerIds is { Count: 0 })
        {
            return new PagedResult<CareerDto>([], page, pageSize, 0);
        }

        var careers = db.Careers.AsNoTracking();

        if (allowedCareerIds is not null)
        {
            var allowed = allowedCareerIds.ToArray();
            careers = careers.Where(career => allowed.Contains(career.Id));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            careers = careers.Where(career =>
                EF.Functions.ILike(career.Code, term) ||
                EF.Functions.ILike(career.Name, term));
        }

        if (query.IsActive is { } isActive)
        {
            careers = careers.Where(career => career.IsActive == isActive);
        }

        var totalItems = await careers.CountAsync(cancellationToken);

        var items = await careers
            .OrderBy(career => career.Code)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(career => new CareerDto(
                career.Id,
                career.Code,
                career.Name,
                career.Description,
                career.IsActive))
            .ToListAsync(cancellationToken);

        return new PagedResult<CareerDto>(items, page, pageSize, totalItems);
    }

    public async Task<CareerDto?> GetCareerAsync(
        Guid id,
        IReadOnlyCollection<Guid>? allowedCareerIds,
        CancellationToken cancellationToken = default)
    {
        if (allowedCareerIds is { Count: 0 })
        {
            return null;
        }

        var career = await db.Careers
            .AsNoTracking()
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (career is null)
        {
            return null;
        }

        if (allowedCareerIds is not null && !allowedCareerIds.Contains(career.Id))
        {
            return null;
        }

        return new CareerDto(career.Id, career.Code, career.Name, career.Description, career.IsActive);
    }

    public async Task<Result<CareerDto>> CreateCareerAsync(
        CareerUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var code = NormalizeCode(request.Code);

        var exists = await db.Careers.AnyAsync(
            candidate => candidate.Code == code,
            cancellationToken);

        if (exists)
        {
            return Result.Failure<CareerDto>(
                $"Ya existe una carrera con el código {code}.",
                ResultErrorType.Conflict);
        }

        var career = new Career
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = NullIfWhiteSpace(request.Description),
            IsActive = request.IsActive,
        };

        db.Careers.Add(career);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new CareerDto(
            career.Id,
            career.Code,
            career.Name,
            career.Description,
            career.IsActive));
    }

    public async Task<Result<CareerDto>> UpdateCareerAsync(
        Guid id,
        CareerUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var career = await db.Careers.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (career is null)
        {
            return Result.Failure<CareerDto>("La carrera no existe.", ResultErrorType.NotFound);
        }

        var code = NormalizeCode(request.Code);

        var duplicated = await db.Careers.AnyAsync(
            candidate => candidate.Code == code && candidate.Id != id,
            cancellationToken);

        if (duplicated)
        {
            return Result.Failure<CareerDto>(
                $"Ya existe una carrera con el código {code}.",
                ResultErrorType.Conflict);
        }

        career.Code = code;
        career.Name = request.Name.Trim();
        career.Description = NullIfWhiteSpace(request.Description);
        career.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new CareerDto(
            career.Id,
            career.Code,
            career.Name,
            career.Description,
            career.IsActive));
    }

    public async Task<PagedResult<AcademicPeriodDto>> GetAcademicPeriodsAsync(
        AcademicPeriodQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var periods = db.AcademicPeriods.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            periods = periods.Where(period =>
                EF.Functions.ILike(period.Code, term) ||
                EF.Functions.ILike(period.Name, term));
        }

        var totalItems = await periods.CountAsync(cancellationToken);

        var items = await periods
            .OrderByDescending(period => period.StartsOn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(period => new AcademicPeriodDto(
                period.Id,
                period.Code,
                period.Name,
                period.StartsOn,
                period.EndsOn,
                period.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<AcademicPeriodDto>(items, page, pageSize, totalItems);
    }

    public async Task<Result<AcademicPeriodDto>> CreateAcademicPeriodAsync(
        AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var validation = ValidatePeriod(request);

        if (validation is not null)
        {
            return Result.Failure<AcademicPeriodDto>(validation);
        }

        var code = request.Code.Trim().ToUpperInvariant();

        var exists = await db.AcademicPeriods.AnyAsync(
            candidate => candidate.Code == code,
            cancellationToken);

        if (exists)
        {
            return Result.Failure<AcademicPeriodDto>(
                $"Ya existe un periodo con el código {code}.",
                ResultErrorType.Conflict);
        }

        var period = new AcademicPeriod
        {
            Code = code,
            Name = request.Name.Trim(),
            StartsOn = request.StartsOn,
            EndsOn = request.EndsOn,
            Status = request.Status,
        };

        db.AcademicPeriods.Add(period);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new AcademicPeriodDto(
            period.Id,
            period.Code,
            period.Name,
            period.StartsOn,
            period.EndsOn,
            period.Status));
    }

    public async Task<Result<AcademicPeriodDto>> UpdateAcademicPeriodAsync(
        Guid id,
        AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var period = await db.AcademicPeriods.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (period is null)
        {
            return Result.Failure<AcademicPeriodDto>(
                "El periodo académico no existe.",
                ResultErrorType.NotFound);
        }

        var validation = ValidatePeriod(request);

        if (validation is not null)
        {
            return Result.Failure<AcademicPeriodDto>(validation);
        }

        var code = request.Code.Trim().ToUpperInvariant();

        var duplicated = await db.AcademicPeriods.AnyAsync(
            candidate => candidate.Code == code && candidate.Id != id,
            cancellationToken);

        if (duplicated)
        {
            return Result.Failure<AcademicPeriodDto>(
                $"Ya existe un periodo con el código {code}.",
                ResultErrorType.Conflict);
        }

        period.Code = code;
        period.Name = request.Name.Trim();
        period.StartsOn = request.StartsOn;
        period.EndsOn = request.EndsOn;
        period.Status = request.Status;

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new AcademicPeriodDto(
            period.Id,
            period.Code,
            period.Name,
            period.StartsOn,
            period.EndsOn,
            period.Status));
    }

    private static string NormalizeCode(string code) => code.Trim().ToUpperInvariant();

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? ValidatePeriod(AcademicPeriodUpsertRequest request)
    {
        if (request.EndsOn <= request.StartsOn)
        {
            return "La fecha de fin debe ser posterior a la fecha de inicio.";
        }

        return null;
    }
}
