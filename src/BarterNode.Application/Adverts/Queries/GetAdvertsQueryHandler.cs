using BarterNode.Application.Adverts.Dtos;
using BarterNode.Application.Common;
using BarterNode.Application.Interfaces;
using MediatR;

namespace BarterNode.Application.Adverts.Queries;

/// <summary>
/// Aktif ilanları dönen query handler'ı.
/// Domain entity'leri DTO'ya dönüştürerek dışarıya açar.
/// </summary>
public sealed class GetAdvertsQueryHandler
    : IRequestHandler<GetAdvertsQuery, Result<IReadOnlyList<AdvertDto>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAdvertsQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<IReadOnlyList<AdvertDto>>> Handle(
        GetAdvertsQuery request,
        CancellationToken cancellationToken)
    {
        var adverts = await _unitOfWork.Adverts.GetAllActiveAsync(cancellationToken);

        var dtos = adverts.Select(a => new AdvertDto(
            Id: a.Id,
            Title: a.Title,
            Description: a.Description,
            EstimatedValue: a.EstimatedValue,
            AssetType: a.AssetType,
            Status: a.Status,
            IsOpenForBarter: a.IsOpenForBarter,
            RequestedCashAmount: a.RequestedCashAmount,
            AcceptedAssetTypes: a.AcceptedAssetTypes,
            ImageUrls: a.ImageUrls,
            Location: a.Location,
            UserId: a.UserId,
            CreatedAt: a.CreatedAt,
            UpdatedAt: a.UpdatedAt
        )).ToList().AsReadOnly();

        return Result.Success<IReadOnlyList<AdvertDto>>(dtos);
    }
}
