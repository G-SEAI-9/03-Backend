using BookHub.Events;
using BookHub.Services;

namespace BookHub.Subscribers;

public class ConsoleLogger
{
    public void Subscribe(CatalogService catalog, PricingService pricing)
    {
        // subscribe to event handlers
        catalog.BookAdded += OnBookAdded;
        catalog.BookRemoved += OnBookRemoved;
        pricing.PriceChanged += OnPriceChanged;
    }

    // add reaction for book added event
    public void OnBookAdded(object? sender, BookAddedEventArgs e)
    {
        // [LOG 14:05:12] Added: Dune (9780441172719) at 20.00
        Console.WriteLine(
            $"[LOG {e.OccurredAt:HH:mm:ss}] Added: {e.Book.Title} ({e.Book.Isbn}) at {e.Book.Price:F2}"
        );
    }

    // add reaction for book removed event
    public void OnBookRemoved(object? sender, BookRemovedEventArgs e)
    {
        // [LOG 14:05:12] Removed: 9780441569595
        Console.WriteLine($"[LOG {e.OccurredAt:HH:mm:ss}] Removed: {e.Isbn}");
    }

    // add reaction for price changed event
    public void OnPriceChanged(object? sender, PriceChangedEventArgs e)
    {
        // [LOG 14:05:12] Price changed: Dune 20.00 -> 17.00
        Console.WriteLine(
            $"[LOG {e.OccurredAt:HH:mm:ss}] Price changed: {e.Book.Title} {e.OldPrice:F2} → {e.NewPrice:F2} "
        );
    }

    public void Unsubscribe(CatalogService catalog, PricingService pricing)
    {
        // unsubscribe from event handlers
        catalog.BookAdded -= OnBookAdded;
        catalog.BookRemoved -= OnBookRemoved;
        pricing.PriceChanged -= OnPriceChanged;
    }
}
