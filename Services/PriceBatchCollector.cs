
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using STMarket.Server.Data;
using STMarket.Server.Models;

namespace STMarket.Server.Services;

public class PriceBatchCollector
{
    private const int BatchSize = 1;

    private readonly MarketDbContext _db;
    private readonly ItemCatalogService _catalog;
    private readonly ExboApiService _exboApi;
    private readonly PriceHistoryService _history;

    public PriceBatchCollector(
        MarketDbContext db,
        ItemCatalogService catalog,
        ExboApiService exboApi,
        PriceHistoryService history)
    {
        _db = db;
        _catalog = catalog;
        _exboApi = exboApi;
        _history = history;
    }

    public async Task<object> CollectBatchAsync(
        CancellationToken cancellationToken = default)
    {
        var items = await _catalog.GetAllItemsAsync();

        if (items.Count == 0)
            return new { message = "Каталог пуст" };

        var state = await _db.CollectorStates
            .FirstOrDefaultAsync(x => x.Id == 1, cancellationToken);

        if (state == null)
        {
            state = new CollectorState
            {
                Id = 1,
                CurrentIndex = 0,
                LastUpdated = DateTime.UtcNow
            };

            _db.CollectorStates.Add(state);
            await _db.SaveChangesAsync(cancellationToken);
        }

        if (state.CurrentIndex >= items.Count)
            state.CurrentIndex = 0;

        int processed = 0;
        int saved = 0;

        while (processed < BatchSize &&
               state.CurrentIndex < items.Count)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var item = items[state.CurrentIndex];

            try
            {
                var json = await _exboApi.GetAsync(
                    $"RU/auction/{Uri.EscapeDataString(item.Id)}/lots");

                using var document = JsonDocument.Parse(json);

                if (document.RootElement.TryGetProperty(
                    "lots", out var lots))
                {
                    var snapshots = new List<PriceSnapshot>();

                    foreach (var lot in lots.EnumerateArray())
                    {
                        if (!lot.TryGetProperty(
                            "buyoutPrice", out var priceElement))
                            continue;

                        if (priceElement.ValueKind == JsonValueKind.Null)
                            continue;

                        snapshots.Add(new PriceSnapshot
                        {
                            ItemId = item.Id,
                            Price = priceElement.GetDecimal(),
                            StartPrice = lot.GetProperty("startPrice").GetDecimal(),
                            Amount = lot.GetProperty("amount").GetInt32(),
                            LotStartTime = lot.GetProperty("startTime").GetDateTime(),
                            LotEndTime = lot.GetProperty("endTime").GetDateTime()
                        });
                    }

                    await _history.SaveSnapshotsAsync(snapshots);
                    saved += snapshots.Count;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Ошибка сбора {item.Id}: {ex.Message}");
            }

            state.CurrentIndex++;
            state.LastUpdated = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            processed++;

            if (processed < BatchSize &&
                state.CurrentIndex < items.Count)
            {
                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    cancellationToken);
            }
        }

        bool completed = state.CurrentIndex >= items.Count;

        if (completed)
        {
            state.CurrentIndex = 0;
            state.LastUpdated = DateTime.UtcNow;
            await _db.SaveChangesAsync(cancellationToken);
        }

        return new
        {
            processed,
            savedSnapshots = saved,
            totalItems = items.Count,
            nextIndex = state.CurrentIndex,
            completed
        };
    }
}
