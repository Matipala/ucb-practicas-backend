using Microsoft.EntityFrameworkCore;
using UCB.Practicas.Companies.Application.Abstractions;
using UCB.Practicas.Companies.Application.Contracts;
using UCB.Practicas.Companies.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Infrastructure.Companies;

public sealed class CompanyService(AppDbContext db) : ICompanyService
{
    public async Task<PagedResult<CompanyDto>> GetCompaniesAsync(
        CompanyQuery query,
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var companies = db.Companies.AsNoTracking();

        if (!includeInactive)
        {
            companies = companies.Where(company => company.IsActive);
        }
        else if (query.IsActive is { } isActive)
        {
            companies = companies.Where(company => company.IsActive == isActive);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            companies = companies.Where(company =>
                EF.Functions.ILike(company.LegalName, term) ||
                EF.Functions.ILike(company.TaxId, term) ||
                (company.TradeName != null && EF.Functions.ILike(company.TradeName, term)));
        }

        var totalItems = await companies.CountAsync(cancellationToken);

        var items = await companies
            .OrderBy(company => company.LegalName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(company => new CompanyDto(
                company.Id,
                company.LegalName,
                company.TradeName,
                company.TaxId,
                company.Sector,
                company.Address,
                company.City,
                company.Phone,
                company.ContactEmail,
                company.IsActive,
                db.CompanyTutors.Count(tutor =>
                    tutor.CompanyId == company.Id && tutor.IsActive)))
            .ToListAsync(cancellationToken);

        return new PagedResult<CompanyDto>(items, page, pageSize, totalItems);
    }

    public async Task<CompanyDto?> GetCompanyAsync(
        Guid id,
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        return await db.Companies
            .AsNoTracking()
            .Where(company => company.Id == id && (includeInactive || company.IsActive))
            .Select(company => new CompanyDto(
                company.Id,
                company.LegalName,
                company.TradeName,
                company.TaxId,
                company.Sector,
                company.Address,
                company.City,
                company.Phone,
                company.ContactEmail,
                company.IsActive,
                db.CompanyTutors.Count(tutor =>
                    tutor.CompanyId == company.Id && tutor.IsActive)))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Result<CompanyDto>> CreateCompanyAsync(
        CompanyUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var taxId = NormalizeTaxId(request.TaxId);

        var exists = await db.Companies.AnyAsync(
            company => company.TaxId == taxId,
            cancellationToken);

        if (exists)
        {
            return Result.Failure<CompanyDto>(
                $"Ya existe una empresa con el NIT {taxId}.",
                ResultErrorType.Conflict);
        }

        var company = new Company
        {
            LegalName = request.LegalName.Trim(),
            TradeName = NullIfWhiteSpace(request.TradeName),
            TaxId = taxId,
            Sector = NullIfWhiteSpace(request.Sector),
            Address = NullIfWhiteSpace(request.Address),
            City = NullIfWhiteSpace(request.City),
            Phone = NullIfWhiteSpace(request.Phone),
            ContactEmail = NullIfWhiteSpace(request.ContactEmail)?.ToLowerInvariant(),
            IsActive = request.IsActive,
        };

        db.Companies.Add(company);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetCompanyAsync(company.Id, true, cancellationToken))!);
    }

    public async Task<Result<CompanyDto>> UpdateCompanyAsync(
        Guid id,
        CompanyUpsertRequest request,
        CancellationToken cancellationToken = default)
    {
        var company = await db.Companies.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (company is null)
        {
            return Result.Failure<CompanyDto>("La empresa no existe.", ResultErrorType.NotFound);
        }

        var taxId = NormalizeTaxId(request.TaxId);

        var duplicated = await db.Companies.AnyAsync(
            candidate => candidate.TaxId == taxId && candidate.Id != id,
            cancellationToken);

        if (duplicated)
        {
            return Result.Failure<CompanyDto>(
                $"Ya existe una empresa con el NIT {taxId}.",
                ResultErrorType.Conflict);
        }

        company.LegalName = request.LegalName.Trim();
        company.TradeName = NullIfWhiteSpace(request.TradeName);
        company.TaxId = taxId;
        company.Sector = NullIfWhiteSpace(request.Sector);
        company.Address = NullIfWhiteSpace(request.Address);
        company.City = NullIfWhiteSpace(request.City);
        company.Phone = NullIfWhiteSpace(request.Phone);
        company.ContactEmail = NullIfWhiteSpace(request.ContactEmail)?.ToLowerInvariant();
        company.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetCompanyAsync(company.Id, true, cancellationToken))!);
    }

    public async Task<Result<IReadOnlyList<CompanyTutorDto>>> GetTutorsAsync(
        Guid companyId,
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var companyExists = await db.Companies.AnyAsync(
            company => company.Id == companyId,
            cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<IReadOnlyList<CompanyTutorDto>>(
                "La empresa no existe.",
                ResultErrorType.NotFound);
        }

        var tutors = await (
                from tutor in db.CompanyTutors.AsNoTracking()
                join user in db.Users on tutor.UserId equals user.Id
                where tutor.CompanyId == companyId && (includeInactive || tutor.IsActive)
                orderby user.LastName, user.FirstName
                select new CompanyTutorDto(
                    tutor.Id,
                    user.Id,
                    user.FirstName + " " + user.LastName,
                    user.Email,
                    tutor.Position,
                    tutor.IsActive))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<CompanyTutorDto>>(tutors);
    }

    public async Task<Result<CompanyTutorDto>> UpsertTutorAsync(
        Guid companyId,
        CompanyTutorRequest request,
        CancellationToken cancellationToken = default)
    {
        var companyExists = await db.Companies.AnyAsync(
            company => company.Id == companyId,
            cancellationToken);

        if (!companyExists)
        {
            return Result.Failure<CompanyTutorDto>(
                "La empresa no existe.",
                ResultErrorType.NotFound);
        }

        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == request.UserId && candidate.IsActive,
            cancellationToken);

        if (user is null)
        {
            return Result.Failure<CompanyTutorDto>(
                "El usuario no existe o está inactivo.",
                ResultErrorType.NotFound);
        }

        var hasTutorRole = await db.UserRoles.AnyAsync(
            userRole => userRole.UserId == user.Id
                && userRole.IsActive
                && db.Roles.Any(role =>
                    role.Id == userRole.RoleId && role.Code == RoleCodes.CompanyTutor),
            cancellationToken);

        if (!hasTutorRole)
        {
            return Result.Failure<CompanyTutorDto>(
                "El usuario debe tener el rol Tutor empresarial.");
        }

        var existing = await db.CompanyTutors.FirstOrDefaultAsync(
            tutor => tutor.CompanyId == companyId && tutor.UserId == user.Id,
            cancellationToken);

        if (existing is null)
        {
            existing = new CompanyTutor
            {
                CompanyId = companyId,
                UserId = user.Id,
                Position = request.Position.Trim(),
                IsActive = true,
            };

            db.CompanyTutors.Add(existing);
        }
        else
        {
            existing.Position = request.Position.Trim();
            existing.IsActive = true;
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new CompanyTutorDto(
            existing.Id,
            user.Id,
            $"{user.FirstName} {user.LastName}".Trim(),
            user.Email,
            existing.Position,
            existing.IsActive));
    }

    public async Task<Result<CompanyTutorDto>> UpdateTutorAsync(
        Guid companyId,
        Guid tutorId,
        CompanyTutorUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var tutor = await db.CompanyTutors.FirstOrDefaultAsync(
            candidate => candidate.Id == tutorId && candidate.CompanyId == companyId,
            cancellationToken);

        if (tutor is null)
        {
            return Result.Failure<CompanyTutorDto>(
                "El tutor no existe en esta empresa.",
                ResultErrorType.NotFound);
        }

        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == tutor.UserId,
            cancellationToken);

        tutor.Position = request.Position.Trim();
        tutor.IsActive = request.IsActive;

        await db.SaveChangesAsync(cancellationToken);

        return Result.Success(new CompanyTutorDto(
            tutor.Id,
            tutor.UserId,
            user is null ? string.Empty : $"{user.FirstName} {user.LastName}".Trim(),
            user?.Email ?? string.Empty,
            tutor.Position,
            tutor.IsActive));
    }

    private static string NormalizeTaxId(string taxId) =>
        taxId.Trim().ToUpperInvariant();

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
