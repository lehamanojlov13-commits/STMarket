
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using STMarket.Server.Services;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/collector")]
public class CollectorController : ControllerBase
{
    private readonly PriceBatchCollector _collector;
    private readonly IConfiguration _configuration;

    public CollectorController(
        PriceBatchCollector collector,
        IConfiguration configuration)
    {
        _collector = collector;
        _configuration = configuration;
    }

    [HttpPost("batch")]
    public async Task<IActionResult> CollectBatch(
        CancellationToken cancellationToken)
    {
        string? expectedKey =
            _configuration["COLLECTOR_SECRET"];

        if (string.IsNullOrWhiteSpace(expectedKey))
            return StatusCode(503, new
            {
                error = "Ключ сборщика не настроен"
            });

        if (!Request.Headers.TryGetValue(
            "X-Collector-Key", out var suppliedKey))
            return Unauthorized();

        byte[] expectedBytes =
            Encoding.UTF8.GetBytes(expectedKey);

        byte[] suppliedBytes =
            Encoding.UTF8.GetBytes(suppliedKey.ToString());

        if (!CryptographicOperations.FixedTimeEquals(
            expectedBytes, suppliedBytes))
            return Unauthorized();

        var result = await _collector.CollectBatchAsync(
            cancellationToken);

        return Ok(result);
    }
}
