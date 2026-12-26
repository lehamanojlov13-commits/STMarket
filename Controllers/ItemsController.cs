
using Microsoft.AspNetCore.Mvc;
using STMarket.Server.Services;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController : ControllerBase
{
    private readonly ItemCatalogService _catalogService;

    public ItemsController(ItemCatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    public async Task<IActionResult> GetItems()
    {
        try
        {
            var items = await _catalogService.GetAllItemsAsync();

            return Ok(new
            {
                total = items.Count,
                items
            });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new
            {
                error = "Не удалось получить каталог EXBO",
                message = ex.Message
            });
        }
    }
}
