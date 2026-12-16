using System.Security.Claims;
using System.Text;
using BlogApi.Dtos.Users;
using BlogApi.Dtos.Users.Auth;
using BlogApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace BlogApi.Services;

// * Ziel:
// E-Mail + Passwort prüfen → bei falschen Daten null
// User + Ablaufzeit → signierter Token
// Token + Ablaufzeit → Antwort für den Client

public class AuthService(UserManager<User> userManager, IConfiguration configuration) : IAuthService
{
    private readonly UserManager<User> _userManager = userManager;
    private readonly IConfiguration _configuration = configuration;

    public async Task<(IdentityResult Result, UserResponseDto? User)> RegisterAsync(RegisterDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            UserName = dto.Email,
            Email = dto.Email,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return (result, null);
        }

        return (result, new UserResponseDto(user.Id, user.Name, user.Email, user.CreatedAt));
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, dto.Password))
        {
            //   E-Mail unbekannt oder Passwort falsch → null → 401 Endpoint
            return null;
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(
            _configuration.GetValue("Jwt:ExpiryMinutes", 60)
        );
        var token = CreateToken(user, expiresAt);

        return new LoginResponseDto(token, expiresAt);
    }

    private string CreateToken(User user, DateTimeOffset expiresAt)
    {
        var key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        var descriptor = new SecurityTokenDescriptor
        {
            // Hannahs Id als Guid → "sub" als Text → dieselbe Guid im Endpoint
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Name, user.Name),
            ]),
            Issuer = _configuration["Jwt:Issuer"],
            Audience = _configuration["Jwt:Audience"],
            Expires = expiresAt.UtcDateTime,
            SigningCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256),
        };

        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
