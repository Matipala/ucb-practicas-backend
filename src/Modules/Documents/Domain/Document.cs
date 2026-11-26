using UCB.Practicas.Shared.Domain;

namespace UCB.Practicas.Documents.Domain;

public enum DocumentStatus
{
    Pending,
    Approved,
    Rejected,
    Replaced,
}

/// <summary>Versión de un documento presentado contra un requisito de la configuración.</summary>
public sealed class Document : EntityBase
{
    public Guid PracticeId { get; set; }

    public Guid RequirementId { get; set; }

    public Guid CareerConfigurationId { get; set; }

    public int Version { get; set; } = 1;

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoragePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public string Sha256 { get; set; } = string.Empty;

    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

    public string? ReviewNote { get; set; }

    public Guid UploadedById { get; set; }

    public DateTimeOffset UploadedAt { get; set; }

    public Guid? ReviewedById { get; set; }

    public DateTimeOffset? ReviewedAt { get; set; }
}
