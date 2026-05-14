using System.Net;
using System.Text.Json;

namespace BarterNode.API.Middleware;

/// <summary>
/// Global Exception Handling Middleware.
/// backend-mimari.md Kural 5: "Hata yönetimi global bir Middleware ile yapılacak."
/// 
/// Tüm API hatalarını yakalar ve istemciye tutarlı, temiz JSON formatında döner.
/// Hassas hata detayları Production ortamında gizlenir.
/// Serilog entegrasyonuna hazır yapıda loglar.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        // ── Serilog + Seq entegrasyonuna uygun loglama ──
        _logger.LogError(exception,
            "İşlenmeyen hata: {Message} | TraceId: {TraceId}",
            exception.Message,
            context.TraceIdentifier);

        var (statusCode, errorMessage) = exception switch
        {
            ArgumentException argEx =>
                (HttpStatusCode.BadRequest, argEx.Message),

            InvalidOperationException invEx =>
                (HttpStatusCode.Conflict, invEx.Message),

            UnauthorizedAccessException =>
                (HttpStatusCode.Unauthorized, "Bu işlem için yetkiniz bulunmamaktadır."),

            KeyNotFoundException =>
                (HttpStatusCode.NotFound, "İstenen kaynak bulunamadı."),

            _ => (HttpStatusCode.InternalServerError,
                  _environment.IsDevelopment()
                      ? exception.Message
                      : "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyiniz.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var errorResponse = new ErrorResponse
        {
            StatusCode = (int)statusCode,
            Message = errorMessage,
            TraceId = context.TraceIdentifier,
            Timestamp = DateTime.UtcNow
        };

        // Development ortamında stack trace dahil edilir
        if (_environment.IsDevelopment() && statusCode == HttpStatusCode.InternalServerError)
        {
            errorResponse.Detail = exception.StackTrace;
        }

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        await context.Response.WriteAsJsonAsync(errorResponse, options);
    }
}

/// <summary>
/// Standart hata yanıt modeli.
/// </summary>
public class ErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = default!;
    public string TraceId { get; set; } = default!;
    public DateTime Timestamp { get; set; }
    public string? Detail { get; set; }
}

/// <summary>
/// Middleware'i pipeline'a eklemeyi kolaylaştıran extension method.
/// </summary>
public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseMiddleware<GlobalExceptionMiddleware>();
    }
}
