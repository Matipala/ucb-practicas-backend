namespace UCB.Practicas.Identity.Application.Abstractions;

public enum AuthError
{
    InvalidCredentials,
    InvalidRefreshToken,
}

public sealed record CareerRoleResponse(string Role, Guid? CareerId);

public sealed record AuthUserResponse(
    Guid Id,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<CareerRoleResponse> CareerRoles);

public sealed record AuthTokens(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt);

public sealed record AuthOutcome(AuthTokens? Tokens, AuthUserResponse? User, AuthError? Error)
{
    public bool Succeeded => Tokens is not null && User is not null;

    public static AuthOutcome Success(AuthTokens tokens, AuthUserResponse user) =>
        new(tokens, user, null);

    public static AuthOutcome Failure(AuthError error) =>
        new(null, null, error);
}

public interface IAuthService
{
    Task<AuthOutcome> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<AuthOutcome> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
}
