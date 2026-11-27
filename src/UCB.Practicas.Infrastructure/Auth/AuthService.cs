using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using UCB.Practicas.Identity.Application.Abstractions;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Infrastructure.Persistence;
using UCB.Practicas.Users.Domain;

namespace UCB.Practicas.Infrastructure.Auth;

public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    TimeProvider timeProvider,
    ILogger<AuthService> logger) : IAuthService
{
    // Hash de descarte para que un correo inexistente tarde lo mismo que uno válido.
    private static readonly Lazy<string> DummyPasswordHash = new(() =>
        new PasswordHasher<User>().HashPassword(new User(), "dummy-password-not-used"));

    public async Task<AuthOutcome> LoginAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Email == normalizedEmail,
            cancellationToken);

        if (user is null)
        {
            passwordHasher.VerifyHashedPassword(new User(), DummyPasswordHash.Value, password);
            return AuthOutcome.Failure(AuthError.InvalidCredentials);
        }

        if (!user.IsActive)
        {
            return AuthOutcome.Failure(AuthError.InvalidCredentials);
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (verification == PasswordVerificationResult.Failed)
        {
            return AuthOutcome.Failure(AuthError.InvalidCredentials);
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
        }

        user.LastLoginAt = timeProvider.GetUtcNow();

        var assignments = await LoadAssignmentsAsync(user.Id, cancellationToken);
        var (tokens, refreshToken) = IssueTokens(user, assignments);

        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(cancellationToken);

        return AuthOutcome.Success(tokens, BuildUserResponse(user, assignments));
    }

    public async Task<AuthOutcome> RefreshAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = tokenService.HashRefreshToken(refreshToken);

        var stored = await db.RefreshTokens.FirstOrDefaultAsync(
            candidate => candidate.TokenHash == tokenHash,
            cancellationToken);

        if (stored is null)
        {
            return AuthOutcome.Failure(AuthError.InvalidRefreshToken);
        }

        var now = timeProvider.GetUtcNow();

        if (stored.RevokedAt is not null)
        {
            // Reutilización de un token ya rotado: posible robo. Se revocan todas las sesiones.
            var activeSessions = await db.RefreshTokens
                .Where(token => token.UserId == stored.UserId && token.RevokedAt == null)
                .ToListAsync(cancellationToken);

            foreach (var session in activeSessions)
            {
                session.RevokedAt = now;
            }

            await db.SaveChangesAsync(cancellationToken);

            logger.LogWarning(
                "Reutilización de refresh token detectada para el usuario {UserId}. Sesiones revocadas: {Count}.",
                stored.UserId,
                activeSessions.Count);

            return AuthOutcome.Failure(AuthError.InvalidRefreshToken);
        }

        if (stored.ExpiresAt <= now)
        {
            return AuthOutcome.Failure(AuthError.InvalidRefreshToken);
        }

        var user = await db.Users.FirstOrDefaultAsync(
            candidate => candidate.Id == stored.UserId,
            cancellationToken);

        if (user is null || !user.IsActive)
        {
            return AuthOutcome.Failure(AuthError.InvalidRefreshToken);
        }

        var assignments = await LoadAssignmentsAsync(user.Id, cancellationToken);
        var (tokens, replacement) = IssueTokens(user, assignments);

        stored.RevokedAt = now;
        stored.ReplacedById = replacement.Id;

        db.RefreshTokens.Add(replacement);
        await db.SaveChangesAsync(cancellationToken);

        return AuthOutcome.Success(tokens, BuildUserResponse(user, assignments));
    }

    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = tokenService.HashRefreshToken(refreshToken);

        var stored = await db.RefreshTokens.FirstOrDefaultAsync(
            candidate => candidate.TokenHash == tokenHash,
            cancellationToken);

        if (stored is null || stored.RevokedAt is not null)
        {
            return;
        }

        stored.RevokedAt = timeProvider.GetUtcNow();
        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<UserRoleAssignment>> LoadAssignmentsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var rows = await (
                from userRole in db.UserRoles
                join role in db.Roles on userRole.RoleId equals role.Id
                where userRole.UserId == userId && userRole.IsActive && role.IsActive
                select new { role.Code, userRole.CareerId })
            .ToListAsync(cancellationToken);

        return rows
            .Select(row => new UserRoleAssignment(row.Code, row.CareerId))
            .Distinct()
            .ToList();
    }

    private (AuthTokens Tokens, RefreshToken Entity) IssueTokens(
        User user,
        IReadOnlyCollection<UserRoleAssignment> assignments)
    {
        var accessToken = tokenService.CreateAccessToken(
            user.Id,
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim(),
            assignments);

        var refreshTokenValue = tokenService.CreateRefreshToken();
        var refreshTokenExpiresAt = tokenService.GetRefreshTokenExpiry();

        var entity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(refreshTokenValue),
            ExpiresAt = refreshTokenExpiresAt,
        };

        var tokens = new AuthTokens(
            accessToken.Value,
            accessToken.ExpiresAt,
            refreshTokenValue,
            refreshTokenExpiresAt);

        return (tokens, entity);
    }

    private static AuthUserResponse BuildUserResponse(
        User user,
        IReadOnlyCollection<UserRoleAssignment> assignments) =>
        new(
            user.Id,
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim(),
            assignments.Select(assignment => assignment.RoleCode).Distinct().ToList(),
            assignments
                .Where(assignment => assignment.CareerId.HasValue)
                .Select(assignment => new CareerRoleResponse(assignment.RoleCode, assignment.CareerId))
                .ToList());
}
