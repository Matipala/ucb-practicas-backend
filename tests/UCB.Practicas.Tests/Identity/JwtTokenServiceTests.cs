using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Options;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Identity.Application.Abstractions;
using UCB.Practicas.Infrastructure.Auth;

namespace UCB.Practicas.Tests.Identity;

public sealed class JwtTokenServiceTests
{
    private static JwtTokenService CreateService() =>
        new(
            Options.Create(new JwtOptions
            {
                Issuer = "ucb-tests",
                Audience = "ucb-tests-client",
                Secret = new string('s', 64),
                AccessTokenMinutes = 15,
            }),
            TimeProvider.System);

    [Fact]
    public void CreateAccessToken_IncludesIdentityRoleAndCareerClaims()
    {
        var userId = Guid.NewGuid();
        var careerId = Guid.NewGuid();
        var service = CreateService();

        var access = service.CreateAccessToken(
            userId,
            "docente@ucb.edu.bo",
            "Docente Demo",
            [
                new UserRoleAssignment("CAREER_TEACHER", careerId),
                new UserRoleAssignment("CAREER_DIRECTOR", null),
            ]);

        var token = new JwtSecurityTokenHandler().ReadJwtToken(access.Value);

        Assert.Equal(userId.ToString(), token.Claims.Single(c => c.Type == AuthClaimTypes.Subject).Value);
        Assert.Equal("docente@ucb.edu.bo", token.Claims.Single(c => c.Type == AuthClaimTypes.Email).Value);

        Assert.Contains(token.Claims, c => c.Type == AuthClaimTypes.Role && c.Value == "CAREER_TEACHER");
        Assert.Contains(token.Claims, c => c.Type == AuthClaimTypes.Role && c.Value == "CAREER_DIRECTOR");
        Assert.Contains(
            token.Claims,
            c => c.Type == AuthClaimTypes.CareerRole && c.Value == $"CAREER_TEACHER:{careerId}");
        Assert.Contains(token.Claims, c => c.Type == AuthClaimTypes.Career && c.Value == careerId.ToString());

        Assert.DoesNotContain(
            token.Claims,
            c => c.Type == AuthClaimTypes.CareerRole && c.Value.StartsWith("CAREER_DIRECTOR"));
    }

    [Fact]
    public void CreateAccessToken_ExpiresInConfiguredWindow()
    {
        var service = CreateService();

        var access = service.CreateAccessToken(
            Guid.NewGuid(),
            "admin@ucb.edu.bo",
            "Administrador",
            [new UserRoleAssignment("ADMIN", null)]);

        Assert.InRange(
            access.ExpiresAt,
            DateTimeOffset.UtcNow.AddMinutes(14),
            DateTimeOffset.UtcNow.AddMinutes(16));
    }

    [Fact]
    public void RefreshTokens_AreUrlSafeAndHashIsStable()
    {
        var service = CreateService();

        var first = service.CreateRefreshToken();
        var second = service.CreateRefreshToken();

        Assert.NotEqual(first, second);
        Assert.DoesNotContain('+', first);
        Assert.DoesNotContain('/', first);
        Assert.DoesNotContain('=', first);

        var hash = service.HashRefreshToken(first);

        Assert.Equal(hash, service.HashRefreshToken(first));
        Assert.NotEqual(hash, service.HashRefreshToken(second));
        Assert.Equal(64, hash.Length);
        Assert.Equal(hash.ToLowerInvariant(), hash);
    }
}
