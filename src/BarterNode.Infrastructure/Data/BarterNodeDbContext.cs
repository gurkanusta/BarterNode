using BarterNode.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarterNode.Infrastructure.Data;

/// <summary>
/// BarterNode ana veritabanı bağlamı.
/// PostgreSQL (Npgsql) ile yapılandırılır, tüm entity'ler burada tanımlıdır.
/// Fluent API konfigürasyonları ayrı dosyalarda (IEntityTypeConfiguration) tutulur.
/// </summary>
public class BarterNodeDbContext : DbContext
{
    public BarterNodeDbContext(DbContextOptions<BarterNodeDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Advert> Adverts => Set<Advert>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<TradeRoom> TradeRooms => Set<TradeRoom>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tüm IEntityTypeConfiguration<T> implementasyonlarını otomatik keşfet
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BarterNodeDbContext).Assembly);
    }

    /// <summary>
    /// SaveChanges çağrıldığında audit alanlarını otomatik günceller.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(BaseEntity.UpdatedAt)).CurrentValue = DateTime.UtcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
