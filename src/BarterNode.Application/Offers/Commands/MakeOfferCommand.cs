using BarterNode.Application.Common;
using BarterNode.Application.Offers.Dtos;
using BarterNode.Domain.Enums;
using MediatR;

namespace BarterNode.Application.Offers.Commands;

/// <summary>
/// Takas teklifi yapma komutu (CQRS - Command).
/// Teklif uygunsa otomatik olarak bir TradeRoom (Pazarlık Odası) tetiklenir.
/// </summary>
public sealed record MakeOfferCommand(
    Guid AdvertId,
    Guid SenderUserId,
    string OfferedAssetDescription,
    AssetType OfferedAssetType,
    decimal OfferedAssetValue,
    decimal CashAmount = 0,
    string? Message = null,
    int ExpirationDays = 7
) : IRequest<Result<MakeOfferResultDto>>;
