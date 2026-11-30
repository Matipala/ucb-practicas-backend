using System.ComponentModel.DataAnnotations;

namespace UCB.Practicas.Users.Application.Contracts;

public sealed class UserQuery
{
    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 20;

    public string? Search { get; set; }

    public bool? IsActive { get; set; }

    public string? RoleCode { get; set; }

    public Guid? CareerId { get; set; }
}

public sealed class UserRoleRequest
{
    [Required(ErrorMessage = "El rol es obligatorio.")]
    [MaxLength(40)]
    public string RoleCode { get; set; } = string.Empty;

    public Guid? CareerId { get; set; }
}

public sealed class UserCareerRequest
{
    [Required]
    public Guid CareerId { get; set; }

    [MaxLength(30)]
    public string? StudentCode { get; set; }
}

public sealed class UserCreateRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? DocumentNumber { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [MaxLength(128)]
    public string Password { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public List<UserRoleRequest> Roles { get; set; } = [];

    public List<UserCareerRequest> Careers { get; set; } = [];
}

public sealed class UserUpdateRequest
{
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [MaxLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? DocumentNumber { get; set; }

    [MaxLength(20)]
    public string? Phone { get; set; }

    [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
    [MaxLength(128)]
    public string? NewPassword { get; set; }

    public bool IsActive { get; set; } = true;

    public List<UserRoleRequest> Roles { get; set; } = [];

    public List<UserCareerRequest> Careers { get; set; } = [];
}

public sealed class ChangePasswordRequest
{
    [Required]
    [MaxLength(128)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [MinLength(8, ErrorMessage = "La nueva contraseña debe tener al menos 8 caracteres.")]
    [MaxLength(128)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed record UserRoleDto(
    Guid Id,
    string RoleCode,
    string RoleName,
    Guid? CareerId,
    string? CareerName);

public sealed record UserCareerDto(
    Guid Id,
    Guid CareerId,
    string CareerName,
    string? StudentCode);

public sealed record UserDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? DocumentNumber,
    string? Phone,
    bool IsActive,
    DateTimeOffset CreatedAt,
    IReadOnlyList<UserRoleDto> Roles,
    IReadOnlyList<UserCareerDto> Careers);

public sealed record RoleDto(Guid Id, string Code, string Name);
