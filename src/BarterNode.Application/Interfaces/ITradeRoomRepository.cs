using BarterNode.Domain.Entities;

namespace BarterNode.Application.Interfaces;

/// <summary>
/// Pazarlık Odası (TradeRoom) veri erişim soyutlaması.
/// </summary>
public interface ITradeRoomRepository
{
    Task<TradeRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TradeRoom?> GetByOfferIdAsync(Guid offerId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TradeRoom>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(TradeRoom tradeRoom, CancellationToken cancellationToken = default);
    void Update(TradeRoom tradeRoom);
}
