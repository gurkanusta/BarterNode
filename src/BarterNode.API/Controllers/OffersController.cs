using BarterNode.Application.Common;
using BarterNode.Application.Offers.Commands;
using BarterNode.Application.Offers.Dtos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarterNode.API.Controllers;

/// <summary>
/// Takas Teklifi (Offer) yönetimi API Controller'ı.
/// Teklif yapıldığında uygunluk kontrolü sonrası otomatik TradeRoom tetiklenir.
/// JWT Authentication ile korunur.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class OffersController : ControllerBase
{
    private readonly IMediator _mediator;

    public OffersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Bir ilana takas teklifi yapar.
    /// Teklif uygunsa otomatik olarak pazarlık odası (TradeRoom) oluşturulur.
    /// </summary>
    /// <param name="command">Teklif parametreleri</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Teklif sonucu (OfferId, TradeRoomId varsa)</returns>
    /// <response code="201">Teklif başarıyla oluşturuldu</response>
    /// <response code="400">Geçersiz istek veya iş kuralı ihlali</response>
    /// <response code="401">Kimlik doğrulaması gerekli</response>
    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ProducesResponseType(typeof(Result<MakeOfferResultDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> MakeOffer(
        [FromBody] MakeOfferCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });

        return CreatedAtAction(
            nameof(MakeOffer),
            new { id = result.Data!.OfferId },
            result.Data);
    }
}
