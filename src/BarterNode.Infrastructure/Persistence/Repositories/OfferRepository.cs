using BarterNode.Application.Interfaces;
using BarterNode.Domain.Entities;
using BarterNode.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BarterNode.Infrastructure.Persistence.Repositories;

/// <summary>
/// Offer repository implementasyonu.
/// </summary>
public class OfferRepository : IOfferRepository
{
    private readonly BarterNodeDbContext _context;

    public OfferRepository(BarterNodeDbContext context)
    {
        _context = context;
    }

    public async Task<Offer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Offers
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Offer>> GetByAdvertIdAsync(Guid advertId, CancellationToken cancellationToken = default)
    {
        return await _context.Offers
            .Where(o => o.AdvertId == advertId)
            .OrderByDescending(o => o.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Offer>> GetBySenderUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Offers
            .Where(o => o.SenderUserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Offer>> GetByReceiverUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Offers
            .Where(o => o.ReceiverUserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Offer offer, CancellationToken cancellationToken = default)
    {
        await _context.Offers.AddAsync(offer, cancellationToken);
    }

    public void Update(Offer offer)
    {
        _context.Offers.Update(offer);
    }
}
