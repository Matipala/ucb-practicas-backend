using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Companies.Domain;

public sealed class Company : EntityBase
{
    public string LegalName { get; set; } = string.Empty;

    public string? TradeName { get; set; }

    /// <summary>NIT.</summary>
    public string TaxId { get; set; } = string.Empty;

    public string? Sector { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? Phone { get; set; }

    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
}
