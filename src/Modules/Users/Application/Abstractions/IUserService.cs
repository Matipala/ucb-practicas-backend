using UCB.Practicas.Shared.Pagination;
using UCB.Practicas.Shared.Results;
using UCB.Practicas.Users.Application.Contracts;

namespace UCB.Practicas.Users.Application.Abstractions;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetUsersAsync(
        UserQuery query,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Result<UserDto>> CreateUserAsync(
        UserCreateRequest request,
        CancellationToken cancellationToken = default);

    Task<Result<UserDto>> UpdateUserAsync(
        Guid id,
        UserUpdateRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default);

    Task<Result> ChangePasswordAsync(
        Guid userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);
}
