using Microsoft.AspNetCore.SignalR;

namespace BarterNode.Infrastructure.Hubs;

/// <summary>
/// Canlı pazarlık odası SignalR Hub'ı.
/// backend-mimari.md Kural 2: "SignalR (Canlı Pazarlık &amp; Bildirim)"
///
/// İstemciler bu hub üzerinden:
///   - Pazarlık odasına katılabilir (JoinTradeRoom)
///   - Gerçek zamanlı mesaj gönderebilir (SendMessage)
///   - Teklif güncelleyebilir (UpdateOffer)
///   - Anlaşma/ret bildirebilir (AcceptDeal / RejectDeal)
///   - Odadan ayrılabilir (LeaveRoom)
///
/// Data Masking kuralı: İletişim bilgileri yalnızca Escrow onayıyla açılır.
/// Bu hub'da kişisel bilgi paylaşılmaz, sadece pazarlık verileri iletilir.
/// </summary>
public class TradeHub : Hub
{
    /// <summary>
    /// Kullanıcıyı belirli bir pazarlık odasına ekler.
    /// Frontend'den roomId (GUID veya RoomName) ile çağrılır.
    /// </summary>
    /// <param name="roomId">TradeRoom ID veya RoomName.</param>
    public async Task JoinTradeRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);

        await Clients.Group(roomId).SendAsync(
            "UserJoined",
            new
            {
                ConnectionId = Context.ConnectionId,
                Message = "Bir kullanıcı pazarlık odasına katıldı.",
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Pazarlık odasından ayrılır.
    /// </summary>
    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);

        await Clients.Group(roomId).SendAsync(
            "UserLeft",
            new
            {
                ConnectionId = Context.ConnectionId,
                Message = "Bir kullanıcı pazarlık odasından ayrıldı.",
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Pazarlık odasına mesaj gönderir.
    /// Data Masking kuralı gereği iletişim bilgileri filtrelenir.
    /// </summary>
    public async Task SendMessage(string roomId, string message)
    {
        // Basit data masking: telefon numarası ve e-posta gizleme
        var sanitizedMessage = MaskSensitiveData(message);

        await Clients.Group(roomId).SendAsync(
            "ReceiveMessage",
            new
            {
                ConnectionId = Context.ConnectionId,
                Message = sanitizedMessage,
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Teklif günceller. Karşı tarafa anlık bildirim gider.
    /// Frontend'den "+ Nakit Ekle", "+ Altın Ekle" gibi aksiyonlarla tetiklenir.
    /// </summary>
    public async Task UpdateOffer(
        string roomId,
        decimal newAssetValue,
        decimal newCashAmount,
        string? assetDescription,
        string? note)
    {
        // Odadaki diğer kullanıcıya güncellemeyi bildir
        await Clients.OthersInGroup(roomId).SendAsync(
            "OfferUpdated",
            new
            {
                ConnectionId = Context.ConnectionId,
                NewAssetValue = newAssetValue,
                NewCashAmount = newCashAmount,
                AssetDescription = assetDescription,
                Note = note,
                Timestamp = DateTime.UtcNow
            });

        // Teklif güncellendiğine dair gönderene de onay
        await Clients.Caller.SendAsync(
            "OfferUpdateConfirmed",
            new
            {
                Message = "Teklifiniz başarıyla güncellendi.",
                NewAssetValue = newAssetValue,
                NewCashAmount = newCashAmount,
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Anlaşmayı kabul eder. Escrow sürecine geçiş tetiklenir.
    /// </summary>
    public async Task AcceptDeal(string roomId)
    {
        await Clients.Group(roomId).SendAsync(
            "DealAccepted",
            new
            {
                ConnectionId = Context.ConnectionId,
                Message = "Takas anlaşması kabul edildi! Escrow sürecine geçiliyor.",
                Timestamp = DateTime.UtcNow
            });
    }

    /// <summary>
    /// Anlaşmayı reddeder. Pazarlık sona erer.
    /// </summary>
    public async Task RejectDeal(string roomId)
    {
        await Clients.Group(roomId).SendAsync(
            "DealRejected",
            new
            {
                ConnectionId = Context.ConnectionId,
                Message = "Takas anlaşması reddedildi.",
                Timestamp = DateTime.UtcNow
            });
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Hassas verileri maskeler (Data Masking kuralı).
    /// Telefon numarası ve e-posta adreslerini gizler.
    /// </summary>
    private static string MaskSensitiveData(string message)
    {
        // Telefon numarası maskeleme
        message = System.Text.RegularExpressions.Regex.Replace(
            message,
            @"(\+?\d[\d\s\-]{8,})",
            "[Telefon Gizli]");

        // E-posta maskeleme
        message = System.Text.RegularExpressions.Regex.Replace(
            message,
            @"[\w\.\-]+@[\w\.\-]+\.\w+",
            "[E-posta Gizli]");

        return message;
    }
}
