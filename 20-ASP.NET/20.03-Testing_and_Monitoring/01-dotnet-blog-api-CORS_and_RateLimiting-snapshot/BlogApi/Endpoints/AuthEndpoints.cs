using System.Security.Claims;
using BlogApi.Dtos.Users;
using BlogApi.Dtos.Users.Auth;
using BlogApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BlogApi.Endpoints;

// Login → Token und Ablaufzeit oder 401
// Mein Profil → User aus der Datenbank oder 404
// Profil ohne gültigen Token → 401 vor dem Handler
public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group
            .MapPost("/register", Register) // POST /auth/register
            .WithName("Register")
            .WithSummary("Create a user account with a password");

        group
            .MapPost("/login", Login)
            .WithName("Login")
            .WithSummary("Exchange an email and password for a JWT")
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group
            .MapGet("/me", GetCurrentUser)
            .RequireAuthorization()
            .RequireRateLimiting("per-user")
            .WithName("GetCurrentUser")
            .WithSummary("Get the user that owns the token")
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return group;
    }

    private static async Task<Results<Created<UserResponseDto>, ValidationProblem>> Register(
        RegisterDto dto,
        IAuthService authService
    )
    {
        var (result, user) = await authService.RegisterAsync(dto);

        if (!result.Succeeded || user is null)
        {
            // Turn Identity's errors (weak password, email already taken, ...) into a 400 ValidationProblem.
            // z. B. 2 Errors → { "DuplicateUserName": ["…"], "DuplicateEmail": ["…"] }
            var errors = result
                .Errors.GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            return TypedResults.ValidationProblem(errors);
        }

        return TypedResults.Created($"/users/{user.Id}", user);
    }

    private static async Task<Results<Ok<LoginResponseDto>, UnauthorizedHttpResult>> Login(
        LoginDto dto,
        IAuthService authService
    )
    {
        var response = await authService.LoginAsync(dto);
        return response is null ? TypedResults.Unauthorized() : TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<UserResponseDto>, NotFound>> GetCurrentUser(
        ClaimsPrincipal user,
        IUserService userService
    )
    {
        // var id = ClaimsPrincipalExtensions.GetUserId(user);
        var currentUser = await userService.GetByIdAsync(user.GetUserId());
        return currentUser is null ? TypedResults.NotFound() : TypedResults.Ok(currentUser);
    }
}
