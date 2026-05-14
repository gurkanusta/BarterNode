using BarterNode.Domain.Enums;

namespace BarterNode.Domain.Entities;

/// <summary>
/// Takas teklifini temsil eden Rich Domain Entity.
/// Nakit miktarı, teklif edilen varlık ve durum bilgilerini içerir.
/// Escrow sürecine geçiş ve canlı pazarlık (SignalR) desteğine hazırdır.
/// </summary>
public class Offer : BaseEntity
{
    public string OfferedAssetDescription { get; private set; } = default!;
    public AssetType OfferedAssetType { get; private set; }
    public decimal OfferedAssetValue { get; private set; }
    public decimal CashAmount { get; private set; }
    public OfferStatus Status { get; private set; }
    public string? Message { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    // ── Foreign Keys & Navigation ──
    public Guid AdvertId { get; private set; }
    public Advert Advert { get; private set; } = default!;

    public Guid SenderUserId { get; private set; }
    public User SenderUser { get; private set; } = default!;

    public Guid ReceiverUserId { get; private set; }
    public User ReceiverUser { get; private set; } = default!;

    private Offer() { }

    public static Offer Create(
        Guid advertId,
        Guid senderUserId,
        Guid receiverUserId,
        string offeredAssetDescription,
        AssetType offeredAssetType,
        decimal offeredAssetValue,
        decimal cashAmount = 0,
        string? message = null,
        DateTime? expiresAt = null)
    {
        if (advertId == Guid.Empty)
            throw new ArgumentException("İlan ID boş olamaz.", nameof(advertId));
        if (senderUserId == Guid.Empty)
            throw new ArgumentException("Gönderici ID boş olamaz.", nameof(senderUserId));
        if (receiverUserId == Guid.Empty)
            throw new ArgumentException("Alıcı ID boş olamaz.", nameof(receiverUserId));
        if (senderUserId == receiverUserId)
            throw new InvalidOperationException("Bir kullanıcı kendi ilanına teklif veremez.");
        if (string.IsNullOrWhiteSpace(offeredAssetDescription))
            throw new ArgumentException("Teklif edilen varlık açıklaması boş olamaz.", nameof(offeredAssetDescription));
        if (offeredAssetValue <= 0)
            throw new ArgumentException("Teklif edilen varlık değeri sıfırdan büyük olmalıdır.", nameof(offeredAssetValue));
        if (cashAmount < 0)
            throw new ArgumentException("Nakit miktarı negatif olamaz.", nameof(cashAmount));

        return new Offer
        {
            AdvertId = advertId,
            SenderUserId = senderUserId,
            ReceiverUserId = receiverUserId,
            OfferedAssetDescription = offeredAssetDescription,
            OfferedAssetType = offeredAssetType,
            OfferedAssetValue = offeredAssetValue,
            CashAmount = cashAmount,
            Status = OfferStatus.Pending,
            Message = message,
            ExpiresAt = expiresAt
        };
    }

    public void Accept()
    {
        EnsureCanTransition();
        Status = OfferStatus.Accepted;
        SetUpdated();
    }

    public void Reject()
    {
        EnsureCanTransition();
        Status = OfferStatus.Rejected;
        SetUpdated();
    }

    public void MarkAsCounterOffer()
    {
        EnsureCanTransition();
        Status = OfferStatus.CounterOffer;
        SetUpdated();
    }

    public void Withdraw()
    {
        EnsureCanTransition();
        Status = OfferStatus.Withdrawn;
        SetUpdated();
    }

    public void MarkAsExpired()
    {
        if (Status != OfferStatus.Pending)
            throw new InvalidOperationException("Yalnızca bekleyen teklifler zaman aşımına uğrayabilir.");
        Status = OfferStatus.Expired;
        SetUpdated();
    }

    public void MoveToEscrow()
    {
        if (Status != OfferStatus.Accepted)
            throw new InvalidOperationException("Yalnızca kabul edilen teklifler Escrow'a alınabilir.");
        Status = OfferStatus.InEscrow;
        SetUpdated();
    }

    public void Complete()
    {
        if (Status != OfferStatus.InEscrow)
            throw new InvalidOperationException("Yalnızca Escrow sürecindeki teklifler tamamlanabilir.");
        Status = OfferStatus.Completed;
        SetUpdated();
    }

    public decimal GetTotalOfferValue() => OfferedAssetValue + CashAmount;

    public bool IsExpired() => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;

    private void EnsureCanTransition()
    {
        if (Status != OfferStatus.Pending)
            throw new InvalidOperationException(
                $"Teklif '{Status}' durumundayken bu işlem yapılamaz.");
    }
}
