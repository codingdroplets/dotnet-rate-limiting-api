using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RateLimitingApi.Models;

namespace RateLimitingApi.Controllers;

/// <summary>
/// Demonstrates the Token Bucket rate limiting algorithm.
///
/// Algorithm: A bucket holds a maximum number of tokens (e.g. 8). Each
/// request consumes 1 token. Tokens are refilled at a set rate (e.g. 2
/// tokens every 5 seconds). If the bucket is empty, the request is rejected.
///
/// Config here: Bucket of 8 tokens, refilled by 2 tokens every 5 seconds.
/// This allows short bursts (up to 8 in a row) while maintaining a sustained
/// average rate of 2 req / 5 s = 24 req / minute.
///
/// Best for: APIs that need to allow short bursts while enforcing a steady
/// average rate (e.g. file upload/download APIs, payment APIs).
/// </summary>
[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("token")]          // Apply the "token" policy defined in Program.cs
public class TokenBucketController : ControllerBase
{
    private static readonly List<Product> _reports =
    [
        new(1001, "Q1 Sales Report",       0m, "Reports"),
        new(1002, "Q2 Marketing Summary",  0m, "Reports"),
        new(1003, "Annual Audit Report",   0m, "Reports")
    ];

    /// <summary>
    /// Returns all reports. Token Bucket: 8-token burst, refills 2 per 5 s.
    /// </summary>
    [HttpGet("reports")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Product>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetReports()
    {
        return Ok(ApiResponse<IEnumerable<Product>>.Ok(
            _reports,
            "Reports retrieved successfully (Token Bucket: 8 tokens, refill 2 per 5 s)"));
    }

    /// <summary>
    /// Returns a single report by ID.
    /// </summary>
    [HttpGet("reports/{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<Product>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public IActionResult GetReport(int id)
    {
        var report = _reports.FirstOrDefault(p => p.Id == id);
        if (report is null)
            return NotFound(ApiResponse<Product>.Fail($"Report with ID {id} not found."));

        return Ok(ApiResponse<Product>.Ok(report));
    }
}
