using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace BarterNode.Infrastructure.Services.External;

/// <summary>
/// fawazahmed0/currency-api (jsDelivr CDN) üzerinden altın (XAU) ve gümüş (XAG)
/// spot fiyatlarını doğrudan TRY/gram cinsinden çeker.
/// https://cdn.jsdelivr.net/npm/@fawazahmed0/currency-api@latest/v1/currencies/xau.json
/// Ücretsiz, auth yok, günlük güncellenir.
/// </summary>
public sealed class MetalsApiClient
{
    private const string XauUrl =
        "https://cdn.jsdelivr.net/npm/@fawazahmed0/currency-api@latest/v1/currencies/xau.json";
    private const decimal TroyOunceInGrams = 31.1035m;

    private readonly HttpClient _http;
    private readonly ILogger<MetalsApiClient> _logger;

    public MetalsApiClient(HttpClient http, ILogger<MetalsApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    /// <summary>
    /// Altın ve gümüş fiyatlarını TRY/gram olarak döner.
    /// Tek API çağrısıyla her iki metali de hesaplar:
    ///   xau.try  = TRY/ons (altın)
    ///   xau.xag  = altın/gümüş oranı → gümüş TRY/ons = try / xag
    /// </summary>
    public async Task<MetalPrices?> FetchAsync(CancellationToken ct = default)
    {
        try
        {
            var json = await _http.GetStringAsync(XauUrl, ct);
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("xau", out var xau))
            {
                _logger.LogWarning("MetalsApi yanıtında 'xau' alanı bulunamadı");
                return null;
            }

            if (!xau.TryGetProperty("try", out var tryEl) ||
                !xau.TryGetProperty("xag", out var xagEl))
            {
                _logger.LogWarning("MetalsApi yanıtında 'try' veya 'xag' alanı bulunamadı");
                return null;
            }

            var goldOunceTry  = tryEl.GetDecimal();
            var goldSilverRatio = xagEl.GetDecimal(); // 1 XAU = kaç XAG

            var goldPerGram   = Math.Round(goldOunceTry / TroyOunceInGrams, 2);
            var silverPerGram = Math.Round(goldOunceTry / goldSilverRatio / TroyOunceInGrams, 2);

            return new MetalPrices(goldPerGram, silverPerGram);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MetalsApi çağrısı başarısız oldu");
            return null;
        }
    }
}
