using MyApp;

public class FakeNoteStore : INoteStore
{
    public List<string> Saved { get; } = [];

    public Task SaveAsync(string note)
    {
        Saved.Add(note);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<string>> GetAllAsync()
    {
        return Task.FromResult<IReadOnlyList<string>>(Saved);
    }
}
