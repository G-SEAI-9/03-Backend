namespace BlogApi.Models;

public class Post
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset PublishedAt { get; init; }

    // Foreign Key zum Autor
    public Guid UserId { get; set; }

    // Navigation Property zum Autor
    // Sie ist er null & wird dann von EF Core befüllt
    // sobald eine Query den Autor mitlädt. `null!` verhindert nur die Compiler-Warnung
    // ,bspw. über `post.User.Name`
    public User User { get; set; } = null!;
}
