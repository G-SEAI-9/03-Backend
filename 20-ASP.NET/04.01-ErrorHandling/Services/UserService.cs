using System.Collections.Concurrent;

public class UserService
{
    private readonly ConcurrentDictionary<Guid, User> _users = new();

    public Task<bool> ExistsAsync(Guid id) => Task.FromResult(_users.ContainsKey(id));
}
