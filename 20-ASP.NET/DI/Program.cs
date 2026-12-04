using DI.Dtos.Users;
using DI.Services;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IUserService, UserService>();
builder.Services.AddSingleton<PostService>();

// * AddSingleton – eine Instanz, solange die App läuft
// * AddScoped    – eine Instanz pro HTTP-Anfrage (später z. B. DB-Verbindung)
// * AddTransient – eine neue Instanz bei jedem einzelnen Anfordern

builder.Services.AddSingleton<SingletonService>();
builder.Services.AddScoped<ScopedService>();
builder.Services.AddTransient<TransientService>();

// Lebensdauer-Regel (Wer darf wen anfordern?):
// - Singleton → nur andere Singletons
// - Scoped    → Scoped & Singleton
// - Transient → alles (Transient, Scoped & Singleton)

// builder.Services.AddSingleton<GreetingCache>(); // singleton -> scoped: a captive dependency

builder.Services.AddSingleton<IGreetingService, GreetingService>();

var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/users", GetAllUsers);

// Each service type is asked for twice in the same request.
#pragma warning disable RDG004 // Unable to resolve anonymous type
app.MapGet(
    "/lifetimes",
    (
        SingletonService singletonA,
        SingletonService singletonB,
        ScopedService scopedA,
        ScopedService scopedB,
        TransientService transientA,
        TransientService transientB
    ) =>
        new
        {
            Singleton = new[] { singletonA.Id, singletonB.Id },
            Scoped = new[] { scopedA.Id, scopedB.Id },
            Transient = new[] { transientA.Id, transientB.Id },
        }
);
#pragma warning restore RDG004 // Unable to resolve anonymous type

// app.MapGet("/captive", (GreetingCache cache) => cache.ScopedId);

app.MapGet("/greet/{name}", (string name, IGreetingService greetings) => greetings.Greet(name));

#pragma warning disable RDG004 // Unable to resolve anonymous type
app.MapGet(
    "/environment",
    (IWebHostEnvironment env) => new { env.EnvironmentName, env.ApplicationName }
);
#pragma warning restore RDG004 // Unable to resolve anonymous type

app.Run();

// The services are injected as handler parameters.
static async Task<Ok<IReadOnlyList<UserResponseDto>>> GetAllUsers(IUserService userService)
{
    return TypedResults.Ok(await userService.GetAllAsync());
}


// var storage = new Storage();
// var transactionService = new TransactionService(storage);

// class TransactionService(Storage storage)
// {
//     private readonly Storage _storage = storage;
// }

// class Storage { };

// * Ziel (Ordnerstruktur für unser Beispiel):
// Services/IUserService.cs → Vertrag (Interface) für alle User-Operationen
// Services/UserService.cs  → konkrete Klasse, die IUserService implementiert
// Models/User.cs           → internes Datenmodell
// Dtos/Users/              → CreateUserDto, UpdateUserDto, UserResponseDto
