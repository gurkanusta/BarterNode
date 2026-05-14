using BarterNode.Application.Interfaces;
using BarterNode.Domain.Entities;
using BarterNode.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BarterNode.Infrastructure.Persistence.Repositories;

/// <summary>
/// TradeRoom repository implementasyonu.
/// </summary>
public class TradeRoomRepository : ITradeRoomRepository
{
    private readonly BarterNodeDbContext _context;

    public TradeRoomRepository(BarterNodeDbContext context)
    {
        _context = context;
    }

    public async Task<TradeRoom?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.TradeRooms
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<TradeRoom?> GetByOfferIdAsync(Guid offerId, CancellationToken cancellationToken = default)
    {
        return await _context.TradeRooms
            .FirstOrDefaultAsync(t => t.OfferId == offerId, cancellationToken);
    }

    public async Task<IReadOnlyList<TradeRoom>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.TradeRooms
            .Where(t => t.InitiatorUserId == userId || t.ParticipantUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TradeRoom tradeRoom, CancellationToken cancellationToken = default)
    {
        await _context.TradeRooms.AddAsync(tradeRoom, cancellationToken);
    }

    public void Update(TradeRoom tradeRoom)
    {
        _context.TradeRooms.Update(tradeRoom);
    }
}
