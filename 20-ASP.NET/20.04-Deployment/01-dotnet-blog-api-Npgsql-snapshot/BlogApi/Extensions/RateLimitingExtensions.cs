using System.Globalization;
using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;

namespace BlogApi.Extensions;

public static class ReateLimitingExtensions
{
    public static IServiceCollection AddBlogRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy("fixed", _ =>
                RateLimitPartition.Get("posts", _ => new CountdownLimiter())
            );

            options.AddPolicy("per-user", httpContext =>
                RateLimitPartition.Get(
                    partitionKey: httpContext.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? httpContext.Connection.RemoteIpAddress?.ToString()
                        ?? "anonymous",
                    factory: _ => new CountdownLimiter()
                )
            );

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
