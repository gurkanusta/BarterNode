using BarterNode.Application.Interfaces;
using BarterNode.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BarterNode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ValuationController : ControllerBase
{
    private readonly IValuationService _valuationService;

    public ValuationController(IValuationService valuationService) => _valuationService = valuationService;

    [HttpPost("estimate")]
    [AllowAnonymous]
    public async Task<IActionResult> Estimate([FromBody] EstimateRequest request, CancellationToken ct)
    {
        var value = await _valuationService.GetEstimatedValueAsync(request.AssetType, request.Description, ct);
        return Ok(new { estimatedValue = value, currency = "TRY", assetType = request.AssetType.ToString(), timestamp = DateTime.UtcNow });
    }

    [HttpGet("gold-price")]
    [AllowAnonymous]
    public async Task<IActionResult> GoldPrice(CancellationToken ct)
    {
        var price = await _valuationService.GetGoldPricePerGramAsync(ct);
        return Ok(new { pricePerGram = price, currency = "TRY", metal = "Gold", timestamp = DateTime.UtcNow });
    }

    [HttpGet("silver-price")]
    [AllowAnonymous]
    public async Task<IActionResult> SilverPrice(CancellationToken ct)
    {
        var price = await _valuationService.GetSilverPricePerGramAsync(ct);
        return Ok(new { pricePerGram = price, currency = "TRY", metal = "Silver", timestamp = DateTime.UtcNow });
    }
}

public sealed record EstimateRequest(AssetType AssetType, string Description);
