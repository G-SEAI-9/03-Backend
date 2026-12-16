using System.ComponentModel.DataAnnotations;

namespace BlogApi.Dtos.Posts;

// Der Autor kommt aus dem Token
public record CreatePostDto(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [Required, StringLength(10_000, MinimumLength = 1)] string Content
);
