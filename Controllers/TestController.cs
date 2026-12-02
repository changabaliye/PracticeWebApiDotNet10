using Microsoft.AspNetCore.Mvc;

namespace InterviewApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "Your Web API is running!" });
    }
}
