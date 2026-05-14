using BarterNode.Application.Interfaces;
using BarterNode.Domain.Entities;
using BarterNode.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BarterNode.Infrastructure.Persistence.Repositories;

/// <summary>
/// User repository implementasyonu.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly BarterNodeDbContext _context;

    public UserRepository(BarterNodeDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByIdentityIdAsync(string identityId, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.IdentityId == identityId, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}
