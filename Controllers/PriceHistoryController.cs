
using Microsoft.AspNetCore.Mvc;
using STMarket.Server.Services;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/history")]
public class PriceHistoryController : ControllerBase
{
    private readonly PriceHistoryService _historyService;

    public PriceHistoryController(PriceHistoryService historyService)
    {
        _historyService = historyService;
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetHistory(
        string itemId,
        [FromQuery] int days = 30)
    {
        if (days < 1 || days > 365)
            return BadRequest(new
            {
                error = "Период должен быть от 1 до 365 дней"
            });

        var history = await _historyService.GetPriceHistoryAsync(
            itemId,
            DateTime.UtcNow.AddDays(-days));

        return Ok(new
        {
            itemId,
            days,
            total = history.Count,
            prices = history
        });
    }
}
