using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Identity.Application.Abstractions;

namespace UCB.Practicas.Infrastructure.Auth;

public sealed class JwtTokenService(
    IOptions<JwtOptions> options,
    TimeProvider timeProvider) : ITokenService
{
    private readonly JwtOptions _options = options.Value;

    public AccessToken CreateAccessToken(
        Guid userId,
        string email,
        string fullName,
        IReadOnlyCollection<UserRoleAssignment> roles)
    {
        var now = timeProvider.GetUtcNow();
        var expiresAt = now.AddMinutes(_options.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(AuthClaimTypes.Subject, userId.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(AuthClaimTypes.Email, email),
            new(AuthClaimTypes.Name, fullName),
        };

        foreach (var assignment in roles.Distinct())
        {
            claims.Add(new Claim(AuthClaimTypes.Role, assignment.RoleCode));

            if (assignment.CareerId is { } careerId)
            {
                claims.Add(new Claim(
                    AuthClaimTypes.CareerRole,
                    $"{assignment.RoleCode}:{careerId}"));

                claims.Add(new Claim(AuthClaimTypes.Career, careerId.ToString()));
            }
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Secret));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    }

    public string CreateRefreshToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }

    public string HashRefreshToken(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)))
            .ToLowerInvariant();

    public DateTimeOffset GetRefreshTokenExpiry() =>
        timeProvider.GetUtcNow().AddDays(_options.RefreshTokenDays);
}
