using BarterNode.Domain.Entities;
using BarterNode.Domain.Enums;
using BarterNode.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BarterNode.Infrastructure.Persistence;

/// <summary>
/// Geliştirme/test ortamı için örnek veri ekleyen sınıf.
/// Sistem ilk açıldığında veritabanına test verileri yükler.
/// Production ortamında çalıştırılmamalıdır.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<BarterNodeDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<BarterNodeDbContext>>();

        try
        {
            // Veritabanını oluştur / migrate et
            await context.Database.MigrateAsync();

            // Zaten veri varsa tekrar ekleme
            if (await context.Users.AnyAsync())
            {
                logger.LogInformation("Veritabanında mevcut veri bulundu. Seed atlanıyor.");
                return;
            }

            logger.LogInformation("Örnek veriler ekleniyor...");

            // ══════════════════════════════════════════════
            // 1. KULLANICILAR (2 adet - KYC Verified)
            // ══════════════════════════════════════════════
            var user1 = User.Create(
                firstName: "Ahmet",
                lastName: "Yılmaz",
                email: "ahmet.yilmaz@barternode.com",
                phoneNumber: "+905551234567",
                identityId: "identity-user-001");
            user1.UpdateKycStatus(KycVerificationStatus.Verified);
            user1.EnableTwoFactor();

            var user2 = User.Create(
                firstName: "Elif",
                lastName: "Demir",
                email: "elif.demir@barternode.com",
                phoneNumber: "+905559876543",
                identityId: "identity-user-002");
            user2.UpdateKycStatus(KycVerificationStatus.Verified);
            user2.EnableTwoFactor();

            await context.Users.AddRangeAsync(user1, user2);
            await context.SaveChangesAsync();

            // ══════════════════════════════════════════════
            // 2. İLANLAR (3 adet - Takasa Açık)
            // ══════════════════════════════════════════════

            // İlan 1: Araba (Ahmet'in)
            var advertCar = Advert.Create(
                userId: user1.Id,
                title: "2021 Model Honda Civic - Takas Olur",
                description: "2021 model, 45.000 km, benzinli otomatik Honda Civic. "
                    + "Garaj arabası, boyasız, tramersiz. Gayrimenkul veya altın ile takas yapılabilir.",
                estimatedValue: 1_200_000m,
                assetType: AssetType.Vehicle,
                isOpenForBarter: true,
                location: "İstanbul / Kadıköy",
                acceptedAssetTypes: "RealEstate,Gold");
            advertCar.Publish();

            // İlan 2: Arsa (Ahmet'in)
            var advertLand = Advert.Create(
                userId: user1.Id,
                title: "Bodrum'da 500m² İmarlı Arsa",
                description: "Bodrum Yalıkavak'ta denize 2 km mesafede, konut imarlı 500m² arsa. "
                    + "Araç veya altın ile takasa açıktır.",
                estimatedValue: 5_000_000m,
                assetType: AssetType.RealEstate,
                isOpenForBarter: true,
                location: "Muğla / Bodrum",
                acceptedAssetTypes: "Vehicle,Gold,Silver");
            advertLand.Publish();

            // İlan 3: PS5 (Elif'in)
            var advertPS5 = Advert.Create(
                userId: user2.Id,
                title: "PlayStation 5 + 8 Oyun - Takas",
                description: "PS5 Disk Edition, 2 DualSense kol, 8 orijinal oyun "
                    + "(God of War, Spider-Man 2, Horizon, FF7 Rebirth vb.). "
                    + "Hizmet veya altın ile takas edilebilir.",
                estimatedValue: 35_000m,
                assetType: AssetType.Other,
                isOpenForBarter: true,
                location: "Ankara / Çankaya",
                requestedCashAmount: 5_000m,
                acceptedAssetTypes: "Service,Gold");
            advertPS5.Publish();

            await context.Adverts.AddRangeAsync(advertCar, advertLand, advertPS5);
            await context.SaveChangesAsync();

            // ══════════════════════════════════════════════
            // 3. TAKAS TEKLİFİ (1 adet)
            //    Elif → Ahmet'in arabasına altın teklifi
            // ══════════════════════════════════════════════
            var offer = Offer.Create(
                advertId: advertCar.Id,
                senderUserId: user2.Id,
                receiverUserId: user1.Id,
                offeredAssetDescription: "24 ayar, 300 gram külçe altın. "
                    + "LBMA sertifikalı, banka kasasında muhafaza edilmektedir.",
                offeredAssetType: AssetType.Gold,
                offeredAssetValue: 1_050_000m,
                cashAmount: 100_000m,
                message: "Merhaba, arabanızla ilgileniyorum. 300gr külçe altın + 100.000₺ nakit teklif ediyorum.",
                expiresAt: DateTime.UtcNow.AddDays(7));

            await context.Offers.AddAsync(offer);
            await context.SaveChangesAsync();

            logger.LogInformation(
                "Seed tamamlandı → {UserCount} kullanıcı, {AdvertCount} ilan, {OfferCount} teklif eklendi.",
                2, 3, 1);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed işlemi sırasında hata oluştu.");
            throw;
        }
    }
}
