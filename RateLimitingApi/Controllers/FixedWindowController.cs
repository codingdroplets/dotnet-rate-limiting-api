using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimitingApi.Models;

namespace RateLimitingApi.Controllers;

/// <summary>
/// Demonstrates the Fixed Window rate limiting algorithm.
///
/// Algorithm: Divides time into fixed-length windows (e.g. 10 seconds).
/// Each window allows a set number of requests (e.g. 5). Once the limit is
/// reached, subsequent requests are rejected with HTTP 429 until the next
/// window begins.
///
/// Best for: simple API throttling where exact burst control is acceptable.
/// Trade-off: traffic bunching at window boundaries.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("fixed")]          // Apply the "fixed" policy defined in Program.cs
public class FixedWindowController : ControllerBase
{
    private static readonly List<Product> _products =
    [
        new(1, "Laptop",    999.99m,  "Electronics"),
        new(2, "Keyboard",   79.99m,  "Electronics"),
        new(3, "Mouse",      49.99m,  "Electronics"),
        new(4, "Desk Chair", 299.99m, "Furniture"),
        new(5, "Monitor",   399.99m,  "Electronics")
    ];

    /// <summary>
    /// Returns all products. Limited to 5 requests per 10-second window.
    /// </summary>
    [HttpGet("products")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Product>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetProducts()
    {
        return Ok(ApiResponse<IEnumerable<Product>>.Ok(
            _products,
            "Products retrieved successfully (Fixed Window policy: 5 req / 10 s)"));
    }

    /// <summary>
    /// Returns a single product by ID. Same fixed-window limit applies.
    /// </summary>
    [HttpGet("products/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetProduct(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product is null)
            return NotFound(ApiResponse<Product>.Fail($"Product with ID {id} not found."));

        return Ok(ApiResponse<Product>.Ok(product));
    }
}
