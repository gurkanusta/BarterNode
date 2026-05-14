using BarterNode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarterNode.Infrastructure.Data.Configurations;

/// <summary>
/// TradeRoom entity için Fluent API konfigürasyonu.
/// SignalR canlı pazarlık odası — Offer ile 1:1 ilişki.
/// </summary>
public class TradeRoomConfiguration : IEntityTypeConfiguration<TradeRoom>
{
    public void Configure(EntityTypeBuilder<TradeRoom> builder)
    {
        builder.ToTable("TradeRooms");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.RoomName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(t => t.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(t => t.AdminNote)
            .HasMaxLength(1000);

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        // ── İlişkiler ──
        builder.HasOne(t => t.Offer)
            .WithOne()
            .HasForeignKey<TradeRoom>(t => t.OfferId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.InitiatorUser)
            .WithMany()
            .HasForeignKey(t => t.InitiatorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ParticipantUser)
            .WithMany()
            .HasForeignKey(t => t.ParticipantUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── İndeksler ──
        builder.HasIndex(t => t.OfferId).IsUnique();
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.InitiatorUserId);
        builder.HasIndex(t => t.ParticipantUserId);
        builder.HasIndex(t => t.RoomName).IsUnique();
    }
}
