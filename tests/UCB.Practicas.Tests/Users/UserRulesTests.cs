using UCB.Practicas.Shared.Security;
using UCB.Practicas.Users.Application;

namespace UCB.Practicas.Tests.Users;

public sealed class UserRulesTests
{
    [Theory]
    [InlineData(RoleCodes.Admin)]
    [InlineData(RoleCodes.CareerTeacher)]
    [InlineData(RoleCodes.CareerDirector)]
    [InlineData(RoleCodes.Student)]
    public void InstitutionalRoles_RequireInstitutionalEmail(string roleCode)
    {
        Assert.True(UserRules.RequiresInstitutionalEmail([roleCode]));
        Assert.True(UserRules.IsInstitutionalEmail("docente@ucb.edu.bo"));
        Assert.False(UserRules.IsInstitutionalEmail("docente@gmail.com"));
    }

    [Fact]
    public void CompanyTutorOnly_MayUseExternalEmail()
    {
        Assert.False(UserRules.RequiresInstitutionalEmail([RoleCodes.CompanyTutor]));
        Assert.True(UserRules.RequiresInstitutionalEmail([RoleCodes.CompanyTutor, RoleCodes.Student]));
    }

    [Fact]
    public void InstitutionalEmail_IsCaseInsensitive()
    {
        Assert.True(UserRules.IsInstitutionalEmail("ESTUDIANTE@UCB.EDU.BO"));
        Assert.True(UserRules.IsInstitutionalEmail("  estudiante@ucb.edu.bo  "));
    }

    [Fact]
    public void CareerScopedRoles_RequireCareer()
    {
        var careerId = Guid.NewGuid();

        Assert.NotNull(UserRules.ValidateRoleScope(RoleCodes.CareerTeacher, null));
        Assert.Null(UserRules.ValidateRoleScope(RoleCodes.CareerTeacher, careerId));
        Assert.Null(UserRules.ValidateRoleScope(RoleCodes.Student, careerId));
        Assert.NotNull(UserRules.ValidateRoleScope(RoleCodes.Student, null));
    }

    [Fact]
    public void GlobalRoles_RejectCareer()
    {
        var careerId = Guid.NewGuid();

        Assert.Null(UserRules.ValidateRoleScope(RoleCodes.Admin, null));
        Assert.NotNull(UserRules.ValidateRoleScope(RoleCodes.Admin, careerId));
        Assert.Null(UserRules.ValidateRoleScope(RoleCodes.CompanyTutor, null));
        Assert.NotNull(UserRules.ValidateRoleScope(RoleCodes.CompanyTutor, careerId));
    }
}
