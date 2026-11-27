namespace UCB.Practicas.Identity.Application.Abstractions;

public sealed record UserRoleAssignment(string RoleCode, Guid? CareerId);

public sealed record AccessToken(string Value, DateTimeOffset ExpiresAt);

public interface ITokenService
{
    AccessToken CreateAccessToken(
        Guid userId,
        string email,
        string fullName,
        IReadOnlyCollection<UserRoleAssignment> roles);

    string CreateRefreshToken();

    string HashRefreshToken(string token);

    DateTimeOffset GetRefreshTokenExpiry();
}
