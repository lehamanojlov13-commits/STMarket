using Microsoft.AspNetCore.Mvc;

namespace STMarket.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            application = "STMarket",
            status = "online",
            version = "1.0.0",
            message = "STMarket API is working"
        });
    }
}