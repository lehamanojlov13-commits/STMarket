
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using STMarket.Server.Services;
using STMarket.Server.Data;
using System.Text.Json;
using STMarket.Server.Models;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/auction")]
public class AuctionController : ControllerBase
{
    private readonly ExboApiService _exboApi;
    private readonly PriceHistoryService _historyService;
    private readonly MarketDbContext _db;
    private readonly AuctionRequestLock _requestLock;

    public AuctionController(
        ExboApiService exboApi,
        PriceHistoryService historyService,
        MarketDbContext db,
        AuctionRequestLock requestLock)
    {
        _exboApi = exboApi;
        _historyService = historyService;
        _db = db;
        _requestLock = requestLock;
    }

    [HttpGet("{itemId}/lots")]
    public async Task<IActionResult> GetLots(string itemId)
    {
        var itemLock = _requestLock.GetLock(itemId);

        await itemLock.WaitAsync();

        try
        {
            var lastSnapshot = await _db.PriceSnapshots
                .Where(x => x.ItemId == itemId)
                .OrderByDescending(x => x.RecordedAt)
                .FirstOrDefaultAsync();

            bool shouldUpdate =
                lastSnapshot == null ||
                lastSnapshot.RecordedAt < DateTime.UtcNow.AddMinutes(-1);

            if (shouldUpdate)
            {
                var result = await _exboApi.GetAsync(
                    $"RU/auction/{Uri.EscapeDataString(itemId)}/lots");

                using var document = JsonDocument.Parse(result);

                var lots = document.RootElement.GetProperty("lots");

                var snapshots = new List<PriceSnapshot>();

                foreach (var lot in lots.EnumerateArray())
                {
                    snapshots.Add(new PriceSnapshot
                    {
                        ItemId = itemId,
                        Price = lot.GetProperty("buyoutPrice").GetDecimal(),
                        StartPrice = lot.GetProperty("startPrice").GetDecimal(),
                        Amount = lot.GetProperty("amount").GetInt32(),
                        LotStartTime = lot.GetProperty("startTime").GetDateTime(),
                        LotEndTime = lot.GetProperty("endTime").GetDateTime()
                    });
                }

                await _historyService.SaveSnapshotsAsync(snapshots);

                return Content(result, "application/json");
            }

            var cachedSnapshots = await _historyService.GetHistoryAsync(
                itemId,
                lastSnapshot!.RecordedAt);

            return Ok(new
            {
                itemId,
                total = cachedSnapshots.Count,
                lots = cachedSnapshots.Select(x => new
                {
                    itemId = x.ItemId,
                    buyoutPrice = x.Price,
                    startPrice = x.StartPrice,
                    amount = x.Amount,
                    startTime = x.LotStartTime,
                    endTime = x.LotEndTime
                })
            });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(
                (int)(ex.StatusCode ??
                System.Net.HttpStatusCode.BadGateway),
                new
                {
                    error = "Не удалось получить лоты аукциона",
                    message = ex.Message
                });
        }
        finally
        {
            itemLock.Release();
        }
    }
    [HttpGet("{itemId}/history")]
    public async Task<IActionResult> GetHistory(string itemId)
    {
        try
        {
            var result = await _exboApi.GetAsync(
                $"RU/auction/{Uri.EscapeDataString(itemId)}/history");

            return Content(result, "application/json");
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(
                (int)(ex.StatusCode ??
                System.Net.HttpStatusCode.BadGateway),
                new
                {
                    error = "Не удалось получить историю торгов",
                    message = ex.Message
                });
        }
    }
}
