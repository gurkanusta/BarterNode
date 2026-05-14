namespace BarterNode.Domain.Enums;

/// <summary>
/// Takas teklifinin mevcut durumunu temsil eder.
/// </summary>
public enum OfferStatus
{
    /// <summary>Teklif gönderildi, yanıt bekleniyor.</summary>
    Pending = 0,

    /// <summary>Teklif karşı tarafça kabul edildi.</summary>
    Accepted = 1,

    /// <summary>Teklif karşı tarafça reddedildi.</summary>
    Rejected = 2,

    /// <summary>Karşı teklif yapıldı.</summary>
    CounterOffer = 3,

    /// <summary>Teklif sahibi tarafından geri çekildi.</summary>
    Withdrawn = 4,

    /// <summary>Teklif süresi doldu.</summary>
    Expired = 5,

    /// <summary>Escrow sürecine alındı, takas devam ediyor.</summary>
    InEscrow = 6,

    /// <summary>Takas başarıyla tamamlandı.</summary>
    Completed = 7
}
