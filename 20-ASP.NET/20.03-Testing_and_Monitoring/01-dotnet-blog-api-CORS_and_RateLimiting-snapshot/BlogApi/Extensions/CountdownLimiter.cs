using System.Diagnostics;
using System.Threading.RateLimiting;

namespace BlogApi.Extensions;

// * Ziel: Fünf Aufrufe pro festem Fenster, keine Warteschlange.
// Bei Ablehnung → Restzeit bis genau zu diesem Fensterende.
internal sealed class CountdownLimiter : RateLimiter
{
    private const int Limit = 5;
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(20);
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly Lock _gate = new();
    private TimeSpan _end = Window;
    private int _used;

    protected override RateLimitLease AttemptAcquireCore(int permitCount)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(permitCount, Limit);
        lock (_gate)
        {
            var now = _clock.Elapsed;
            while (now >= _end)
            {
                _end += Window;
                _used = 0;
            }

            if (_used + permitCount > Limit || _used == Limit)
            {
                // 20 s − 15,2 s = 4,8 s → Retry-After: 5
                return new Decision(_end - now);
            }

            _used += permitCount;
            return new Decision(null);
        }
    }

    protected override ValueTask<RateLimitLease> AcquireAsyncCore(
        int permitCount,
        CancellationToken cancellationToken
    ) => ValueTask.FromResult(AttemptAcquireCore(permitCount));

    public override RateLimiterStatistics? GetStatistics() => null;

    public override TimeSpan? IdleDuration
    {
        get
        {
            lock (_gate)
            {
                var now = _clock.Elapsed;
                return now >= _end ? now - _end : null;
            }
        }
    }

    private sealed class Decision(TimeSpan? remaining) : RateLimitLease
    {
        public override bool IsAcquired => remaining is null;

        public override IEnumerable<string> MetadataNames =>
            IsAcquired ? [] : [MetadataName.RetryAfter.Name];

        public override bool TryGetMetadata(string metadataName, out object? metadata)
        {
            metadata = string.Equals(
                metadataName,
                MetadataName.RetryAfter.Name,
                StringComparison.Ordinal
            )
                ? remaining
                : null;
            return metadata is not null;
        }
    }
}
