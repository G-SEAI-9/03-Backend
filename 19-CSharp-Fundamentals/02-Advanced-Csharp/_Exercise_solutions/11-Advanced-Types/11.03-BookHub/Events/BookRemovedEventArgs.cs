using BookHub.Models;

namespace BookHub.Events;

public sealed class BookRemovedEventArgs(string isbn, DateTimeOffset occurredAt) : EventArgs
{
    public string Isbn { get; } = isbn;
    public DateTimeOffset OccurredAt { get; } = occurredAt;
}
