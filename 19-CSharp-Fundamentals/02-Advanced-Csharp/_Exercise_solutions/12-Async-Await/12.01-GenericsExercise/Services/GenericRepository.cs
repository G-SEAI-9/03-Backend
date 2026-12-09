using GenericsExercise.Models;

namespace GenericsExercise.Services;

// Antwort auf die Aufgabenfrage zu "where T : class, IIdentifiable":
// 1. "class" erlaubt "return null;" in GetById (ohne class könnte T ein Value Type wie int sein, der kein null kennt).
// 2. "IIdentifiable" garantiert dem Compiler, dass jedes T eine Id-Property besitzt – sonst kompiliert item.Id in Add und Update nicht.
// * Ein Constraint schränkt erlaubte Typen ein und gibt dem Compiler Garantien, was wir innerhalb der Klasse mit T tun dürfen.
public class GenericRepository<T>
    where T : class, IIdentifiable
{
    private readonly Dictionary<int, T> _items = [];

    public void Add(T item)
    {
        // ! Ohne ContainsKey würde _items[item.Id] = item einen vorhandenen Eintrag still überschreiben.
        if (_items.ContainsKey(item.Id))
        {
            throw new InvalidOperationException($"Ein Eintrag mit Id {item.Id} existiert bereits.");
        }

        _items[item.Id] = item;
    }

    public T? GetById(int id)
    {
        if (_items.TryGetValue(id, out T? item))
        {
            return item;
        }

        // ? Warum braucht "return null;" das "where T : class" am Klassenkopf?
        // Ohne Constraint könnte T ein Value Type (wie int) sein, der kein null kennt – der Compiler meldet sonst CS0403.
        return null;
    }

    public bool Update(T item)
    {
        if (!_items.ContainsKey(item.Id))
        {
            return false;
        }

        _items[item.Id] = item;
        return true;
    }

    public bool Delete(int id)
    {
        return _items.Remove(id);
    }

    public IEnumerable<T> GetAll()
    {
        return _items.Values;
    }
}
