using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Identity.Domain;

/// <summary>Refresh token rotativo; solo se persiste su hash.</summary>
public sealed class RefreshToken : EntityBase
{
    public Guid UserId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public Guid? ReplacedById { get; set; }
}
