using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimitingApi.Models;

namespace RateLimitingApi.Controllers;

/// <summary>
/// A controller with NO rate limiting applied, demonstrating that policies
/// are opt-in. This endpoint is also useful for testing / health checks.
/// 
/// Note: [DisableRateLimiting] can be applied at controller or action level
/// to explicitly exempt an endpoint even when a global policy is configured.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[DisableRateLimiting]
public class NoLimitController : ControllerBase
{
    /// <summary>
    /// Returns the API status. No rate limiting applied — always accessible.
    /// </summary>
    [HttpGet("status")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
    public IActionResult GetStatus()
    {
        return Ok(ApiResponse<object>.Ok(new
        {
            api     = "Rate Limiting Demo API",
            version = "1.0.0",
            status  = "Running",
            utcTime = DateTime.UtcNow,
            policies = new[]
            {
                new { name = "fixed",       description = "5 req / 10 s fixed window",                    endpoint = "/api/fixedwindow/products"     },
                new { name = "sliding",     description = "10 req / 20 s sliding window (4 segments)",    endpoint = "/api/slidingwindow/orders"     },
                new { name = "token",       description = "8 token burst, refill 2 per 5 s",              endpoint = "/api/tokenbucket/reports"      },
                new { name = "concurrency", description = "Max 3 concurrent requests",                    endpoint = "/api/concurrency/inventory"    }
            }
        }, "API is running. All four rate limiting policies are active."));
    }
}
