using Microsoft.AspNetCore.Mvc;

namespace SimpleAPP.Controllers;

[ApiController]
[Route("[controller]")]
public class DummyController : ControllerBase
{
    [HttpGet("data")]
    public IActionResult GetData()
    {
        return Ok(new { message = "Dummy data from Controller 1" });
    }
}