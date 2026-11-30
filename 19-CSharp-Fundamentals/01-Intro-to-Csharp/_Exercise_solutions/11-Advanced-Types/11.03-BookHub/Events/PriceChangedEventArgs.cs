using BookHub.Models;

namespace BookHub.Events;

public sealed class PriceChangedEventArgs(
    Book book,
    decimal oldPrice,
    decimal newPrice,
    DateTimeOffset occuredAt
) : EventArgs
{
    public Book Book { get; } = book;
    public decimal OldPrice { get; } = oldPrice;
    public decimal NewPrice { get; } = newPrice;
    public DateTimeOffset OccurredAt { get; } = occuredAt;
}
