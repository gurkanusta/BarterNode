using BarterNode.Domain.Enums;

namespace BarterNode.Domain.Entities;

/// <summary>
/// Platformdaki kullanıcıyı temsil eden Rich Domain Entity.
/// ASP.NET Core Identity ile entegre çalışır.
/// e-Devlet/KYC doğrulaması, 2FA ve Data Masking kurallarına tabidir.
/// </summary>
public class User : BaseEntity
{
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string Email { get; private set; } = default!;
    public string PhoneNumber { get; private set; } = default!;

    /// <summary>ASP.NET Core Identity kullanıcı ID'si ile eşleşen referans.</summary>
    public string IdentityId { get; private set; } = default!;

    /// <summary>e-Devlet/KYC doğrulama durumu. Güvenlik kuralı gereği zorunludur.</summary>
    public KycVerificationStatus KycStatus { get; private set; }

    /// <summary>2FA aktif mi? Kritik işlemlerde zorunludur.</summary>
    public bool IsTwoFactorEnabled { get; private set; }

    /// <summary>Kullanıcı hesabı aktif mi?</summary>
    public bool IsActive { get; private set; }

    /// <summary>Profil fotoğrafı URL'i.</summary>
    public string? ProfileImageUrl { get; private set; }

    // ── Navigation Properties ──
    private readonly List<Advert> _adverts = new();
    public IReadOnlyCollection<Advert> Adverts => _adverts.AsReadOnly();

    private readonly List<Offer> _sentOffers = new();
    public IReadOnlyCollection<Offer> SentOffers => _sentOffers.AsReadOnly();

    private readonly List<Offer> _receivedOffers = new();
    public IReadOnlyCollection<Offer> ReceivedOffers => _receivedOffers.AsReadOnly();

    /// <summary>EF Core için parametresiz constructor.</summary>
    private User() { }

    /// <summary>
    /// Yeni kullanıcı oluşturur. Factory method olarak domain kurallarını zorunlu kılar.
    /// </summary>
    public static User Create(
        string firstName,
        string lastName,
        string email,
        string phoneNumber,
        string identityId)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Ad alanı boş olamaz.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Soyad alanı boş olamaz.", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-posta alanı boş olamaz.", nameof(email));
        if (string.IsNullOrWhiteSpace(identityId))
            throw new ArgumentException("Identity ID boş olamaz.", nameof(identityId));

        return new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PhoneNumber = phoneNumber,
            IdentityId = identityId,
            KycStatus = KycVerificationStatus.NotStarted,
            IsTwoFactorEnabled = false,
            IsActive = true
        };
    }

    /// <summary>Profil bilgilerini günceller.</summary>
    public void UpdateProfile(string firstName, string lastName, string? profileImageUrl)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("Ad alanı boş olamaz.", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Soyad alanı boş olamaz.", nameof(lastName));

        FirstName = firstName;
        LastName = lastName;
        ProfileImageUrl = profileImageUrl;
        SetUpdated();
    }

    /// <summary>KYC doğrulama durumunu günceller.</summary>
    public void UpdateKycStatus(KycVerificationStatus newStatus)
    {
        KycStatus = newStatus;
        SetUpdated();
    }

    /// <summary>2FA'yı aktifleştirir.</summary>
    public void EnableTwoFactor()
    {
        IsTwoFactorEnabled = true;
        SetUpdated();
    }

    /// <summary>2FA'yı devre dışı bırakır.</summary>
    public void DisableTwoFactor()
    {
        IsTwoFactorEnabled = false;
        SetUpdated();
    }

    /// <summary>Hesabı devre dışı bırakır.</summary>
    public void Deactivate()
    {
        IsActive = false;
        SetUpdated();
    }

    /// <summary>Hesabı yeniden aktifleştirir.</summary>
    public void Activate()
    {
        IsActive = true;
        SetUpdated();
    }

    /// <summary>
    /// Kullanıcının ilan oluşturabilmesi için KYC doğrulamasının tamamlanmış olması gerekir.
    /// </summary>
    public bool CanCreateAdvert() => IsActive && KycStatus == KycVerificationStatus.Verified;
}
