using Microsoft.EntityFrameworkCore;
using STMarket.Server.Data;
using STMarket.Server.Models;

namespace STMarket.Server.Services;

public class PriceHistoryService
{
    private readonly MarketDbContext _db;

    public PriceHistoryService(MarketDbContext db)
    {
        _db = db;
    }

    public async Task SaveSnapshotsAsync(List<PriceSnapshot> snapshots)
    {
        if (snapshots.Count == 0)
            return;

        var recordedAt = DateTime.UtcNow;

        foreach (var snapshot in snapshots)
            snapshot.RecordedAt = recordedAt;

        _db.PriceSnapshots.AddRange(snapshots);
        await _db.SaveChangesAsync();
    }

    public async Task<List<PriceSnapshot>> GetHistoryAsync(
        string itemId,
        DateTime from)
    {
        return await _db.PriceSnapshots
            .Where(x => x.ItemId == itemId && x.RecordedAt >= from)
            .OrderBy(x => x.RecordedAt)
            .ToListAsync();
    }
}
