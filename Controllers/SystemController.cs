using Microsoft.AspNetCore.Mvc;

namespace OrderService.Controllers;

[ApiController]
[Route("")]
public class SystemController : ControllerBase
{
    [HttpGet("whoami")]
    public IActionResult WhoAmI()
    {
        return Ok(Environment.MachineName);
    }
}