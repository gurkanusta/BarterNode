namespace BarterNode.Domain.Entities;

/// <summary>
/// Tüm entity'lerin türediği temel sınıf.
/// Ortak alanları (Id, audit timestamps) barındırarak DRY prensibini sağlar.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Entity güncellendiğinde çağrılır; UpdatedAt alanını otomatik günceller.
    /// </summary>
    protected void SetUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}
