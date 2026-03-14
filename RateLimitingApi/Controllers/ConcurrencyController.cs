using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimitingApi.Models;

namespace RateLimitingApi.Controllers;

/// <summary>
/// Demonstrates the Concurrency rate limiting algorithm.
///
/// Algorithm: Instead of limiting requests per time window, this limiter
/// restricts the number of CONCURRENT (in-flight) requests. Once the limit
/// is reached, new requests queue or are rejected until a current request
/// completes.
///
/// Config here: Maximum 3 concurrent requests at any time.
///
/// Best for: protecting expensive downstream resources (databases, third-party
/// APIs, heavy computation) from being overwhelmed — not for per-second
/// throughput limits.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("concurrency")]    // Apply the "concurrency" policy defined in Program.cs
public class ConcurrencyController : ControllerBase
{
    private static readonly IReadOnlyList<Product> _inventory =
    [
        new(2001, "Widget A",  19.99m, "Parts"),
        new(2002, "Widget B",  24.99m, "Parts"),
        new(2003, "Gadget X",  89.99m, "Electronics"),
        new(2004, "Gadget Y", 109.99m, "Electronics")
    ];

    /// <summary>
    /// Simulates a slow inventory lookup (heavy DB query). At most 3 concurrent
    /// requests are allowed at once.
    /// </summary>
    [HttpGet("inventory")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Product>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetInventory()
    {
        // Simulate a slow/expensive operation (e.g. a heavy DB query)
        await Task.Delay(200);

        return Ok(ApiResponse<IEnumerable<Product>>.Ok(
            _inventory,
            "Inventory retrieved successfully (Concurrency Limiter: max 3 concurrent requests)"));
    }

    /// <summary>
    /// Returns a single inventory item by ID.
    /// </summary>
    [HttpGet("inventory/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> GetInventoryItem(int id)
    {
        await Task.Delay(100);

        var item = _inventory.FirstOrDefault(p => p.Id == id);
        if (item is null)
            return NotFound(ApiResponse<Product>.Fail($"Inventory item with ID {id} not found."));

        return Ok(ApiResponse<Product>.Ok(item));
    }
}
