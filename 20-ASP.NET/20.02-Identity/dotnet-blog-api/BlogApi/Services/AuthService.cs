using BlogApi.Dtos.Users;
using BlogApi.Dtos.Users.Auth;
using BlogApi.Models;
using Microsoft.AspNetCore.Identity;

namespace BlogApi.Services;

public class AuthService(UserManager<User> userManager) : IAuthService
{
    private readonly UserManager<User> _userManager = userManager;

    public async Task<(IdentityResult Result, UserResponseDto? User)> RegisterAsync(RegisterDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            UserName = dto.Email,
            Email = dto.Email,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        // UserManager checks the password rules, hashes the password and saves the user.
        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            return (result, null);
        }

        return (result, new UserResponseDto(user.Id, user.Name, user.Email, user.CreatedAt));
    }
}
