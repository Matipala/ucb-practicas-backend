using UCB.Practicas.Careers.Application.Contracts;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Careers.Application.Abstractions;

public interface ICareerService
{
    /// <param name="allowedCareerIds">
    /// NULL para el administrador (todas); en otro caso, solo esas carreras.
    /// </param>
    Task<PagedResult<CareerDto>> GetCareersAsync(
        CareerQuery query,
        IReadOnlyCollection<Guid>? allowedCareerIds,
        CancellationToken cancellationToken = default);

    Task<CareerDto?> GetCareerAsync(
        Guid id,
        IReadOnlyCollection<Guid>? allowedCareerIds,
        CancellationToken cancellationToken = default);

    Task<Result<CareerDto>> CreateCareerAsync(
        CareerUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CareerDto>> UpdateCareerAsync(
        Guid id,
        CareerUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<PagedResult<AcademicPeriodDto>> GetAcademicPeriodsAsync(
        AcademicPeriodQuery query,
        CancellationToken cancellationToken = default);

    Task<Result<AcademicPeriodDto>> CreateAcademicPeriodAsync(
        AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<AcademicPeriodDto>> UpdateAcademicPeriodAsync(
        Guid id,
        AcademicPeriodUpsertRequest request,
        CancellationToken cancellationToken = default);
}
