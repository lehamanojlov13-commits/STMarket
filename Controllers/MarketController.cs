
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STMarket.Server.Data;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/market")]
public class MarketController : ControllerBase
{
    private readonly MarketDbContext _db;

    public MarketController(MarketDbContext db)
    {
        _db = db;
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetMarketData(string itemId)
    {
        var lastSnapshot = await _db.PriceSnapshots
            .Where(x => x.ItemId == itemId)
            .OrderByDescending(x => x.RecordedAt)
            .FirstOrDefaultAsync();

        if (lastSnapshot == null)
        {
            return NotFound(new
            {
                error = "Данные об аукционе ещё не загружены",
                itemId
            });
        }

        var snapshots = await _db.PriceSnapshots
            .Where(x =>
                x.ItemId == itemId &&
                x.RecordedAt == lastSnapshot.RecordedAt &&
                x.Price > 0)
            .ToListAsync();

        if (snapshots.Count == 0)
        {
            return Ok(new
            {
                itemId,
                totalLots = 0,
                message = "Активных лотов с ценой выкупа нет"
            });
        }

        var prices = snapshots
            .Select(x => x.Price)
            .OrderBy(x => x)
            .ToList();

        decimal minPrice = prices.First();
        decimal maxPrice = prices.Last();
        decimal averagePrice = prices.Average();

        return Ok(new
        {
            itemId,
            source = "active_lots",
            totalLots = snapshots.Count,
            minPrice,
            maxPrice,
            averagePrice,
            recordedAt = lastSnapshot.RecordedAt
        });
    }
}
