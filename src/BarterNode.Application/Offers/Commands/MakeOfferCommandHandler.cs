using BarterNode.Application.Common;
using BarterNode.Application.Interfaces;
using BarterNode.Application.Offers.Dtos;
using BarterNode.Domain.Entities;
using BarterNode.Domain.Enums;
using MediatR;

namespace BarterNode.Application.Offers.Commands;

/// <summary>
/// MakeOfferCommand handler'ı.
/// İş kuralları:
///   1. İlan aktif ve takasa açık olmalı.
///   2. Gönderen kullanıcı KYC doğrulamalı ve kendi ilanına teklif yapamaz.
///   3. Teklif oluşturulduktan sonra uygunluk kontrolü yapılır.
///   4. Teklif uygunsa otomatik olarak TradeRoom (canlı pazarlık odası) oluşturulur.
///   5. Tüm işlemler tek bir Unit of Work transaction'ında çalışır.
/// </summary>
public sealed class MakeOfferCommandHandler
    : IRequestHandler<MakeOfferCommand, Result<MakeOfferResultDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public MakeOfferCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<MakeOfferResultDto>> Handle(
        MakeOfferCommand request,
        CancellationToken cancellationToken)
    {
        // ── 1. İlan doğrulaması ──
        var advert = await _unitOfWork.Adverts.GetByIdAsync(request.AdvertId, cancellationToken);
        if (advert is null)
            return Result.Failure<MakeOfferResultDto>("İlan bulunamadı.");

        if (advert.Status != AdvertStatus.Active)
            return Result.Failure<MakeOfferResultDto>("Yalnızca aktif ilanlara teklif yapılabilir.");

        if (!advert.IsOpenForBarter)
            return Result.Failure<MakeOfferResultDto>("Bu ilan takasa kapalıdır.");

        // ── 2. Gönderen kullanıcı doğrulaması ──
        var sender = await _unitOfWork.Users.GetByIdAsync(request.SenderUserId, cancellationToken);
        if (sender is null)
            return Result.Failure<MakeOfferResultDto>("Gönderen kullanıcı bulunamadı.");

        if (!sender.CanCreateAdvert())
            return Result.Failure<MakeOfferResultDto>(
                "Teklif yapabilmek için hesabınızın aktif ve KYC doğrulamanızın tamamlanmış olması gerekir.");

        if (request.SenderUserId == advert.UserId)
            return Result.Failure<MakeOfferResultDto>("Kendi ilanınıza teklif yapamazsınız.");

        // ── 3. Teklif oluşturma (Domain Factory Method) ──
        var offer = Offer.Create(
            advertId: request.AdvertId,
            senderUserId: request.SenderUserId,
            receiverUserId: advert.UserId,
            offeredAssetDescription: request.OfferedAssetDescription,
            offeredAssetType: request.OfferedAssetType,
            offeredAssetValue: request.OfferedAssetValue,
            cashAmount: request.CashAmount,
            message: request.Message,
            expiresAt: DateTime.UtcNow.AddDays(request.ExpirationDays));

        await _unitOfWork.Offers.AddAsync(offer, cancellationToken);

        // ── 4. Uygunluk kontrolü → TradeRoom tetikleme ──
        // Teklif edilen toplam değer, ilan değerinin %70-130 aralığındaysa "uygun" sayılır
        // ve otomatik olarak pazarlık odası açılır.
        Guid? tradeRoomId = null;
        var totalOfferValue = offer.GetTotalOfferValue();
        var lowerBound = advert.EstimatedValue * 0.70m;
        var upperBound = advert.EstimatedValue * 1.30m;

        bool isOfferEligible = totalOfferValue >= lowerBound && totalOfferValue <= upperBound;

        if (isOfferEligible)
        {
            // İlanı pazarlık sürecine al
            advert.MarkAsInNegotiation();
            _unitOfWork.Adverts.Update(advert);

            // TradeRoom oluştur (SignalR ile canlı pazarlık desteği için)
            var tradeRoom = TradeRoom.Create(
                offerId: offer.Id,
                initiatorUserId: request.SenderUserId,
                participantUserId: advert.UserId);

            tradeRoom.Activate();

            await _unitOfWork.TradeRooms.AddAsync(tradeRoom, cancellationToken);
            tradeRoomId = tradeRoom.Id;
        }

        // ── 5. Tek transaction'da kaydet ──
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var resultMessage = isOfferEligible
            ? "Teklifiniz uygun bulundu! Pazarlık odası oluşturuldu."
            : "Teklifiniz gönderildi. İlan sahibinin yanıtını bekleyiniz.";

        return Result.Success(new MakeOfferResultDto(
            OfferId: offer.Id,
            Status: offer.Status,
            TradeRoomId: tradeRoomId,
            Message: resultMessage));
    }
}
