using BarterNode.Application.Interfaces;
using BarterNode.Domain.Enums;
using BarterNode.Infrastructure.Services.External;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace BarterNode.Infrastructure.Services;

public sealed class ValuationService : IValuationService
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private const decimal TroyOunceInGrams = 31.1035m;

    // Tüm dış API'ler çökerse kullanılan son-çare sabitler
    private const decimal FallbackGoldPerGram   = 3_200m;
    private const decimal FallbackSilverPerGram =    42m;
    private const decimal FallbackUsdTry        =    45m;

    private const string KeyMetals = "val:metals";
    private const string KeyUsdTry = "val:usd_try";

    private readonly MetalsApiClient _metals;
    private readonly TcmbApiClient   _tcmb;
    private readonly IMemoryCache    _cache;
    private readonly ILogger<ValuationService> _logger;

    public ValuationService(
        MetalsApiClient metals,
        TcmbApiClient   tcmb,
        IMemoryCache    cache,
        ILogger<ValuationService> logger)
    {
        _metals = metals;
        _tcmb   = tcmb;
        _cache  = cache;
        _logger = logger;
    }

    // ── IValuationService ──────────────────────────────────────────────────

    public async Task<decimal> GetEstimatedValueAsync(
        AssetType assetType,
        string description,
        CancellationToken cancellationToken = default) => assetType switch
    {
        AssetType.Vehicle    => await EstimateVehicleAsync(description, cancellationToken),
        AssetType.RealEstate => await EstimateRealEstateAsync(description, cancellationToken),
        AssetType.Gold       => await EstimateGoldAsync(description, cancellationToken),
        AssetType.Silver     => await EstimateSilverAsync(description, cancellationToken),
        AssetType.Service    => await EstimateServiceAsync(description, cancellationToken),
        _                    => await EstimateOtherAsync(description, cancellationToken)
    };

    public async Task<decimal> GetGoldPricePerGramAsync(CancellationToken cancellationToken = default)
        => (await GetMetalPricesAsync(cancellationToken)).GoldTryPerGram;

    public async Task<decimal> GetSilverPricePerGramAsync(CancellationToken cancellationToken = default)
        => (await GetMetalPricesAsync(cancellationToken)).SilverTryPerGram;

    // ── Dış API + Cache ────────────────────────────────────────────────────

    private async Task<MetalPrices> GetMetalPricesAsync(CancellationToken ct)
    {
        if (_cache.TryGetValue<MetalPrices>(KeyMetals, out var cached))
            return cached!;

        var prices = await _metals.FetchAsync(ct);
        if (prices is not null)
        {
            _cache.Set(KeyMetals, prices, CacheDuration);
            return prices;
        }

        _logger.LogWarning(
            "MetalsApi yanıt vermedi; yedek: altın={G} TRY/gr, gümüş={S} TRY/gr",
            FallbackGoldPerGram, FallbackSilverPerGram);
        return new MetalPrices(FallbackGoldPerGram, FallbackSilverPerGram);
    }

    private async Task<decimal> GetUsdTryAsync(CancellationToken ct)
    {
        if (_cache.TryGetValue<decimal>(KeyUsdTry, out var cached))
            return cached;

        var result = await _tcmb.FetchAsync(ct);
        if (result is not null)
        {
            _cache.Set(KeyUsdTry, result.UsdTryRate, CacheDuration);
            return result.UsdTryRate;
        }

        _logger.LogWarning("TCMB yanıt vermedi; yedek USD/TRY={Rate}", FallbackUsdTry);
        return FallbackUsdTry;
    }

    // ── Altın / Gümüş ─────────────────────────────────────────────────────

    private async Task<decimal> EstimateGoldAsync(string description, CancellationToken ct)
    {
        var pricePerGram = (await GetMetalPricesAsync(ct)).GoldTryPerGram;
        var desc = NormalizeTr(description.ToLowerInvariant());

        if (desc.Contains("ceyrek"))                                   return Math.Round(pricePerGram * 1.75m, 0);
        if (desc.Contains("yarim"))                                    return Math.Round(pricePerGram * 3.5m,  0);
        if (desc.Contains("tam") || desc.Contains("cumhuriyet") ||
            desc.Contains("ata"))                                      return Math.Round(pricePerGram * 7.2m,  0);

        var grams = ParseGrams(desc);
        return Math.Round(pricePerGram * (grams > 0 ? grams : 1m), 0);
    }

    private async Task<decimal> EstimateSilverAsync(string description, CancellationToken ct)
    {
        var pricePerGram = (await GetMetalPricesAsync(ct)).SilverTryPerGram;
        var grams = ParseGrams(NormalizeTr(description.ToLowerInvariant()));
        return Math.Round(pricePerGram * (grams > 0 ? grams : 100m), 0);
    }

    // ── Araç (TCMB USD/TRY × USD baz fiyat) ─────────────────────────────

    // USD cinsinden uluslararası baz fiyatlar — TCMB kuru ile TRY'ye çevrilir,
    // böylece araç fiyatları kur değişimlerine otomatik uyum sağlar.
    private static readonly Dictionary<string, decimal> VehicleBasePricesUsd =
        new(StringComparer.OrdinalIgnoreCase)
    {
        { "honda civic",        27_000m },
        { "toyota corolla",     24_000m },
        { "bmw 320",            55_000m },
        { "bmw 520",            70_000m },
        { "mercedes c180",      50_000m },
        { "mercedes c200",      58_000m },
        { "mercedes e200",      75_000m },
        { "audi a3",            44_000m },
        { "audi a4",            54_000m },
        { "volkswagen golf",    30_000m },
        { "volkswagen passat",  38_000m },
        { "ford focus",         22_000m },
        { "hyundai tucson",     34_000m },
        { "renault megane",     20_000m },
        { "fiat egea",          17_000m },
        { "tesla model 3",      48_000m },
        { "ps5",                   500m },
        { "playstation 5",         500m },
        { "iphone 15",           1_300m },
        { "macbook pro",         2_500m },
    };

    private async Task<decimal> EstimateVehicleAsync(string description, CancellationToken ct)
    {
        var usdTry = await GetUsdTryAsync(ct);
        var desc   = NormalizeTr(description.ToLowerInvariant());

        foreach (var (key, baseUsd) in VehicleBasePricesUsd)
        {
            if (!desc.Contains(NormalizeTr(key))) continue;
            var tryPrice = baseUsd * usdTry;
            return Math.Round(tryPrice * YearMultiplier(desc) * KmMultiplier(desc), 0);
        }

        return Math.Round(11_000m * usdTry * YearMultiplier(desc) * KmMultiplier(desc), 0);
    }

    // ── Gayrimenkul (TCMB USD/TRY × USD/m² baz fiyat) ────────────────────

    // USD/m² cinsinden bölge fiyatları — kur değişimiyle otomatik güncellenir.
    private static readonly Dictionary<string, decimal> RealEstatePricePerSqmUsd =
        new(StringComparer.OrdinalIgnoreCase)
    {
        { "kadıköy",   2_500m },
        { "beşiktaş",  2_800m },
        { "şişli",     2_000m },
        { "ataşehir",  1_600m },
        { "bodrum",    1_900m },
        { "çeşme",     1_800m },
        { "antalya",   1_100m },
        { "ankara",      850m },
        { "çankaya",   1_050m },
        { "izmir",       950m },
        { "bursa",       650m },
    };

    private async Task<decimal> EstimateRealEstateAsync(string description, CancellationToken ct)
    {
        var usdTry      = await GetUsdTryAsync(ct);
        var desc        = NormalizeTr(description.ToLowerInvariant());
        var pricePerSqm = 1_100m; // Varsayılan USD/m²

        foreach (var (location, price) in RealEstatePricePerSqmUsd)
        {
            if (!desc.Contains(NormalizeTr(location))) continue;
            pricePerSqm = price;
            break;
        }

        if (desc.Contains("arsa")) pricePerSqm *= 0.30m;

        var sqm      = ExtractSquareMeters(desc);
        var totalUsd = pricePerSqm * sqm;
        return Math.Round(totalUsd * usdTry, 0);
    }

    // ── Hizmet (TCMB USD/TRY × USD/saat baz fiyat) ───────────────────────

    // USD/saat cinsinden uluslararası serbest piyasa baz ücretleri.
    // TCMB kuru ile TRY'ye çevrilir; kur değişimine otomatik uyum sağlar.
    private static readonly (string[] Keywords, decimal HourlyUsd, decimal DefaultHours)[] ServiceRatesUsd =
    [
        (["avukat", "hukuk", "hukuki"],                           120m, 4m),
        (["yazılım", "geliştirme", "developer", "kod"],            80m, 40m),
        (["tasarım", "grafik", "ui", "ux"],                        50m, 20m),
        (["danışmanlık", "konsültasyon", "strateji"],              60m, 8m),
        (["muhasebe", "mali", "finans"],                           55m, 8m),
        (["çeviri", "tercüman"],                                   30m, 10m),
        (["eğitim", "kurs", "ders", "özel ders"],                  25m, 10m),
        (["tamirat", "tadilat", "onarım", "kurulum"],              20m, 16m),
        (["temizlik", "ev temizliği"],                             12m, 8m),
        (["fotoğraf", "video", "çekim"],                           40m, 8m),
        (["nakliyat", "taşımacılık"],                              15m, 8m),
        (["sağlık", "doktor", "terapi"],                           90m, 2m),
    ];

    private async Task<decimal> EstimateServiceAsync(string description, CancellationToken ct)
    {
        var usdTry = await GetUsdTryAsync(ct);
        var desc   = NormalizeTr(description.ToLowerInvariant());

        foreach (var (keywords, hourlyUsd, defaultHours) in ServiceRatesUsd)
        {
            if (!keywords.Any(k => desc.Contains(NormalizeTr(k)))) continue;

            var hours = ExtractHours(desc, defaultHours);
            return Math.Round(hourlyUsd * hours * usdTry, 0);
        }

        // Bilinmeyen hizmet: ~$15/saat × 8 saat varsayılan
        return Math.Round(15m * 8m * usdTry, 0);
    }

    // ── Diğer ─────────────────────────────────────────────────────────────

    private async Task<decimal> EstimateOtherAsync(string description, CancellationToken ct)
    {
        var desc = description.ToLowerInvariant();
        foreach (var (key, baseUsd) in VehicleBasePricesUsd)
            if (desc.Contains(key)) return Math.Round(baseUsd * await GetUsdTryAsync(ct), 0);
        return 10_000m;
    }

    // ── Yardımcı metodlar ─────────────────────────────────────────────────

    private static decimal ExtractHours(string desc, decimal defaultHours)
    {
        var norm = NormalizeTr(desc);
        // "5 saat"
        var match = System.Text.RegularExpressions.Regex.Match(norm, @"(\d+)\s*saat");
        if (match.Success && decimal.TryParse(match.Groups[1].Value, out var h) && h is > 0 and < 500)
            return h;
        // "2 gun" / "2 gün" → gün × 8 saat
        match = System.Text.RegularExpressions.Regex.Match(norm, @"(\d+)\s*gun");
        if (match.Success && decimal.TryParse(match.Groups[1].Value, out var d) && d is > 0 and < 60)
            return d * 8m;
        return defaultHours;
    }

    // Türkçe karakterleri ASCII'ye normalize eder; karşılaştırmalarda her iki tarafta kullanılır.
    private static string NormalizeTr(string s) => s
        .Replace('ı', 'i').Replace('İ', 'i')
        .Replace('ö', 'o').Replace('Ö', 'o')
        .Replace('ü', 'u').Replace('Ü', 'u')
        .Replace('ş', 's').Replace('Ş', 's')
        .Replace('ğ', 'g').Replace('Ğ', 'g')
        .Replace('ç', 'c').Replace('Ç', 'c');

    private static decimal ParseGrams(string desc)
    {
        var match = System.Text.RegularExpressions.Regex.Match(desc, @"(\d+)\s*gr(?:am)?");
        if (match.Success && decimal.TryParse(match.Groups[1].Value, out var g)) return g;
        return 0;
    }

    private static decimal YearMultiplier(string desc)
    {
        for (int year = 2025; year >= 2000; year--)
        {
            if (!desc.Contains(year.ToString())) continue;
            int age = DateTime.Now.Year - year;
            return Math.Max(0.3m, 1m - age * 0.08m);
        }
        return 0.7m; // Yıl belirtilmemişse orta yaşlı varsay
    }

    private static decimal KmMultiplier(string desc)
    {
        var match = System.Text.RegularExpressions.Regex.Match(desc, @"(\d[\d.]*)\s*km");
        if (!match.Success) return 0.95m;

        var kmStr = match.Groups[1].Value.Replace(".", "");
        if (!int.TryParse(kmStr, out int km)) return 0.95m;

        return km switch
        {
            < 30_000  => 1.05m,
            < 60_000  => 1.00m,
            < 100_000 => 0.90m,
            < 150_000 => 0.80m,
            _         => 0.65m
        };
    }

    private static int ExtractSquareMeters(string desc)
    {
        // Yıl gibi büyük sayıların m² olarak algılanmaması için 10-999 aralığı
        var match = System.Text.RegularExpressions.Regex.Match(desc, @"\b(\d{2,3})\s*m[²2]?\b");
        if (match.Success && int.TryParse(match.Groups[1].Value, out int sqm) && sqm < 1_000) return sqm;

        if (desc.Contains("4+1")) return 160;
        if (desc.Contains("3+1")) return 120;
        if (desc.Contains("2+1")) return  85;
        if (desc.Contains("1+1")) return  55;
        return 100;
    }
}
