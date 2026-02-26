using Microsoft.AspNetCore.Mvc;
using StaffEngineer.Api.Models;
using StaffEngineer.Api.Services;

namespace StaffEngineer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly IAiService _aiService;
    private readonly ICacheService _cacheService;

    public HealthController(IAiService aiService, ICacheService cacheService)
    {
        _aiService = aiService;
        _cacheService = cacheService;
    }

    [HttpGet]
    public IActionResult GetHealth()
    {
        var health = new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Services = new
            {
                AiService = _aiService.IsAvailable ? "Available" : "Unavailable (not configured)",
                CacheService = "Available"
            }
        };
        return Ok(health);
    }
}
