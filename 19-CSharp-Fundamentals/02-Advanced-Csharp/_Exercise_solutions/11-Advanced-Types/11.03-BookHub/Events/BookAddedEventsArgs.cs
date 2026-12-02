using BookHub.Models;

namespace BookHub.Events;

public sealed class BookAddedEventArgs : EventArgs
{
    public BookAddedEventArgs(Book book, DateTimeOffset occurredAt)
    {
        Book = book;
        OccurredAt = occurredAt;
    }

    public Book Book { get; }
    public DateTimeOffset OccurredAt { get; }
}
