using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton<UserService>();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

app.UseStatusCodePages();

app.MapPost(
    "/posts",
    (CreatePostDto dto) =>
    {
        var newPost = new Post
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Content = dto.Content,
        };

        return TypedResults.Ok(newPost);
    }
);

app.MapGet(
    "/users/exist/{id:guid}",
    async Task<Results<Ok<string>, NotFound>> (Guid id, UserService userService) =>
    {
        var userExists = await userService.ExistsAsync(id);

        if (!userExists)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok("user exists");
    }
);

// * Simuliert z.B. "if (emailExists)" im UserService
app.MapGet(
    "/custom-exception",
    () =>
    {
        throw new ConflictException("Conflict");
    }
);

app.MapGet(
    "/server-error",
    () =>
    {
        throw new InvalidOperationException("Something went wrong inside the app.");
    }
);

app.Run();
