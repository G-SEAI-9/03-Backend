using BookHub.Events;
using BookHub.Services;

namespace BookHub.Subscribers;

public class DealNotifier
{
    private readonly Func<PriceChangedEventArgs, bool> _filter;

    public DealNotifier(Func<PriceChangedEventArgs, bool> filter)
    {
        _filter = filter;
    }

    public void Subscribe(PricingService pricing)
    {
        // subscribe
        pricing.PriceChanged += OnPriceChanged;
    }

    public void OnPriceChanged(object? sender, PriceChangedEventArgs e)
    {
        // add reaction to price changed event
        // filter when this will be triggerd
        if (!_filter(e))
            return;

        Console.WriteLine($"[DEAL] {e.Book.Title} dropped from {e.OldPrice:F2} to {e.NewPrice:F2}");
    }
}


// * Durchlauf (DealNotifier.OnPriceChanged):
// Briefumschlag `e` kommt rein → _filter(e):
//   false (18 → 21, teurer)    → sofort return (nichts ausgeben)
//   true  (20 → 17, günstiger) → "[DEAL] Dune dropped from 20.00 to 17.00"
