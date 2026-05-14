using System.Text;
using BarterNode.API.Middleware;
using BarterNode.Application;
using BarterNode.Infrastructure;
using BarterNode.Infrastructure.Hubs;
using BarterNode.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ══════════════════════════════════════════════
// 1. Clean Architecture — Katman DI Kayıtları
// ══════════════════════════════════════════════
builder.Services.AddApplicationServices();    // MediatR handler'ları
builder.Services.AddInfrastructureServices(   // DbContext, UoW, Repo, SignalR
    builder.Configuration,
    builder.Environment);

// ══════════════════════════════════════════════
// 2. Controllers
// ══════════════════════════════════════════════
builder.Services.AddControllers();

// ══════════════════════════════════════════════
// 3. JWT Authentication (Güvenlik Kuralları)
//    backend-mimari.md: "ASP.NET Core Identity + JWT (Refresh Token)"
// ══════════════════════════════════════════════
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey yapılandırılmamış.");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero // Token süresi hassas olsun
    };

    // ── SignalR için JWT token'ı query string'den oku ──
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;

            if (!string.IsNullOrEmpty(accessToken) &&
                path.StartsWithSegments("/hubs/trade"))
            {
                context.Token = accessToken;
            }

            return Task.CompletedTask;
        }
    };
});

// ══════════════════════════════════════════════
// 4. Role-Based Authorization
// ══════════════════════════════════════════════
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy =>
        policy.RequireRole("Admin"));

    options.AddPolicy("RequireUserRole", policy =>
        policy.RequireRole("User", "Admin"));

    options.AddPolicy("RequireKycVerified", policy =>
        policy.RequireClaim("KycStatus", "Verified"));
});

// ══════════════════════════════════════════════
// 5. Swagger / OpenAPI (JWT Desteğiyle)
// ══════════════════════════════════════════════
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BarterNode API",
        Version = "v1",
        Description = "Gayrimenkul, araç, hizmet ve yatırım araçlarının " +
                      "karma takas edilebildiği P2P ekosistem API'si.",
        Contact = new OpenApiContact
        {
            Name = "BarterNode Team"
        }
    });

    // JWT Bearer token girişi için Swagger UI güvenlik tanımı
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT token'ınızı giriniz. Örnek: eyJhbGciOiJIUzI1NiIs..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ══════════════════════════════════════════════
// 6. CORS (İstemci uygulamaları için)
// ══════════════════════════════════════════════
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.WithOrigins("http://localhost:3000", "https://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

// ══════════════════════════════════════════════
// BUILD APP
// ══════════════════════════════════════════════
var app = builder.Build();

// ══════════════════════════════════════════════
// DATABASE SEED (Development ortamında)
// ══════════════════════════════════════════════
if (app.Environment.IsDevelopment())
{
    await DataSeeder.SeedAsync(app.Services);
}

// ══════════════════════════════════════════════
// MIDDLEWARE PIPELINE
// ══════════════════════════════════════════════

// 1. Global Exception Handler (en üstte, tüm hataları yakalar)
app.UseGlobalExceptionHandler();

// 2. Swagger (Development ortamında)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "BarterNode API v1");
        options.DocumentTitle = "BarterNode API - Swagger";
    });
}

// 3. HTTPS Yönlendirme
app.UseHttpsRedirection();

// 4. CORS
app.UseCors("AllowAll");

// 5. Authentication & Authorization (Güvenlik kuralları)
app.UseAuthentication();
app.UseAuthorization();

// 6. Controller Endpoint'leri
app.MapControllers();

// 7. SignalR Hub Mapping (Canlı Pazarlık)
app.MapHub<TradeHub>("/hubs/trade");

app.Run();

