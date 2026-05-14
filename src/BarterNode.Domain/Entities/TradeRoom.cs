using BarterNode.Domain.Enums;

namespace BarterNode.Domain.Entities;

/// <summary>
/// Canlı pazarlık odasını temsil eden Rich Domain Entity.
/// SignalR üzerinden gerçek zamanlı iletişim sağlar.
/// İki kullanıcı arasında bir teklif üzerinden pazarlık yürütülür.
/// </summary>
public class TradeRoom : BaseEntity
{
    public string RoomName { get; private set; } = default!;
    public TradeRoomStatus Status { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public string? AdminNote { get; private set; }

    // ── Foreign Keys & Navigation ──
    public Guid OfferId { get; private set; }
    public Offer Offer { get; private set; } = default!;

    public Guid InitiatorUserId { get; private set; }
    public User InitiatorUser { get; private set; } = default!;

    public Guid ParticipantUserId { get; private set; }
    public User ParticipantUser { get; private set; } = default!;

    private TradeRoom() { }

    public static TradeRoom Create(
        Guid offerId,
        Guid initiatorUserId,
        Guid participantUserId,
        string? roomName = null)
    {
        if (offerId == Guid.Empty)
            throw new ArgumentException("Teklif ID boş olamaz.", nameof(offerId));
        if (initiatorUserId == Guid.Empty)
            throw new ArgumentException("Başlatıcı ID boş olamaz.", nameof(initiatorUserId));
        if (participantUserId == Guid.Empty)
            throw new ArgumentException("Katılımcı ID boş olamaz.", nameof(participantUserId));
        if (initiatorUserId == participantUserId)
            throw new InvalidOperationException("Aynı kullanıcı hem başlatıcı hem katılımcı olamaz.");

        return new TradeRoom
        {
            OfferId = offerId,
            InitiatorUserId = initiatorUserId,
            ParticipantUserId = participantUserId,
            RoomName = roomName ?? $"TradeRoom-{Guid.NewGuid():N}",
            Status = TradeRoomStatus.Created
        };
    }

    public void Activate()
    {
        if (Status != TradeRoomStatus.Created)
            throw new InvalidOperationException("Yalnızca yeni oluşturulan odalar aktifleştirilebilir.");
        Status = TradeRoomStatus.Active;
        SetUpdated();
    }

    public void AgreeToEscrow()
    {
        if (Status != TradeRoomStatus.Active)
            throw new InvalidOperationException("Yalnızca aktif odalarda Escrow'a geçilebilir.");
        Status = TradeRoomStatus.AgreedToEscrow;
        SetUpdated();
    }

    public void MarkAsFailed()
    {
        if (Status == TradeRoomStatus.Completed)
            throw new InvalidOperationException("Tamamlanmış oda başarısız olarak işaretlenemez.");
        Status = TradeRoomStatus.Failed;
        ClosedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void Complete()
    {
        if (Status != TradeRoomStatus.AgreedToEscrow)
            throw new InvalidOperationException("Yalnızca Escrow'a geçmiş odalar tamamlanabilir.");
        Status = TradeRoomStatus.Completed;
        ClosedAt = DateTime.UtcNow;
        SetUpdated();
    }

    public void Suspend(string? adminNote = null)
    {
        Status = TradeRoomStatus.Suspended;
        AdminNote = adminNote;
        SetUpdated();
    }

    public bool IsUserParticipant(Guid userId) =>
        userId == InitiatorUserId || userId == ParticipantUserId;
}
