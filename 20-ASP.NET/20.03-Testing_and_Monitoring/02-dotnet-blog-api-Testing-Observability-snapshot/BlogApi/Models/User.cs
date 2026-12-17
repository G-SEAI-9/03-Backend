using Microsoft.AspNetCore.Identity;

namespace BlogApi.Models;

public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty; // TEXT NOT NULL
    public DateTimeOffset CreatedAt { get; init; }

    // Navigation Property: die Posts, die dieser User geschrieben hat
    // bspw. `user.Posts.Count`
    public List<Post> Posts { get; set; } = [];
}
