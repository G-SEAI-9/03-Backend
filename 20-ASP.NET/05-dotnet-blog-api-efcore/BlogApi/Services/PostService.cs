using BlogApi.Data;
using BlogApi.Dtos.Posts;
using BlogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.Services;

// Keeps posts in memory. The data is lost when the app stops.
public class PostService(ApplicationDbContext db) : IPostService
{
    private readonly ApplicationDbContext _db = db;

    public async Task<IReadOnlyList<PostResponseDto>> GetAllAsync(string? search)
    {
        var query = _db.Posts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Title.Contains(search) || p.Content.Contains(search));
        }

        return await query
            .OrderByDescending(p => p.PublishedAt)
            .Select(p => new PostResponseDto(
                p.Id,
                p.UserId,
                AuthorName: p.User.Name,
                p.Title,
                p.Content,
                p.PublishedAt
            ))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<PostResponseDto>> GetByUserAsync(Guid userId)
    {
        return await _db
            .Posts.AsNoTracking()
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.PublishedAt)
            .Select(p => new PostResponseDto(
                p.Id,
                p.UserId,
                p.User.Name,
                p.Title,
                p.Content,
                p.PublishedAt
            ))
            .ToListAsync();
    }

    public async Task<PostResponseDto?> GetByIdAsync(Guid id)
    {
        return await _db
            .Posts.AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PostResponseDto(
                p.Id,
                p.UserId,
                p.User.Name,
                p.Title,
                p.Content,
                p.PublishedAt
            ))
            .FirstOrDefaultAsync(); // ersten Treffer oder `null` zurückgeben
    }

    // Returns null when the author does not exist.
    public async Task<PostResponseDto?> CreateAsync(CreatePostDto dto)
    {
        // Validation has already checked that UserId is present.
        var user = await _db.Users.FindAsync(dto.UserId!.Value);

        if (user is null)
        {
            return null;
        }

        var post = new Post
        {
            Id = Guid.NewGuid(),
            User = user,
            Title = dto.Title,
            Content = dto.Content,
            PublishedAt = DateTimeOffset.UtcNow,
        };

        _db.Posts.Add(post);
        await _db.SaveChangesAsync(); // sql: INSERT

        return ToDto(post);
    }

    public async Task<PostResponseDto?> UpdateAsync(Guid id, UpdatePostDto dto)
    {
        var post = await _db
            .Posts.Include(post => post.User)
            .FirstOrDefaultAsync(post => post.Id == id);

        if (post is null)
        {
            return null;
        }

        post.Title = dto.Title;
        post.Content = dto.Content;

        await _db.SaveChangesAsync();

        return ToDto(post);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var post = await _db.Posts.FindAsync(id);

        if (post is null)
        {
            return false;
        }
        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();
        return true;
    }

    // Erwarter, dass post.User geladen ist.
    private static PostResponseDto ToDto(Post post) =>
        new(post.Id, post.UserId, post.User.Name, post.Title, post.Content, post.PublishedAt);
}
