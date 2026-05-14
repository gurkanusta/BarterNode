using BarterNode.Application.Interfaces;
using BarterNode.Infrastructure.Data;
using BarterNode.Infrastructure.Persistence.Repositories;

namespace BarterNode.Infrastructure.Persistence;

/// <summary>
/// Unit of Work implementasyonu.
/// Birden fazla repository işlemini tek bir EF Core transaction'ında birleştirir.
/// Tüm SaveChanges çağrıları tek bir veritabanı round-trip'i olarak yürütülür.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly BarterNodeDbContext _context;

    private IAdvertRepository? _adverts;
    private IOfferRepository? _offers;
    private ITradeRoomRepository? _tradeRooms;
    private IUserRepository? _users;

    public UnitOfWork(BarterNodeDbContext context)
    {
        _context = context;
    }

    // Lazy initialization — repository sadece ihtiyaç duyulduğunda oluşturulur
    public IAdvertRepository Adverts =>
        _adverts ??= new AdvertRepository(_context);

    public IOfferRepository Offers =>
        _offers ??= new OfferRepository(_context);

    public ITradeRoomRepository TradeRooms =>
        _tradeRooms ??= new TradeRoomRepository(_context);

    public IUserRepository Users =>
        _users ??= new UserRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}
