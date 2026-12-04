public class GreetingService : IGreetingService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GreetingService> _logger;

    // Both parameters are built-in services that ASP.NET Core registers for us.
    public GreetingService(IConfiguration configuration, ILogger<GreetingService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public string Greet(string name)
    {
        var greeting = _configuration["Greeting"] ?? "Hello";
        _logger.LogInformation("Greeting {Name}", name);
        _logger.LogError("AAAAAAAAAAAH");
        return $"{greeting}, {name}!";
    }
}
