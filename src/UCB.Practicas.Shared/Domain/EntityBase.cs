namespace UCB.Practicas.Shared.Domain;

/// <summary>
/// Base de todas las entidades persistentes: identificador UUIDv7 (ordenable por
/// tiempo) y marcas de auditoría.
/// </summary>
public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
