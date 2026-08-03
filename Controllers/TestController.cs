using Microsoft.AspNetCore.Mvc;

namespace StokTakibi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Message = "API başarıyla çalışıyor.",
            Time = DateTime.Now
        });
    }
}