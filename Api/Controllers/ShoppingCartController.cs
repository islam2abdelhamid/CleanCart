using Microsoft.AspNetCore.Mvc;

namespace CleanCart.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShoppingCartController(ILogger<ShoppingCartController> logger) : ControllerBase
{
    [HttpGet]
    public IActionResult GetTest()
    {
        logger.LogInformation("test");
        return Ok();
    }
}