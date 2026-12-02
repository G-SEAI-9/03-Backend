namespace GenericsExercise.Models;

// * Durch ": IIdentifiable" erfüllt Employee den Constraint von GenericRepository<T>.
public class Employee : IIdentifiable
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;

    public override string ToString()
    {
        return $"{Id}: {Name} ({Department})";
    }
}
