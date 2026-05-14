namespace BarterNode.Application.Interfaces;

/// <summary>
/// Unit of Work deseni. Birden fazla repository işlemini tek bir transaction'da yürütür.
/// Implementasyon Infrastructure katmanında (EF Core DbContext üzerinden) yapılacaktır.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IAdvertRepository Adverts { get; }
    IOfferRepository Offers { get; }
    ITradeRoomRepository TradeRooms { get; }
    IUserRepository Users { get; }

    /// <summary>Tüm değişiklikleri veritabanına kaydeder.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
