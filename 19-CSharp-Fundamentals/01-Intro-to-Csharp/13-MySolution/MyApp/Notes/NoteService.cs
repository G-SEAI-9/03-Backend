// * Ziel (NoteService):
// AddAsync("  buy milk  ") → trimmt zu "buy milk" und ruft _store.SaveAsync("buy milk") auf
// AddAsync("   ")          → wirft ArgumentException und speichert nichts
// CountAsync()             → holt alle Notizen über _store.GetAllAsync() und gibt notes.Count zurück

namespace MyApp;

public class NoteService(INoteStore store)
{
    private readonly INoteStore _store = store;

    public async Task AddAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException("Note cannot be empty.", nameof(text));
        }

        await _store.SaveAsync(text.Trim());
    }

    public async Task<int> CountAsync()
    {
        var notes = await _store.GetAllAsync();
        return notes.Count;
    }
}
