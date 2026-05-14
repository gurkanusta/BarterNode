using BarterNode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarterNode.Infrastructure.Data.Configurations;

/// <summary>
/// Offer entity için Fluent API konfigürasyonu.
/// Sender → Receiver ilişkisi, Escrow sürecine uygun indeksler.
/// </summary>
public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.ToTable("Offers");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.OfferedAssetDescription)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(o => o.OfferedAssetType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(o => o.OfferedAssetValue)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.CashAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(o => o.Message)
            .HasMaxLength(1000);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        // ── İlişkiler ──
        builder.HasOne(o => o.Advert)
            .WithMany(a => a.ReceivedOffers)
            .HasForeignKey(o => o.AdvertId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.SenderUser)
            .WithMany(u => u.SentOffers)
            .HasForeignKey(o => o.SenderUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(o => o.ReceiverUser)
            .WithMany(u => u.ReceivedOffers)
            .HasForeignKey(o => o.ReceiverUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── İndeksler ──
        builder.HasIndex(o => o.AdvertId);
        builder.HasIndex(o => o.SenderUserId);
        builder.HasIndex(o => o.ReceiverUserId);
        builder.HasIndex(o => o.Status);
        builder.HasIndex(o => o.ExpiresAt);
    }
}
