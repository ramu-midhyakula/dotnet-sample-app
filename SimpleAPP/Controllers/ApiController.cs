using Microsoft.AspNetCore.Mvc;

namespace SimpleAPP.Controllers;

[ApiController]
[Route("[controller]")]
public class ApiController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new Dictionary<string, string> { { "status", "API is running" } } );
    }
}
