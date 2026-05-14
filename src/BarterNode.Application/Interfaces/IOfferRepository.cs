using BarterNode.Domain.Entities;

namespace BarterNode.Application.Interfaces;

/// <summary>
/// Takas Teklifi (Offer) veri erişim soyutlaması.
/// </summary>
public interface IOfferRepository
{
    Task<Offer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Offer>> GetByAdvertIdAsync(Guid advertId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Offer>> GetBySenderUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Offer>> GetByReceiverUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(Offer offer, CancellationToken cancellationToken = default);
    void Update(Offer offer);
}
