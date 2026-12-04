// * Ziel:
// Drei kleine Service-Klassen – jede neue Instanz bekommt beim Erstellen eine eindeutige ID.
// In GET /lifetimes fordern wir JEDEN Typ zweimal an (A und B) und vergleichen die IDs:
// - Gleiche ID = dieselbe Instanz
// - Andere ID  = neue Instanz wurde erstellt

namespace DI.Services;

// Each instance gets its own Guid when it is created.
// Comparing the Guids shows whether two parameters received the same instance.
public class SingletonService
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class ScopedService
{
    public Guid Id { get; } = Guid.NewGuid();
}

public class TransientService
{
    public Guid Id { get; } = Guid.NewGuid();
}

// A singleton that asks for a scoped service in its constructor.
public class GreetingCache(ScopedService scoped)
{
    private readonly ScopedService _scoped = scoped;

    public Guid ScopedId => _scoped.Id;
}
