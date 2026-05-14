using BarterNode.Application.Adverts.Commands;
using BarterNode.Application.Adverts.Dtos;
using BarterNode.Application.Adverts.Queries;
using BarterNode.Application.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarterNode.API.Controllers;

/// <summary>
/// İlan (Advert) yönetimi API Controller'ı.
/// MediatR üzerinden Application katmanındaki CQRS handler'larına yönlendirir.
/// JWT Authentication ve Role-Based Authorization ile korunur.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AdvertsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdvertsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Tüm aktif ilanları listeler.
    /// </summary>
    /// <returns>Aktif ilan listesi</returns>
    /// <response code="200">İlanlar başarıyla getirildi</response>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<IReadOnlyList<AdvertDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetAdvertsQuery(), cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });

        return Ok(result.Data);
    }

    /// <summary>
    /// Yeni ilan oluşturur.
    /// Kullanıcının KYC doğrulamasının tamamlanmış olması gerekir.
    /// </summary>
    /// <param name="command">İlan oluşturma parametreleri</param>
    /// <param name="cancellationToken">İptal token'ı</param>
    /// <returns>Oluşturulan ilanın ID'si</returns>
    /// <response code="201">İlan başarıyla oluşturuldu</response>
    /// <response code="400">Geçersiz istek veya iş kuralı ihlali</response>
    /// <response code="401">Kimlik doğrulaması gerekli</response>
    [HttpPost]
    [Authorize(Roles = "User,Admin")]
    [ProducesResponseType(typeof(Result<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create(
        [FromBody] CreateAdvertCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.ErrorMessage });

        return CreatedAtAction(
            nameof(GetAll),
            new { id = result.Data },
            new { id = result.Data, message = "İlan başarıyla oluşturuldu." });
    }
}
