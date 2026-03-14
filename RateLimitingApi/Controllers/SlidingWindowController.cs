using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimitingApi.Models;

namespace RateLimitingApi.Controllers;

/// <summary>
/// Demonstrates the Sliding Window rate limiting algorithm.
///
/// Algorithm: Divides the window into multiple segments, and each segment
/// shifts forward in time. Requests from expired segments are recycled into
/// available slots, providing a smoother experience than Fixed Window.
///
/// Config here: 10 requests per 20-second window, split into 4 x 5-second
/// segments. Every 5 seconds, the oldest segment expires and its count is
/// re-credited.
///
/// Best for: APIs where you need burst smoothing (no traffic spikes at
/// window resets) while still enforcing overall request limits.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("sliding")]        // Apply the "sliding" policy defined in Program.cs
public class SlidingWindowController : ControllerBase
{
    private static readonly List<Product> _orders =
    [
        new(101, "Order #101 – Laptop",    999.99m, "Electronics"),
        new(102, "Order #102 – Headphones", 149.99m, "Electronics"),
        new(103, "Order #103 – Desk",       349.99m, "Furniture")
    ];

    /// <summary>
    /// Returns all orders. Limited to 10 requests per 20-second sliding window.
    /// </summary>
    [HttpGet("orders")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Product>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetOrders()
    {
        return Ok(ApiResponse<IEnumerable<Product>>.Ok(
            _orders,
            "Orders retrieved successfully (Sliding Window policy: 10 req / 20 s, 4 segments)"));
    }

    /// <summary>
    /// Returns a single order by ID. Same sliding-window limit applies.
    /// </summary>
    [HttpGet("orders/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetOrder(int id)
    {
        var order = _orders.FirstOrDefault(p => p.Id == id);
        if (order is null)
            return NotFound(ApiResponse<Product>.Fail($"Order with ID {id} not found."));

        return Ok(ApiResponse<Product>.Ok(order));
    }
}
