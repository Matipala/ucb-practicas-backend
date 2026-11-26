using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.CareerConfig.Domain;

/// <summary>Requisito configurable por carrera. Puede exigir la carga de un documento.</summary>
public sealed class Requirement : EntityBase
{
    public Guid CareerConfigurationId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool RequiresDocument { get; set; }

    public bool IsMandatory { get; set; } = true;

    /// <summary>Formatos permitidos, por ejemplo "pdf,jpg,png".</summary>
    public string? AllowedFormats { get; set; }

    public int? MaxSizeMb { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
