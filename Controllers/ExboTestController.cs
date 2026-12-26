using Microsoft.AspNetCore.Mvc;
using STMarket.Server.Services;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/exbo")]
public class ExboTestController : ControllerBase
{
    private readonly ExboApiService _exboApi;

    public ExboTestController(ExboApiService exboApi)
    {
        _exboApi = exboApi;
    }

    [HttpGet("test")]
    public async Task<IActionResult> Test()
    {
        try
        {
            var result = await _exboApi.GetAsync("RU/clans");
            return Content(result, "application/json");
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(
                (int)(ex.StatusCode ?? System.Net.HttpStatusCode.BadGateway),
                new { error = "EXBO API request failed", message = ex.Message }
            );
        }
    }
}
