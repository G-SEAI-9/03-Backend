using System.Diagnostics;

public class TimingFilter : IEndpointFilter
{
    private readonly ILogger<TimingFilter> _logger;

    public TimingFilter(ILogger<TimingFilter> logger)
    {
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var stopwatch = Stopwatch.StartNew();

        var result = await next(context); // runs the handler

        _logger.LogInformation(
            "{Path} took {Elapsed} ms",
            context.HttpContext.Request.Path,
            stopwatch.ElapsedMilliseconds
        );

        return result;
    }
}
