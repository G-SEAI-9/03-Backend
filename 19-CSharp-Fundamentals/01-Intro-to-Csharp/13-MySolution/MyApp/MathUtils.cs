// * LINQ Average:
// Input:  null      → wirft ArgumentNullException
// Input:  []        → wirft ArgumentException ("Sequence is empty")
// Input:  [2, 4, 6] → gibt 4.0 zurück

namespace MyApp;

public static class MathUtils
{
    public static double Average(IEnumerable<int> values)
    {
        var list = values?.ToList() ?? throw new ArgumentNullException(nameof(values));
        // null → throw ArgumentNullException("values")

        if (list.Count == 0)
            throw new ArgumentException("Sequence is empty", nameof(values));
        return list.Average();
    }
}
