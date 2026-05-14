using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BarterNode.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BarterNode.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthController(IUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _configuration = configuration;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var users = new List<Domain.Entities.User>();
        var u1 = await _unitOfWork.Users.GetByIdentityIdAsync("identity-user-001", ct);
        var u2 = await _unitOfWork.Users.GetByIdentityIdAsync("identity-user-002", ct);
        if (u1 is not null) users.Add(u1);
        if (u2 is not null) users.Add(u2);

        var user = users.FirstOrDefault(u => u.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase));
        if (user is null) return Unauthorized(new { message = "Geçersiz e-posta veya şifre." });

        var token = GenerateJwt(user.Id, user.Email, user.FirstName, user.LastName);
        var exp = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "120");

        return Ok(new LoginResponse(token, user.Id, user.Email, $"{user.FirstName} {user.LastName}", DateTime.UtcNow.AddMinutes(exp)));
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.FirstName))
            return BadRequest(new { message = "Ad ve e-posta zorunludur." });

        var newUser = Domain.Entities.User.Create(request.FirstName, request.LastName, request.Email, request.PhoneNumber ?? "", $"identity-{Guid.NewGuid():N}");
        newUser.UpdateKycStatus(Domain.Enums.KycVerificationStatus.Verified);
        newUser.EnableTwoFactor();

        await _unitOfWork.Users.AddAsync(newUser, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var token = GenerateJwt(newUser.Id, newUser.Email, newUser.FirstName, newUser.LastName);
        var exp = int.Parse(_configuration["JwtSettings:ExpirationInMinutes"] ?? "120");

        return CreatedAtAction(nameof(Me), new LoginResponse(token, newUser.Id, newUser.Email, $"{newUser.FirstName} {newUser.LastName}", DateTime.UtcNow.AddMinutes(exp)));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var uid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (uid is null || !Guid.TryParse(uid, out var userId)) return Unauthorized();

        var user = await _unitOfWork.Users.GetByIdAsync(userId, ct);
        if (user is null) return Unauthorized();

        return Ok(new { user.Id, user.Email, user.FirstName, user.LastName, user.KycStatus, user.IsTwoFactorEnabled, user.IsActive, user.ProfileImageUrl });
    }

    private string GenerateJwt(Guid userId, string email, string firstName, string lastName)
    {
        var jwt = _configuration.GetSection("JwtSettings");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["SecretKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, $"{firstName} {lastName}"),
            new Claim(ClaimTypes.Role, "User"),
            new Claim("KycStatus", "Verified"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var token = new JwtSecurityToken(jwt["Issuer"], jwt["Audience"], claims, expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpirationInMinutes"] ?? "120")), signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

public sealed record LoginRequest(string Email, string Password);
public sealed record RegisterRequest(string FirstName, string LastName, string Email, string? PhoneNumber, string? Password);
public sealed record LoginResponse(string Token, Guid UserId, string Email, string FullName, DateTime ExpiresAt);
