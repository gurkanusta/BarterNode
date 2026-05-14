namespace BarterNode.Domain.Enums;

/// <summary>
/// Canlı pazarlık odasının (TradeRoom) durumunu temsil eder.
/// SignalR ile gerçek zamanlı iletişim sağlanır.
/// </summary>
public enum TradeRoomStatus
{
    /// <summary>Oda oluşturuldu, katılımcılar bekleniyor.</summary>
    Created = 0,

    /// <summary>Pazarlık aktif olarak devam ediyor.</summary>
    Active = 1,

    /// <summary>Taraflar anlaştı, Escrow sürecine geçiliyor.</summary>
    AgreedToEscrow = 2,

    /// <summary>Pazarlık başarısız oldu, oda kapandı.</summary>
    Failed = 3,

    /// <summary>Takas tamamlandı, oda arşivlendi.</summary>
    Completed = 4,

    /// <summary>Admin müdahalesi ile askıya alındı.</summary>
    Suspended = 5
}
