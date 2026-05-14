using BarterNode.Domain.Entities;

namespace BarterNode.Application.Interfaces;

/// <summary>
/// İlan (Advert) veri erişim soyutlaması.
/// Implementasyon Infrastructure katmanında yapılacaktır (Repository Pattern).
/// </summary>
public interface IAdvertRepository
{
    Task<Advert?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Advert>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Advert>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(Advert advert, CancellationToken cancellationToken = default);
    void Update(Advert advert);
    void Delete(Advert advert);
}
