using Microsoft.AspNetCore.Diagnostics;

namespace BudgetApi.Errors;

// * Zentrales Fehler-Netz: Erwartete 4xx-Fehler zeigen exception.Message im Feld detail, unerwartete 500er halten Interna geheim.
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger
    )
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var (statusCode, title) = exception switch
        {
            // Vom Framework geworfen bei kaputtem JSON, unbekanntem Enum-Wert oder fehlendem Pflicht-Query-Parameter.
            BadHttpRequestException badRequest => (badRequest.StatusCode, "Bad request"),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred"),
        };

        // ! Seit .NET 10 loggt ASP.NET abgefangene Exceptions nicht mehr selbst, sobald TryHandleAsync true zurückgibt – daher 500er hier selbst loggen.
        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Unhandled exception for {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path
            );
        }

        httpContext.Response.StatusCode = statusCode;

        return await _problemDetailsService.TryWriteAsync(
            new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails =
                {
                    Status = statusCode,
                    Title = title,
                    Detail =
                        statusCode == StatusCodes.Status500InternalServerError
                            ? null
                            : exception.Message,
                },
            }
        );
    }
}
