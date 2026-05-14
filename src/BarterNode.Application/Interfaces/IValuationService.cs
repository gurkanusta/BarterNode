using BarterNode.Domain.Enums;

namespace BarterNode.Application.Interfaces;

/// <summary>
/// Smart Valuator — Dış API'lerden (altın, araç, emlak) anlık fiyat çeken AI değerleme servisi.
/// backend-mimari.md Kural 4: "Dış API'lerden anlık fiyat çeken AI değerleme asistanı"
/// Implementasyon Infrastructure katmanında yapılacaktır.
/// </summary>
public interface IValuationService
{
    /// <summary>
    /// Belirli bir varlık türü için güncel piyasa değerini döner.
    /// </summary>
    /// <param name="assetType">Değerlenecek varlık türü (altın, gümüş, araç, gayrimenkul vb.)</param>
    /// <param name="description">Varlığın açıklaması (ör: "2020 model BMW 320i", "3+1 daire Kadıköy")</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Tahmini piyasa değeri (TL cinsinden)</returns>
    Task<decimal> GetEstimatedValueAsync(
        AssetType assetType,
        string description,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Anlık altın fiyatını gram cinsinden TL olarak döner.
    /// </summary>
    Task<decimal> GetGoldPricePerGramAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Anlık gümüş fiyatını gram cinsinden TL olarak döner.
    /// </summary>
    Task<decimal> GetSilverPricePerGramAsync(CancellationToken cancellationToken = default);
}
