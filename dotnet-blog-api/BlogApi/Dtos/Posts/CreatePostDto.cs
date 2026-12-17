using System.ComponentModel.DataAnnotations;

namespace BlogApi.Dtos.Posts;

// Der Autor kommt aus dem Token
public record CreatePostDto(
    [property: Required, StringLength(200, MinimumLength = 1)] string Title,
    [property: Required, StringLength(10_000, MinimumLength = 1)] string Content
);
