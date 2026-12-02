namespace GenericsExercise.Models;

// * IComparable<Person> legt fest, wie zwei Person-Objekte verglichen werden (hier nach Age).
// Erst damit akzeptiert FindMax<T> (mit where T : IComparable<T>) eine List<Person>.
public class Person : IComparable<Person>
{
    public string Name { get; init; } = "";
    public int Age { get; init; }

    // Negativ: diese Person kommt vor other. 0: gleich alt. Positiv: diese Person kommt nach other.
    public int CompareTo(Person? other)
    {
        if (other is null)
        {
            return 1;
        }

        return Age.CompareTo(other.Age);
    }

    public override string ToString()
    {
        return $"{Name} ({Age})";
    }
}
