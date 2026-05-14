namespace BarterNode.Domain.Enums;

/// <summary>
/// İlanın mevcut durumunu temsil eder.
/// </summary>
public enum AdvertStatus
{
    /// <summary>İlan taslak halinde, henüz yayınlanmadı.</summary>
    Draft = 0,

    /// <summary>İlan aktif ve görünür durumda.</summary>
    Active = 1,

    /// <summary>Takas süreci devam ediyor.</summary>
    InNegotiation = 2,

    /// <summary>Takas tamamlandı, ilan kapandı.</summary>
    Completed = 3,

    /// <summary>İlan sahibi tarafından iptal edildi.</summary>
    Cancelled = 4,

    /// <summary>Admin tarafından askıya alındı (AI Fraud tespiti vb.).</summary>
    Suspended = 5
}
