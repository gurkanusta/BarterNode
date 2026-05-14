using BarterNode.Application.Common;
using BarterNode.Domain.Enums;
using MediatR;

namespace BarterNode.Application.Adverts.Commands;

/// <summary>
/// Yeni ilan oluşturma komutu (CQRS - Command).
/// Smart Valuator entegrasyonu ile tahmini değer otomatik belirlenebilir.
/// </summary>
public sealed record CreateAdvertCommand(
    Guid UserId,
    string Title,
    string Description,
    decimal? EstimatedValue,
    AssetType AssetType,
    bool IsOpenForBarter,
    string? Location = null,
    decimal? RequestedCashAmount = null,
    string? AcceptedAssetTypes = null,
    bool UseSmartValuator = false
) : IRequest<Result<Guid>>;
