using UCB.Practicas.Internships.Application.Contracts;
using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;

namespace UCB.Practicas.Internships.Application.Abstractions;

public interface IPracticeService
{
    Task<PagedResult<PracticeDto>> GetPracticesAsync(
        PracticeQuery query,
        PracticeAccessScope scope,
        CancellationToken cancellationToken = default);

    Task<PracticeDto?> GetPracticeAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<PracticeDto>> CreateAsync(
        Guid studentId,
        PracticeCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<PracticeDto>> AssignTutorAsync(
        Guid id,
        Guid companyTutorId,
        CancellationToken cancellationToken = default);

    Task<Result<PracticeDto>> ApproveAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<Result<PracticeDto>> RejectAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
