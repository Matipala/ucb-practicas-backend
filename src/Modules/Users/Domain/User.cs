using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Users.Domain;

public sealed class User : EntityBase
{
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    /// <summary>Cédula de identidad.</summary>
    public string? DocumentNumber { get; set; }

    public string? Phone { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTimeOffset? LastLoginAt { get; set; }
}
