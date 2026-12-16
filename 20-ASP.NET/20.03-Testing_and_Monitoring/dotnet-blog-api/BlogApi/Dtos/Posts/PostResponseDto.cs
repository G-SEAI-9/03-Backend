namespace BlogApi.Dtos.Posts;

public record PostResponseDto(
    Guid Id,
    Guid UserId,
    string AuthorName,
    // User Author, // besser via DTO, anstatt Entity
    string Title,
    string Content,
    DateTimeOffset PublishedAt
);


// public record AuthorDto(Guid Id, string Name);
