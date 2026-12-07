using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.MapPost(
    "/entries",
    (CreateEntryDto dto) =>
    {
        var entry = new JournalEntry
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        return TypedResults.Created($"/entries/{entry.Id}", entry);
    }
);

app.MapGet(
    "/entries/{take:int?}",
    ([Range(1, 50)] int take = 10) => TypedResults.Ok(new { Take = take })
);

app.MapPost(
    "/posts",
    (CreatePostDto dto) =>
    {
        var post = new Post
        {
            Id = Guid.NewGuid(),
            UserId = dto.UserId!.Value,
            Title = dto.Title,
            Content = dto.Content,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        return TypedResults.Created($"/entries/{post.Id}", post);
    }
);

app.MapPost("/posts2", CreatePost);

var usersGroup = app.MapGroup("/users").AddEndpointFilter<RejectEmptyIdFilter>();

usersGroup.MapGet("/{id:guid}", (Guid id) => TypedResults.Ok(new { ID = id }));

usersGroup.MapGet("/test", () => TypedResults.Ok("testing"));

var commentsGroup = app.MapGroup("/comments").AddEndpointFilter<TimingFilter>();

commentsGroup.MapGet(
    "/",
    async () =>
    {
        await Task.Delay(200);
        return TypedResults.Ok("Hello world");
    }
);

app.Run();

// Eingabe: gültiger Post-Body mit unbekannter User-ID
// Service findet keinen User → 400 mit Fehler unter "UserId" (gleiches Fehlerformat wie eben)
// Service findet User        → 201 Created mit dem neuen Post
static Results<Created<Post>, ValidationProblem> CreatePost(CreatePostDto dto)
{
    Post? post = null;

    if (post is null)
    {
        return TypedResults.ValidationProblem(
            new Dictionary<string, string[]>
            {
                ["UserId"] = [$"No user exists with the id '{dto.UserId}'."],
            }
        );
    }

    return TypedResults.Created($"/posts/{post.Id}", post);
}

// Endpoint-Filters:
// - Request mit leerer GUID (0000-0000-...) → 400 Validation-Fehler unter "id"
// - Request mit echter GUID                   → geht weiter zum Handler
// - Request auf Route ohne `id` (z. B. /test) → geht weiter zum Handler
