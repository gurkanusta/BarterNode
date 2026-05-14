using BarterNode.Application.Common;
using BarterNode.Application.Interfaces;
using BarterNode.Domain.Entities;
using MediatR;

namespace BarterNode.Application.Adverts.Commands;

/// <summary>
/// CreateAdvertCommand handler'ı.
/// İş kuralları:
///   1. Kullanıcının KYC doğrulaması tamamlanmış olmalı.
///   2. UseSmartValuator aktifse, IValuationService üzerinden fiyat çekilir.
///   3. Tüm business logic Application katmanında (mimari kuralı).
/// </summary>
public sealed class CreateAdvertCommandHandler
    : IRequestHandler<CreateAdvertCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValuationService _valuationService;

    public CreateAdvertCommandHandler(
        IUnitOfWork unitOfWork,
        IValuationService valuationService)
    {
        _unitOfWork = unitOfWork;
        _valuationService = valuationService;
    }

    public async Task<Result<Guid>> Handle(
        CreateAdvertCommand request,
        CancellationToken cancellationToken)
    {
        // ── 1. Kullanıcı doğrulaması ──
        var user = await _unitOfWork.Users.GetByIdAsync(request.UserId, cancellationToken);
        if (user is null)
            return Result.Failure<Guid>("Kullanıcı bulunamadı.");

        if (!user.CanCreateAdvert())
            return Result.Failure<Guid>(
                "İlan oluşturmak için hesabınızın aktif ve KYC doğrulamanızın tamamlanmış olması gerekir.");

        // ── 2. Smart Valuator ile değer belirleme ──
        decimal estimatedValue;

        if (request.UseSmartValuator)
        {
            estimatedValue = await _valuationService.GetEstimatedValueAsync(
                request.AssetType,
                request.Description,
                cancellationToken);

            if (estimatedValue <= 0)
                return Result.Failure<Guid>("Smart Valuator geçerli bir değer belirleyemedi.");
        }
        else
        {
            if (!request.EstimatedValue.HasValue || request.EstimatedValue.Value <= 0)
                return Result.Failure<Guid>(
                    "Tahmini değer belirtilmeli veya Smart Valuator kullanılmalıdır.");

            estimatedValue = request.EstimatedValue.Value;
        }

        // ── 3. Entity oluşturma (Domain Factory Method) ──
        var advert = Advert.Create(
            userId: request.UserId,
            title: request.Title,
            description: request.Description,
            estimatedValue: estimatedValue,
            assetType: request.AssetType,
            isOpenForBarter: request.IsOpenForBarter,
            location: request.Location,
            requestedCashAmount: request.RequestedCashAmount,
            acceptedAssetTypes: request.AcceptedAssetTypes);

        // ── 4. Persist ──
        await _unitOfWork.Adverts.AddAsync(advert, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(advert.Id);
    }
}
