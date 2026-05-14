using BarterNode.Domain.Enums;

namespace BarterNode.Application.Adverts.Dtos;

/// <summary>
/// İlan bilgilerini dış katmanlara taşıyan DTO.
/// Domain entity'si doğrudan dışarıya açılmaz — SOLID/Clean Architecture prensibi.
/// </summary>
public sealed record AdvertDto(
    Guid Id,
    string Title,
    string Description,
    decimal EstimatedValue,
    AssetType AssetType,
    AdvertStatus Status,
    bool IsOpenForBarter,
    decimal? RequestedCashAmount,
    string? AcceptedAssetTypes,
    string? ImageUrls,
    string? Location,
    Guid UserId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
