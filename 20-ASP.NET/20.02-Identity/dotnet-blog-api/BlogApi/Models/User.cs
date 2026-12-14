namespace BlogApi.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty; // TEXT NOT NULL
    public string Email { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }

    // Navigation Property: die Posts, die dieser User geschrieben hat
    // bspw. `user.Posts.Count`
    public List<Post> Posts { get; set; } = [];
}
