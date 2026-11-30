using System.ComponentModel.DataAnnotations;

namespace UCB.Practicas.Companies.Application.Contracts;

public sealed class CompanyQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public bool? IsActive { get; set; }
}

public sealed class CompanyUpsertRequest
{
    [Required(ErrorMessage = "La razón social es obligatoria.")]
    [MaxLength(200)]
    public string LegalName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? TradeName { get; set; }

    [Required(ErrorMessage = "El NIT es obligatorio.")]
    [MaxLength(20)]
    public string TaxId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Sector { get; set; }

    [MaxLength(250)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress(ErrorMessage = "El correo de contacto no es válido.")]
    [MaxLength(254)]
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record CompanyDto(
    Guid Id,
    string LegalName,
    string? TradeName,
    string TaxId,
    string? Sector,
    string? Address,
    string? City,
    string? Phone,
    string? ContactEmail,
    bool IsActive,
    int TutorCount);

public sealed class CompanyTutorRequest
{
    [Required(ErrorMessage = "El tutor es obligatorio.")]
    public Guid UserId { get; set; }

    [Required(ErrorMessage = "El cargo es obligatorio.")]
    [MaxLength(120)]
    public string Position { get; set; } = string.Empty;
}

public sealed class CompanyTutorUpdateRequest
{
    [Required(ErrorMessage = "El cargo es obligatorio.")]
    [MaxLength(120)]
    public string Position { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

public sealed record CompanyTutorDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string Email,
    string Position,
    bool IsActive);
