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
    public User User { get; set; } = null!;
}
