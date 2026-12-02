namespace GenericsExercise.Models;

public class BlogPost : IIdentifiable
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Likes { get; set; }

    public override string ToString()
    {
        return $"{Id}: {Title} [Likes: {Likes}]";
    }
}
