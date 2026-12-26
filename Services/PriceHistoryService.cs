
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

    public async Task SaveSnapshotsAsync(
        List<PriceSnapshot> snapshots)
    {
        if (snapshots.Count == 0)
            return;

        var recordedAt = DateTime.UtcNow;

        foreach (var snapshot in snapshots)
        {
            snapshot.RecordedAt = recordedAt;
        }

        _db.PriceSnapshots.AddRange(snapshots);

        await _db.SaveChangesAsync();
    }

    public async Task<List<PriceSnapshot>> GetHistoryAsync(
        string itemId,
        DateTime from)
    {
        return await _db.PriceSnapshots
            .Where(x => x.ItemId == itemId &&
                        x.RecordedAt >= from)
            .OrderBy(x => x.RecordedAt)
            .ToListAsync();
    }

    public async Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(
        string itemId,
        DateTime from)
    {
        var snapshots = await _db.PriceSnapshots
            .Where(x => x.ItemId == itemId &&
                        x.RecordedAt >= from &&
                        x.Price > 0)
            .Select(x => new
            {
                x.RecordedAt,
                x.Price
            })
            .ToListAsync();

        return snapshots
            .GroupBy(x => x.RecordedAt)
            .OrderBy(group => group.Key)
            .Select(group => new PriceHistoryPoint
            {
                RecordedAt = group.Key,
                MinPrice = group.Min(x => x.Price),
                MaxPrice = group.Max(x => x.Price),
                AveragePrice = group.Average(x => x.Price),
                TotalLots = group.Count()
            })
            .ToList();
    }
}

public class PriceHistoryPoint
{
    public DateTime RecordedAt { get; set; }

    public decimal MinPrice { get; set; }

    public decimal MaxPrice { get; set; }

    public decimal AveragePrice { get; set; }

    public int TotalLots { get; set; }
}
