using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using UCB.Practicas.Identity.Application;
using UCB.Practicas.Identity.Domain;
using UCB.Practicas.Shared.Security;

namespace UCB.Practicas.Identity;

/// <summary>
/// Punto de composición del módulo Identity: autenticación JWT, políticas por
/// rol y utilidades de alcance por carrera.
/// </summary>
public static class IdentityModule
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>() ?? new JwtOptions();

        if (string.IsNullOrWhiteSpace(jwtOptions.Secret) ||
            Encoding.UTF8.GetByteCount(jwtOptions.Secret) < 32)
        {
            throw new InvalidOperationException(
                "Falta configurar Jwt:Secret con al menos 32 bytes. " +
                "Use 'dotnet user-secrets set \"Jwt:Secret\" \"<clave>\"' o la variable Jwt__Secret.");
        }

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    RoleClaimType = AuthClaimTypes.Role,
                    NameClaimType = AuthClaimTypes.Name,
                };
            });

        services.AddAuthorization(options =>
        {
            // Por defecto todo exige autenticación; lo público se marca con [AllowAnonymous].
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            options.AddPolicy(AuthPolicies.AdminOnly, policy =>
                policy.RequireRole(RoleCodes.Admin));

            options.AddPolicy(AuthPolicies.CareerStaff, policy =>
                policy.RequireRole(RoleCodes.CareerTeacher, RoleCodes.CareerDirector));

            options.AddPolicy(AuthPolicies.TeacherOnly, policy =>
                policy.RequireRole(RoleCodes.CareerTeacher));

            options.AddPolicy(AuthPolicies.DirectorOnly, policy =>
                policy.RequireRole(RoleCodes.CareerDirector));

            options.AddPolicy(AuthPolicies.StudentOnly, policy =>
                policy.RequireRole(RoleCodes.Student));

            options.AddPolicy(AuthPolicies.TutorOnly, policy =>
                policy.RequireRole(RoleCodes.CompanyTutor));
        });

        return services;
    }
}
