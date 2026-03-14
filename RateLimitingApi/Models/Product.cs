namespace RateLimitingApi.Models;

/// <summary>
/// A simple product record used to demonstrate rate-limited API endpoints.
/// </summary>
public sealed record Product(int Id, string Name, decimal Price, string Category);
