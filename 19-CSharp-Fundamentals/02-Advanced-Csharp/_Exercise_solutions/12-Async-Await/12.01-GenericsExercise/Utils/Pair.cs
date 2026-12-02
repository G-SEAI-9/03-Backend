namespace GenericsExercise.Utils;

// * Generics können mehrere Typparameter haben – hier T1 und T2 für zwei beliebige Typen.
public class Pair<T1, T2>
{
    public T1 First { get; }
    public T2 Second { get; }

    public Pair(T1 first, T2 second)
    {
        First = first;
        Second = second;
    }

    // Durch die Methode Deconstruct mit out-Parametern funktioniert "var (number, word) = pair;".
    public void Deconstruct(out T1 first, out T2 second)
    {
        first = First;
        second = Second;
    }

    public override string ToString()
    {
        return $"({First}, {Second})";
    }
}
