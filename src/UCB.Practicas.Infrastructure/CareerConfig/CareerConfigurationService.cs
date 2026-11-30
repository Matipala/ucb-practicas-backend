using Microsoft.EntityFrameworkCore;
using UCB.Practicas.CareerConfig.Application.Abstractions;
using UCB.Practicas.CareerConfig.Application.Contracts;
using UCB.Practicas.CareerConfig.Domain;
using UCB.Practicas.Careers.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Infrastructure.CareerConfig;

public sealed class CareerConfigurationService(
    AppDbContext db,
    TimeProvider timeProvider) : ICareerConfigurationService
{
    public async Task<IReadOnlyList<CareerConfigurationSummaryDto>> GetConfigurationsAsync(
        Guid careerId,
        Guid academicPeriodId,
        CancellationToken cancellationToken = default)
    {
        return await (
                from configuration in db.CareerConfigurations.AsNoTracking()
                join career in db.Careers on configuration.CareerId equals career.Id
                join period in db.AcademicPeriods on configuration.AcademicPeriodId equals period.Id
                where configuration.CareerId == careerId
                    && configuration.AcademicPeriodId == academicPeriodId
                orderby configuration.Version descending
                select new CareerConfigurationSummaryDto(
                    configuration.Id,
                    configuration.CareerId,
                    career.Name,
                    configuration.AcademicPeriodId,
                    period.Code,
                    period.Name,
                    configuration.Version,
                    configuration.RequiredHours,
                    configuration.Status,
                    configuration.CreatedAt,
                    configuration.ActivatedAt,
                    db.Requirements.Count(requirement =>
                        requirement.CareerConfigurationId == configuration.Id && requirement.IsActive),
                    db.EvaluationCriteria.Count(criterion =>
                        criterion.CareerConfigurationId == configuration.Id && criterion.IsActive)))
            .ToListAsync(cancellationToken);
    }

    public async Task<CareerConfigurationDetailDto?> GetConfigurationAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var header = await (
                from configuration in db.CareerConfigurations.AsNoTracking()
                join career in db.Careers on configuration.CareerId equals career.Id
                join period in db.AcademicPeriods on configuration.AcademicPeriodId equals period.Id
                where configuration.Id == id
                select new
                {
                    configuration.Id,
                    configuration.CareerId,
                    CareerName = career.Name,
                    configuration.AcademicPeriodId,
                    PeriodCode = period.Code,
                    PeriodName = period.Name,
                    configuration.Version,
                    configuration.RequiredHours,
                    configuration.Description,
                    configuration.Status,
                    configuration.CreatedAt,
                    configuration.ActivatedAt,
                    configuration.CreatedById,
                })
            .FirstOrDefaultAsync(cancellationToken);

        if (header is null)
        {
            return null;
        }

        var requirements = await db.Requirements
            .AsNoTracking()
            .Where(requirement => requirement.CareerConfigurationId == id)
            .OrderBy(requirement => requirement.SortOrder)
            .Select(requirement => new RequirementDto(
                requirement.Id,
                requirement.Name,
                requirement.Description,
                requirement.RequiresDocument,
                requirement.IsMandatory,
                requirement.AllowedFormats,
                requirement.MaxSizeMb,
                requirement.SortOrder,
                requirement.IsActive))
            .ToListAsync(cancellationToken);

        var criteria = await db.EvaluationCriteria
            .AsNoTracking()
            .Where(criterion => criterion.CareerConfigurationId == id)
            .OrderBy(criterion => criterion.SortOrder)
            .Select(criterion => new EvaluationCriterionDto(
                criterion.Id,
                criterion.Name,
                criterion.Description,
                criterion.Scope,
                criterion.MaxScore,
                criterion.SortOrder,
                criterion.IsActive))
            .ToListAsync(cancellationToken);

        return new CareerConfigurationDetailDto(
            header.Id,
            header.CareerId,
            header.CareerName,
            header.AcademicPeriodId,
            header.PeriodCode,
            header.PeriodName,
            header.Version,
            header.RequiredHours,
            header.Description,
            header.Status,
            header.CreatedAt,
            header.ActivatedAt,
            header.CreatedById,
            requirements,
            criteria);
    }

    public async Task<Result<CareerConfigurationDetailDto>> CreateAsync(
        CareerConfigurationRequest request,
        Guid createdById,
        CancellationToken cancellationToken = default)
    {
        var career = await db.Careers.FirstOrDefaultAsync(
            candidate => candidate.Id == request.CareerId && candidate.IsActive,
            cancellationToken);

        if (career is null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "La carrera no existe o está inactiva.",
                ResultErrorType.NotFound);
        }

        var period = await db.AcademicPeriods.FirstOrDefaultAsync(
            candidate => candidate.Id == request.AcademicPeriodId,
            cancellationToken);

        if (period is null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "El periodo académico no existe.",
                ResultErrorType.NotFound);
        }

        if (period.Status == AcademicPeriodStatus.Closed)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "No se puede configurar un periodo cerrado.");
        }

        var draftExists = await db.CareerConfigurations.AnyAsync(
            candidate => candidate.CareerId == request.CareerId
                && candidate.AcademicPeriodId == request.AcademicPeriodId
                && candidate.Status == ConfigurationStatus.Draft,
            cancellationToken);

        if (draftExists)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "Ya existe un borrador para esta carrera y periodo. Edítelo o actívelo antes de crear otro.",
                ResultErrorType.Conflict);
        }

        var validation = ValidateChildren(
            request.Requirements,
            request.EvaluationCriteria);

        if (validation is not null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(validation);
        }

        var nextVersion = (await db.CareerConfigurations
            .Where(candidate => candidate.CareerId == request.CareerId
                && candidate.AcademicPeriodId == request.AcademicPeriodId)
            .MaxAsync(candidate => (int?)candidate.Version, cancellationToken) ?? 0) + 1;

        var configuration = new CareerConfiguration
        {
            CareerId = request.CareerId,
            AcademicPeriodId = request.AcademicPeriodId,
            Version = nextVersion,
            RequiredHours = request.RequiredHours,
            Description = NullIfWhiteSpace(request.Description),
            Status = ConfigurationStatus.Draft,
            CreatedById = createdById,
        };

        var (requirements, criteria) = BuildChildren(
            configuration.Id,
            request.Requirements,
            request.EvaluationCriteria);

        db.CareerConfigurations.Add(configuration);
        db.Requirements.AddRange(requirements);
        db.EvaluationCriteria.AddRange(criteria);
        await db.SaveChangesAsync(cancellationToken);

        return Result.Success((await GetConfigurationAsync(configuration.Id, cancellationToken))!);
    }

    public async Task<Result<CareerConfigurationDetailDto>> UpdateAsync(
        Guid id,
        CareerConfigurationUpdateRequest request,
        CancellationToken cancellationToken = default)
    {
        var configuration = await db.CareerConfigurations.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (configuration is null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "La configuración no existe.",
                ResultErrorType.NotFound);
        }

        if (configuration.Status != ConfigurationStatus.Draft)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "Solo se puede editar una configuración en borrador. Cree una nueva versión.",
                ResultErrorType.Conflict);
        }

        var validation = ValidateChildren(
            request.Requirements,
            request.EvaluationCriteria);

        if (validation is not null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(validation);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var existingRequirements = await db.Requirements
            .Where(requirement => requirement.CareerConfigurationId == id)
            .ToListAsync(cancellationToken);

        var existingCriteria = await db.EvaluationCriteria
            .Where(criterion => criterion.CareerConfigurationId == id)
            .ToListAsync(cancellationToken);

        db.Requirements.RemoveRange(existingRequirements);
        db.EvaluationCriteria.RemoveRange(existingCriteria);
        await db.SaveChangesAsync(cancellationToken);

        configuration.RequiredHours = request.RequiredHours;
        configuration.Description = NullIfWhiteSpace(request.Description);

        var (requirements, criteria) = BuildChildren(
            configuration.Id,
            request.Requirements,
            request.EvaluationCriteria);

        db.Requirements.AddRange(requirements);
        db.EvaluationCriteria.AddRange(criteria);
        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Result.Success((await GetConfigurationAsync(configuration.Id, cancellationToken))!);
    }

    public async Task<Result<CareerConfigurationDetailDto>> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var configuration = await db.CareerConfigurations.FirstOrDefaultAsync(
            candidate => candidate.Id == id,
            cancellationToken);

        if (configuration is null)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "La configuración no existe.",
                ResultErrorType.NotFound);
        }

        if (configuration.Status != ConfigurationStatus.Draft)
        {
            return Result.Failure<CareerConfigurationDetailDto>(
                "Solo se puede activar un borrador.",
                ResultErrorType.Conflict);
        }

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var currentActive = await db.CareerConfigurations
            .Where(candidate => candidate.CareerId == configuration.CareerId
                && candidate.AcademicPeriodId == configuration.AcademicPeriodId
                && candidate.Status == ConfigurationStatus.Active)
            .ToListAsync(cancellationToken);

        foreach (var active in currentActive)
        {
            active.Status = ConfigurationStatus.Archived;
        }

        // Primero se libera el índice único de "vigente" y luego se activa la nueva versión.
        await db.SaveChangesAsync(cancellationToken);

        configuration.Status = ConfigurationStatus.Active;
        configuration.ActivatedAt = timeProvider.GetUtcNow();
        await db.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return Result.Success((await GetConfigurationAsync(configuration.Id, cancellationToken))!);
    }

    private static (List<Requirement> Requirements, List<EvaluationCriterion> Criteria) BuildChildren(
        Guid configurationId,
        List<RequirementRequest> requirements,
        List<EvaluationCriterionRequest> criteria)
    {
        var requirementEntities = requirements
            .Select((requirement, index) => new Requirement
            {
                CareerConfigurationId = configurationId,
                Name = requirement.Name.Trim(),
                Description = NullIfWhiteSpace(requirement.Description),
                RequiresDocument = requirement.RequiresDocument,
                IsMandatory = requirement.IsMandatory,
                AllowedFormats = requirement.RequiresDocument
                    ? NullIfWhiteSpace(requirement.AllowedFormats)
                    : null,
                MaxSizeMb = requirement.RequiresDocument ? requirement.MaxSizeMb : null,
                SortOrder = index,
                IsActive = true,
            })
            .ToList();

        var criterionEntities = criteria
            .Select((criterion, index) => new EvaluationCriterion
            {
                CareerConfigurationId = configurationId,
                Name = criterion.Name.Trim(),
                Description = NullIfWhiteSpace(criterion.Description),
                Scope = criterion.Scope,
                MaxScore = criterion.MaxScore,
                SortOrder = index,
                IsActive = true,
            })
            .ToList();

        return (requirementEntities, criterionEntities);
    }

    private static string? ValidateChildren(
        List<RequirementRequest> requirements,
        List<EvaluationCriterionRequest> criteria)
    {
        if (requirements.Any(requirement => string.IsNullOrWhiteSpace(requirement.Name)))
        {
            return "Todos los requisitos deben tener nombre.";
        }

        var duplicatedRequirement = requirements
            .GroupBy(requirement => requirement.Name.Trim(), StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicatedRequirement is not null)
        {
            return $"El requisito \"{duplicatedRequirement.Key}\" está repetido.";
        }

        if (requirements.Any(requirement =>
                requirement.RequiresDocument &&
                requirement.MaxSizeMb is <= 0))
        {
            return "El tamaño máximo de un documento debe ser mayor a cero.";
        }

        if (criteria.Any(criterion => string.IsNullOrWhiteSpace(criterion.Name)))
        {
            return "Todos los criterios de evaluación deben tener nombre.";
        }

        var duplicatedCriterion = criteria
            .GroupBy(
                criterion => $"{criterion.Scope}:{criterion.Name.Trim()}",
                StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicatedCriterion is not null)
        {
            return "Hay criterios de evaluación repetidos para el mismo ámbito.";
        }

        return null;
    }

    private static string? NullIfWhiteSpace(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
