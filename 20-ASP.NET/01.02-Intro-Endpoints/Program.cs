using Intro.Endpoints;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Dependency Injection
builder.Services.AddSingleton<TimeService>();

var app = builder.Build();

// // Read config values
// string appName = builder.Configuration["AppName"] ?? "Default App";
// string greeting = builder.Configuration["Greeting"] ?? "Hi";

// * Ziel (Ablauf im Terminal bei GET /config):
// 1. Handling request: /config    ← Hinweg (vor next)
// 2. in config                    ← Endpoint /config läuft
// 3. Finished handling request.   ← Rückweg (nach next)

// app.Use(
//     async (context, next) =>
//     {
//         Console.WriteLine($"Handling request: {context.Request.Path}");
//         await next();
//         Console.WriteLine("Finished handling request.");
//     }
// );

// app.UseStaticFiles();

// app.MapGet(
//     "/config",
//     () =>
//     {
//         Console.WriteLine("in config");
//         return $"{appName} says: {greeting}";
//     }
// );

// app.MapGet("/user", () => "Salut Guest!");

// app.MapGet("/time", (TimeService ts) => ts.Now());

// Endpoint = HTTP-Methode + Pfad
// Beispiele: GET /users | POST /users | PUT /users/{id} | DELETE /comments/{id}
// List<User> users =
// [
//     new User(Id: 1, Name: "Alice"),
//     new User(Id: 2, Name: "Karl"),
//     new User(Id: 3, Name: "Jane"),
// ];

// List<Post> posts = [new Post(1, "First"), new Post(2, "Second"), new Post(3, "Third")];

// app.MapGet(
//     "/users",
//     ([FromServices] TimeService ts) =>
//     {
//         Console.WriteLine($"{ts.Now()}");
//         ts.BeCool();
//         ts.AddStuff();
//         return users;
//     }
// );

// // JS: /users/:id
// // * Parameter Binding:
// // Request: GET /users/1  →  Route "/users/{id}"  →  int id = 1

// app.MapGet(
//     "/users/{id:int}",
//     ([FromRoute] int id) =>
//     {
//         Console.WriteLine($"Id: {id}");
//         return users.FirstOrDefault(u => u.Id == id);
//     }
// );

// app.MapPost(
//     "/users",
//     ([FromBody] UserRequestDto dto, [FromHeader] string custom) =>
//     {
//         Console.WriteLine($"{custom}");

//         users.Add(new User(users.Count + 1, dto.Name));
//         return users;
//     }
// );

// // * Query String:
// // GET /users/search?name=karl  →  [FromQuery] string? name = "karl"
// app.MapGet(
//     "/users/search",
//     ([FromQuery] string? name) =>
//     {
//         return users.Where(u => string.Equals(u.Name, name, StringComparison.OrdinalIgnoreCase));
//     }
// );

// app.MapGet("/posts", () => TypedResults.Ok(posts));

// // * Ziel (GET /posts/{id:int}):
// // GET /posts/1   → 200 OK        + PostResponseDto { id: 1, title: "First" }
// // GET /posts/12  → 404 Not Found (leerer Body)

// // * Signatur:
// // Input:  int id                                  (aus Route /posts/{id:int})
// // Output: Results<Ok<PostResponseDto>, NotFound>  (wie TS Union: Ok<PostResponseDto> | NotFound)
// //         ├── Ok<PostResponseDto>                 → 200 OK + JSON
// //         └── NotFound                            → 404 Not Found

// // Results.Ok()

// app.MapGet(
//     "/posts/{id:int}",
//     Results<Ok<PostResponseDto>, NotFound> (int id) =>
//     {
//         Post? post = posts.FirstOrDefault(p => p.Id == id);

//         if (post is null)
//         {
//             return TypedResults.NotFound();
//         }
//         else
//         {
//             return TypedResults.Ok(new PostResponseDto(post.Id, post.Title));
//         }
//     }
// );

// // * Ziel (POST /posts):
// // Request:  POST /posts  mit Body { "Title": "Fourth" }
// // Response: 201 Created, Header `Location: /posts/4`, Body { "id": 4, "title": "Fourth" }
// app.MapPost(
//     "/posts",
//     (PostRequestDto postDto) =>
//     {
//         Post newPost = new(posts.Count + 1, postDto.Title);
//         posts.Add(newPost);

//         return TypedResults.Created($"/posts/{newPost.Id}", newPost);
//     }
// );

// app.MapGet(
//     "/slow",
//     async Task<Ok<string>> () =>
//     {
//         await Task.Delay(100);
//         return TypedResults.Ok("Done");
//     }
// );

// app.MapPut(
//     "/posts/{id:int}",
//     (int id, PostUpdateDto dto) => {
//         // Update-Logik für den Post mit dieser ID
//     }
// );

// app.MapDelete(
//     "/posts/{id:int}",
//     (int id) => {
//         // Delete-Logik für den Post mit dieser ID
//     }
// );

// var api = app.MapGroup("/api");

// api.MapGet("/users", () => TypedResults.Ok(users));

app.MapUserEndpoints();

app.Run();

public class TimeService : ICool
{
    public string Now() => DateTime.Now.ToString("T");

    public void BeCool()
    {
        Console.WriteLine($"I am cool");
    }
}

interface ICool
{
    void BeCool();
}

static class Extension
{
    public static void AddStuff(this ICool x)
    {
        x.BeCool();
        Console.WriteLine($"yaaaaays");
    }
}

// # Models & DTOs
record User(int Id, string Name);

record UserRequestDto(string Name);

record Post(int Id, string Title);

record PostRequestDto(string Title);

record PostResponseDto(int Id, string Title);

record PostUpdateDto(string? Title);
