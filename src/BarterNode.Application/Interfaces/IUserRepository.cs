using BarterNode.Domain.Entities;

namespace BarterNode.Application.Interfaces;

/// <summary>
/// Kullanıcı (User) veri erişim soyutlaması.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByIdentityIdAsync(string identityId, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    void Update(User user);
}
