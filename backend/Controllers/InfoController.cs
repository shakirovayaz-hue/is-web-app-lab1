using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("[controller]")]
public class InfoController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public InfoController(IWebHostEnvironment env)
    {
        _env = env;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            AppName = "Garage Service API",
            Environment = _env.EnvironmentName,
            Version = "1.0.0 (ЛР7 Каркас)",
            Message = "Создание заявок будет реализовано в ЛР8"
        });
    }
}