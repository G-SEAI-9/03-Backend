namespace MyApp;

public class PriceService
{
    public async Task<decimal> GetPriceWithVatAsync(decimal netPrice)
    {
        if (netPrice < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(netPrice), "Price cannot be negative.");
        }

        await Task.Delay(10); // pretend to call a tax service
        return Math.Round(netPrice * 1.19m, 2);
    }
}


// * Ziel:
// Input:  100m  → wartet kurz (simulierter Steuer-Service) → gibt 119m zurück (19 % MwSt.)
// Input:  -1m   → wirft ArgumentOutOfRangeException
