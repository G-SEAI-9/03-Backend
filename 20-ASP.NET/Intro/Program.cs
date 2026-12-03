var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<TimeService>();

var app = builder.Build();

// Read config values
string appName = builder.Configuration["AppName"] ?? "Default App";
string greeting = builder.Configuration["Greeting"] ?? "Hi";

// * Ziel (Ablauf im Terminal bei GET /config):
// 1. Handling request: /config    ← Hinweg (vor next)
// 2. in config                    ← Endpoint /config läuft
// 3. Finished handling request.   ← Rückweg (nach next)

app.Use(
    async (context, next) =>
    {
        Console.WriteLine($"Handling request: {context.Request.Path}");
        await next.Invoke();
        Console.WriteLine("Finished handling request.");
        Console.WriteLine($"{context.Response.StatusCode}");
    }
);

app.UseStaticFiles();

app.MapGet(
    "/config",
    () =>
    {
        Console.WriteLine("in config");
        return $"{appName} says: {greeting}";
    }
);

app.MapGet("/user", () => "Salut Guest!");

app.MapGet("/time", (TimeService ts) => ts.Now());

// Endpoint = HTTP-Methode + Pfad
// Beispiele: GET /users | POST /users | PUT /users/{id} | DELETE /comments/{id}

app.Run();

// # Dependency Injection (DI)

public class TimeService
{
    public string Now() => DateTime.Now.ToString("T");
}
