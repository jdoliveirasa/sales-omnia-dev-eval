namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Classe base para todas as entidades do domínio.
/// Fornece propriedades comuns como Id, CreatedAt, UpdatedAt.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}