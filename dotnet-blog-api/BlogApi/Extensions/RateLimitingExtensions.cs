using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace BlogApi.Extensions;

// * Ziel: Alle teilen sich fünf Aufrufe in 20 Sekunden.
// Ab dem sechsten Aufruf im selben Fenster → 429, keine Warteschlange.
public static class ReateLimitingExtensions
{
    public static IServiceCollection AddBlogRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            // 1–5 → weiter zum Handler, 6 → 429, neues Fenster → wieder fünf frei
            options.AddFixedWindowLimiter("fixed", limiter =>
            {
                limiter.PermitLimit = 5;
                limiter.Window = TimeSpan.FromSeconds(20);
                limiter.QueueLimit = 0;
            });

            // * Ziel: Jeder User darf sein Profil fünfmal in 20 Sekunden abrufen.
            // Ada → 5 von 5 verbraucht, Alan → 0 von 5 verbraucht
            options.AddPolicy("per-user", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? httpContext.Connection.RemoteIpAddress?.ToString()
                        ?? "anonymous",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromSeconds(20),
                        QueueLimit = 0,
                    }
                )
            );

            // * Ziel: Bei 429 die empfohlene Wartezeit mitschicken.
            // Wartezeit vorhanden → Retry-After in ganzen Sekunden
            options.OnRejected = (context, cancellationToken) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                {
                    var seconds = Math.Ceiling(retryAfter.TotalSeconds);
                    context.HttpContext.Response.Headers.RetryAfter = seconds.ToString(
                        CultureInfo.InvariantCulture
                    );
                }
                return ValueTask.CompletedTask;
            };
        });

        return services;
    }
}
