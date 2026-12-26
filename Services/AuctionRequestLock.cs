namespace STMarket.Server.Services;

public class AuctionRequestLock
{
    private readonly Dictionary<string, SemaphoreSlim> _locks = new();
    private readonly object _sync = new();

    public SemaphoreSlim GetLock(string itemId)
    {
        lock (_sync)
        {
            if (!_locks.TryGetValue(itemId, out var semaphore))
            {
                semaphore = new SemaphoreSlim(1, 1);
                _locks[itemId] = semaphore;
            }

            return semaphore;
        }
    }
}
