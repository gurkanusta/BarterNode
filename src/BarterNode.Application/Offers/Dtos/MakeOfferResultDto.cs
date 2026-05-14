using BarterNode.Domain.Enums;

namespace BarterNode.Application.Offers.Dtos;

/// <summary>
/// MakeOffer sonucunu taşıyan DTO.
/// Teklif kabul edildiyse ve TradeRoom tetiklendiyse TradeRoomId dolu döner.
/// </summary>
public sealed record MakeOfferResultDto(
    Guid OfferId,
    OfferStatus Status,
    Guid? TradeRoomId,
    string Message);
