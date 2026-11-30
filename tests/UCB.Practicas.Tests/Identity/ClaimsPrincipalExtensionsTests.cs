using System.Security.Claims;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Tests.Identity;

public sealed class ClaimsPrincipalExtensionsTests
{
    private static ClaimsPrincipal CreatePrincipal(params Claim[] claims) =>
        new(new ClaimsIdentity(claims, authenticationType: "test"));

    [Fact]
    public void Admin_CanAccessAnyCareer_EvenWithoutCareerClaims()
    {
        var principal = CreatePrincipal(new Claim(AuthClaimTypes.Role, RoleCodes.Admin));

        Assert.True(principal.IsAdmin());
        Assert.True(principal.CanAccessCareer(Guid.NewGuid()));
    }

    [Fact]
    public void Teacher_OnlyMatchesTheirOwnCareerAndRole()
    {
        var careerId = Guid.NewGuid();
        var otherCareerId = Guid.NewGuid();

        var principal = CreatePrincipal(
            new Claim(AuthClaimTypes.Role, RoleCodes.CareerTeacher),
            new Claim(AuthClaimTypes.CareerRole, $"{RoleCodes.CareerTeacher}:{careerId}"),
            new Claim(AuthClaimTypes.Career, careerId.ToString()));

        Assert.True(principal.HasRoleInCareer(RoleCodes.CareerTeacher, careerId));
        Assert.False(principal.HasRoleInCareer(RoleCodes.CareerTeacher, otherCareerId));
        Assert.False(principal.HasRoleInCareer(RoleCodes.CareerDirector, careerId));

        Assert.True(principal.CanAccessCareer(careerId));
        Assert.False(principal.CanAccessCareer(otherCareerId));
    }

    [Fact]
    public void GetCareerIds_ReturnsDistinctCareers()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();

        var principal = CreatePrincipal(
            new Claim(AuthClaimTypes.Career, first.ToString()),
            new Claim(AuthClaimTypes.Career, first.ToString()),
            new Claim(AuthClaimTypes.Career, second.ToString()),
            new Claim(AuthClaimTypes.Career, "no-es-guid"));

        var careerIds = principal.GetCareerIds();

        Assert.Equal(2, careerIds.Count);
        Assert.Contains(first, careerIds);
        Assert.Contains(second, careerIds);
    }
}
