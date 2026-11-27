namespace UCB.Practicas.Identity.Application;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "UCB.Practicas";

    public string Audience { get; set; } = "UCB.Practicas.Frontend";

    /// <summary>Clave simétrica de al menos 32 bytes. Se configura con user-secrets o variable de entorno.</summary>
    public string Secret { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 15;

    public int RefreshTokenDays { get; set; } = 7;
}
