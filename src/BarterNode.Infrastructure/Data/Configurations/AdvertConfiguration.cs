using BarterNode.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarterNode.Infrastructure.Data.Configurations;

/// <summary>
/// Advert entity için Fluent API konfigürasyonu.
/// Smart Match ve Elasticsearch arama indekslerine uygun yapılandırma.
/// </summary>
public class AdvertConfiguration : IEntityTypeConfiguration<Advert>
{
    public void Configure(EntityTypeBuilder<Advert> builder)
    {
        builder.ToTable("Adverts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.Description)
            .IsRequired()
            .HasMaxLength(4000);

        builder.Property(a => a.EstimatedValue)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(a => a.AssetType)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(a => a.RequestedCashAmount)
            .HasPrecision(18, 2);

        builder.Property(a => a.AcceptedAssetTypes)
            .HasMaxLength(500);

        builder.Property(a => a.ImageUrls)
            .HasMaxLength(2000);

        builder.Property(a => a.Location)
            .HasMaxLength(200);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // ── İlişkiler ──
        builder.HasOne(a => a.User)
            .WithMany(u => u.Adverts)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── İndeksler ──
        builder.HasIndex(a => a.Status);
        builder.HasIndex(a => a.AssetType);
        builder.HasIndex(a => a.UserId);
        builder.HasIndex(a => a.IsOpenForBarter);
        builder.HasIndex(a => new { a.Status, a.AssetType, a.IsOpenForBarter })
            .HasDatabaseName("IX_Adverts_SmartMatch");
    }
}
