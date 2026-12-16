namespace BlogApi.Dtos.Users.Auth;

public record LoginResponseDto(string Token, DateTimeOffset ExpiresAt);
