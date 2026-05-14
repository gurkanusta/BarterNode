using System.Globalization;
using System.Xml.Linq;
using Microsoft.Extensions.Logging;

namespace BarterNode.Infrastructure.Services.External;

/// <summary>
/// TCMB günlük kur XML'inden USD/TRY satış kurunu çeker.
/// https://www.tcmb.gov.tr/kurlar/today.xml — ücretsiz, auth yok, iş günleri güncellenir.
/// </summary>
public sealed class TcmbApiClient
{
    private const string TcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

    private readonly HttpClient _http;
    private readonly ILogger<TcmbApiClient> _logger;

    public TcmbApiClient(HttpClient http, ILogger<TcmbApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<TcmbRateResult?> FetchAsync(CancellationToken ct = default)
    {
        try
        {
            var xml = await _http.GetStringAsync(TcmbUrl, ct);
            var doc = XDocument.Parse(xml);

            foreach (var currency in doc.Root?.Elements("Currency") ?? [])
            {
                if (currency.Attribute("CurrencyCode")?.Value != "USD") continue;

                var raw = currency.Element("ForexSelling")?.Value;
                if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var usdTry))
                    return new TcmbRateResult(usdTry);
            }

            _logger.LogWarning("TCMB XML yanıtında USD kuru bulunamadı");
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "TCMB API çağrısı başarısız oldu");
            return null;
        }
    }
}
