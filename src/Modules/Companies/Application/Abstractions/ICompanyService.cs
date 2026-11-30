using UCB.Practicas.Companies.Application.Contracts;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Companies.Application.Abstractions;

public interface ICompanyService
{
    Task<PagedResult<CompanyDto>> GetCompaniesAsync(
        CompanyQuery query,
        bool includeInactive,
        CancellationToken cancellationToken = default);

    Task<CompanyDto?> GetCompanyAsync(
        Guid id,
        bool includeInactive,
        CancellationToken cancellationToken = default);

    Task<Result<CompanyDto>> CreateCompanyAsync(
        CompanyUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CompanyDto>> UpdateCompanyAsync(
        Guid id,
        CompanyUpsertRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<CompanyTutorDto>>> GetTutorsAsync(
        Guid companyId,
        bool includeInactive,
        CancellationToken cancellationToken = default);

    Task<Result<CompanyTutorDto>> UpsertTutorAsync(
        Guid companyId,
        CompanyTutorRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<CompanyTutorDto>> UpdateTutorAsync(
        Guid companyId,
        Guid tutorId,
        CompanyTutorUpdateRequest request,
        CancellationToken cancellationToken = default);
}
