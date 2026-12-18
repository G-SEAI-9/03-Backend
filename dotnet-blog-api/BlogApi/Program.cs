using System.Text;
using BlogApi.Data;
using BlogApi.Endpoints;
using BlogApi.Errors;
using BlogApi.Extensions;
using BlogApi.Models;
using BlogApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Validates DataAnnotations on endpoint parameters (the DTOs) before the handler runs.
// An invalid request gets a 400 response with the errors in ProblemDetails format.
builder.Services.AddValidation();

// Error responses use the ProblemDetails format (RFC 9457).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// builder.Services.AddDbContext<ApplicationDbContext>(options =>
//     options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))
// );
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AddIdentityCore registers UserManager<User>, the password hasher and the validators.
// It does not add cookie sign-in or UI, which a JSON API does not need.
builder
    .Services.AddIdentityCore<User>(options =>
    {
        // Registration uses the email as the user name, so emails must be unique.
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.Configure<PasswordHasherOptions>(options => options.IterationCount = 220_000);

// Bearer-Token prüfen → Wer stellt die Anfrage?
// Für geschützte Routen prüfen → Darf der User das?
builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        var key = builder.Configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Jwt:Key is not configured.");

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

            ValidAlgorithms = [SecurityAlgorithms.HmacSha256],

            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Generates an OpenAPI document that describes every endpoint.
builder.Services.AddOpenApi();
builder.Services.AddBlogRateLimiting();

// * Ziel: React auf Port 5173 darf Antworten der Blog API lesen.
// Andere Origin → keine Freigabe für den Browser.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Retry-After")
    );
});

builder
    .Services.AddHealthChecks()
    .AddCheck("Blog API", () => HealthCheckResult.Healthy("Api is running"));

var app = builder.Build();

// Only expose the API documentation while developing.
if (app.Environment.IsDevelopment())
{
    // The OpenAPI document: /openapi/v1.json
    app.MapOpenApi();

    // Interactive API reference built from that document: /scalar
    app.MapScalarApiReference();

    // The DbContext is scoped, and no request is running yet, so create a scope by hand.
    // The scope and the DbContext are disposed at the end of this block.
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

    // Offene Migrationen anwenden, dann Demo-Daten ergänzen, falls es noch keine User gibt.
    // Nur in Development. In Production brauchen wir dafür einen separaten Migrationsschritt.
    await db.Database.MigrateAsync(); // `dotnet ef database update`
    await DbSeeder.SeedAsync(db, userManager);
}

// Catches exceptions thrown later in the pipeline and passes them to GlobalExceptionHandler.
app.UseExceptionHandler();

// Adds a ProblemDetails body to error responses that have none, such as a plain 404.
app.UseStatusCodePages();

app.UseCors("Frontend");
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

// * Ziel: Gesamtstatus und alle Checks als JSON zurückgeben.
// Pro Check → Name, Status, Beschreibung und Dauer.
app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        ResponseWriter = async (context, report) =>
        {
            await context.Response.WriteAsJsonAsync(
                new
                {
                    status = report.Status.ToString(),
                    checks = report.Entries.Select(entry => new
                    {
                        name = entry.Key,
                        status = entry.Value.Status.ToString(),
                        description = entry.Value.Description,
                        duration = entry.Value.Duration,
                    }),
                }
            );
        },
    }
);

app.MapUserEndpoints();
app.MapPostEndpoints();
app.MapAuthEndpoints();

app.Run();
