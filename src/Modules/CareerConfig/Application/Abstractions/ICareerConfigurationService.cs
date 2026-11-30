using UCB.Practicas.CareerConfig.Application.Contracts;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.CareerConfig.Application.Abstractions;

public interface ICareerConfigurationService
{
    Task<IReadOnlyList<CareerConfigurationSummaryDto>> GetConfigurationsAsync(
        Guid careerId,
        Guid academicPeriodId,
        CancellationToken cancellationToken = default);

    Task<CareerConfigurationDetailDto?> GetConfigurationAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Result<CareerConfigurationDetailDto>> CreateAsync(
        CareerConfigurationRequest request,
        Guid createdById,
        CancellationToken cancellationToken = default);

    Task<Result<CareerConfigurationDetailDto>> UpdateAsync(
        Guid id,
        CareerConfigurationUpdateRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CareerConfigurationDetailDto>> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
