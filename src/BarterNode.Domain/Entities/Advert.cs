using BarterNode.Domain.Enums;

namespace BarterNode.Domain.Entities;

/// <summary>
/// Platformdaki takas ilanını temsil eden Rich Domain Entity.
/// Gayrimenkul, araç, hizmet, altın/gümüş gibi farklı varlık türlerini destekler.
/// AI Fraud tespiti ve Smart Valuator entegrasyonuna uygun tasarlanmıştır.
/// </summary>
public class Advert : BaseEntity
{
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;

    /// <summary>İlan edilen varlığın tahmini değeri (TL cinsinden).</summary>
    public decimal EstimatedValue { get; private set; }

    /// <summary>İlan edilen varlığın türü (gayrimenkul, araç, hizmet, altın, gümüş vb.).</summary>
    public AssetType AssetType { get; private set; }

    /// <summary>İlanın mevcut durumu.</summary>
    public AdvertStatus Status { get; private set; }

    /// <summary>Takasa uygunluk durumu. False ise yalnızca satılık.</summary>
    public bool IsOpenForBarter { get; private set; }

    /// <summary>Ek nakit talep ediliyor mu? (Karma takas desteği)</summary>
    public decimal? RequestedCashAmount { get; private set; }

    /// <summary>İlan sahibinin kabul ettiği varlık türleri (Smart Match için).</summary>
    public string? AcceptedAssetTypes { get; private set; }

    /// <summary>İlan görselleri URL listesi (JSON serileştirilmiş).</summary>
    public string? ImageUrls { get; private set; }

    /// <summary>Konum bilgisi (il/ilçe).</summary>
    public string? Location { get; private set; }

    // ── Foreign Keys & Navigation ──
    public Guid UserId { get; private set; }
    public User User { get; private set; } = default!;

    private readonly List<Offer> _receivedOffers = new();
    public IReadOnlyCollection<Offer> ReceivedOffers => _receivedOffers.AsReadOnly();

    /// <summary>EF Core için parametresiz constructor.</summary>
    private Advert() { }

    /// <summary>
    /// Yeni ilan oluşturur. Domain kuralları gereği kullanıcı doğrulanmış olmalıdır.
    /// </summary>
    public static Advert Create(
        Guid userId,
        string title,
        string description,
        decimal estimatedValue,
        AssetType assetType,
        bool isOpenForBarter,
        string? location = null,
        decimal? requestedCashAmount = null,
        string? acceptedAssetTypes = null)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("Kullanıcı ID boş olamaz.", nameof(userId));
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("İlan başlığı boş olamaz.", nameof(title));
        if (title.Length > 200)
            throw new ArgumentException("İlan başlığı 200 karakteri geçemez.", nameof(title));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("İlan açıklaması boş olamaz.", nameof(description));
        if (estimatedValue <= 0)
            throw new ArgumentException("Tahmini değer sıfırdan büyük olmalıdır.", nameof(estimatedValue));

        return new Advert
        {
            UserId = userId,
            Title = title,
            Description = description,
            EstimatedValue = estimatedValue,
            AssetType = assetType,
            Status = AdvertStatus.Draft,
            IsOpenForBarter = isOpenForBarter,
            Location = location,
            RequestedCashAmount = requestedCashAmount,
            AcceptedAssetTypes = acceptedAssetTypes
        };
    }

    /// <summary>İlanı yayınlar (Draft → Active).</summary>
    public void Publish()
    {
        if (Status != AdvertStatus.Draft)
            throw new InvalidOperationException("Yalnızca taslak ilanlar yayınlanabilir.");

        Status = AdvertStatus.Active;
        SetUpdated();
    }

    /// <summary>İlan bilgilerini günceller. Yalnızca Draft veya Active durumda güncellenebilir.</summary>
    public void Update(string title, string description, decimal estimatedValue, bool isOpenForBarter)
    {
        if (Status != AdvertStatus.Draft && Status != AdvertStatus.Active)
            throw new InvalidOperationException("İlan yalnızca taslak veya aktif durumdayken güncellenebilir.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("İlan başlığı boş olamaz.", nameof(title));
        if (estimatedValue <= 0)
            throw new ArgumentException("Tahmini değer sıfırdan büyük olmalıdır.", nameof(estimatedValue));

        Title = title;
        Description = description;
        EstimatedValue = estimatedValue;
        IsOpenForBarter = isOpenForBarter;
        SetUpdated();
    }

    /// <summary>İlanı pazarlık sürecine alır.</summary>
    public void MarkAsInNegotiation()
    {
        if (Status != AdvertStatus.Active)
            throw new InvalidOperationException("Yalnızca aktif ilanlar pazarlığa alınabilir.");

        Status = AdvertStatus.InNegotiation;
        SetUpdated();
    }

    /// <summary>İlanı tamamlandı olarak işaretler.</summary>
    public void Complete()
    {
        if (Status != AdvertStatus.InNegotiation)
            throw new InvalidOperationException("Yalnızca pazarlık sürecindeki ilanlar tamamlanabilir.");

        Status = AdvertStatus.Completed;
        SetUpdated();
    }

    /// <summary>İlanı iptal eder.</summary>
    public void Cancel()
    {
        if (Status == AdvertStatus.Completed)
            throw new InvalidOperationException("Tamamlanmış bir ilan iptal edilemez.");

        Status = AdvertStatus.Cancelled;
        SetUpdated();
    }

    /// <summary>İlanı askıya alır (AI Fraud tespiti vb.).</summary>
    public void Suspend()
    {
        Status = AdvertStatus.Suspended;
        SetUpdated();
    }

    /// <summary>İlan görsellerini günceller.</summary>
    public void UpdateImages(string imageUrls)
    {
        ImageUrls = imageUrls;
        SetUpdated();
    }

    /// <summary>Smart Valuator tarafından değer güncellemesi yapılır.</summary>
    public void UpdateEstimatedValue(decimal newValue)
    {
        if (newValue <= 0)
            throw new ArgumentException("Değer sıfırdan büyük olmalıdır.", nameof(newValue));

        EstimatedValue = newValue;
        SetUpdated();
    }
}
