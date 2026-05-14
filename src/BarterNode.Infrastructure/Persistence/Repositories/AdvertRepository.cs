using BarterNode.Application.Interfaces;
using BarterNode.Domain.Entities;
using BarterNode.Domain.Enums;
using BarterNode.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BarterNode.Infrastructure.Persistence.Repositories;

/// <summary>
/// Advert repository implementasyonu — EF Core üzerinden PostgreSQL'e erişir.
/// </summary>
public class AdvertRepository : IAdvertRepository
{
    private readonly BarterNodeDbContext _context;

    public AdvertRepository(BarterNodeDbContext context)
    {
        _context = context;
    }

    public async Task<Advert?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Adverts
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Advert>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Adverts
            .Where(a => a.Status == AdvertStatus.Active)
            .OrderByDescending(a => a.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Advert>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Adverts
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Advert advert, CancellationToken cancellationToken = default)
    {
        await _context.Adverts.AddAsync(advert, cancellationToken);
    }

    public void Update(Advert advert)
    {
        _context.Adverts.Update(advert);
    }

    public void Delete(Advert advert)
    {
        _context.Adverts.Remove(advert);
    }
}
