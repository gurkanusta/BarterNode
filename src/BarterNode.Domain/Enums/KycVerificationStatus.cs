namespace BarterNode.Domain.Enums;

/// <summary>
/// Kullanıcının e-Devlet/KYC doğrulama durumunu temsil eder.
/// Güvenlik kuralları gereği KYC doğrulaması zorunludur.
/// </summary>
public enum KycVerificationStatus
{
    /// <summary>Doğrulama henüz başlatılmadı.</summary>
    NotStarted = 0,

    /// <summary>Doğrulama belgeleri gönderildi, inceleniyor.</summary>
    Pending = 1,

    /// <summary>Doğrulama başarıyla tamamlandı.</summary>
    Verified = 2,

    /// <summary>Doğrulama reddedildi.</summary>
    Rejected = 3
}
