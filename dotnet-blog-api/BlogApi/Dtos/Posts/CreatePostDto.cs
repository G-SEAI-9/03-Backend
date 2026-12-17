using System.ComponentModel.DataAnnotations;

namespace BlogApi.Dtos.Posts;

// Der Autor kommt aus dem Token
public record CreatePostDto(
    [property: Required, StringLength(200, MinimumLength = 1)] string Title,
    [property: Required, StringLength(10_000, MinimumLength = 1)] string Content
);


// using System.ComponentModel.DataAnnotations;

// public record CreatePostDto
// {
//     // Properties
//     [Required, StringLength(200, MinimumLength = 1)]
//     public string Title { get; init; }

//     [Required, StringLength(10_000, MinimumLength = 1)]
//     public string Content { get; init; }

//     // Konstruktor mit Parametern
//     public CreatePostDto(string Title, string Content)
//     {
//         this.Title = Title;
//         this.Content = Content;
//     }
// }
