using BlogApi.Dtos.Users;
using BlogApi.Dtos.Users.Auth;
using BlogApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BlogApi.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group
            .MapPost("/register", Register) // POST /auth/register
            .WithName("Register")
            .WithSummary("Create a user account with a password");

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
}
