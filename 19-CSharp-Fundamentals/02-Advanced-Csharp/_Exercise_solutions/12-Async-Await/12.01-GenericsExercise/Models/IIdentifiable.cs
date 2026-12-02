namespace GenericsExercise.Models;

// * Minimales Interface: Jede Entität im GenericRepository garantiert eine Id.
public interface IIdentifiable
{
    int Id { get; }
}
