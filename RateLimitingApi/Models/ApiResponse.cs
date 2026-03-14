namespace RateLimitingApi.Models;

/// <summary>
/// Generic wrapper for all API responses, providing a consistent envelope.
/// </summary>
public sealed class ApiResponse<T>
{
    /// <summary>Whether the request succeeded.</summary>
    public bool Success { get; init; }

    /// <summary>Human-readable message.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>The response payload.</summary>
    public T? Data { get; init; }

    /// <summary>UTC timestamp of the response.</summary>
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    // ── Factory helpers ──────────────────────────────────────────────────────

    public static ApiResponse<T> Ok(T data, string message = "Success") =>
        new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message) =>
        new() { Success = false, Message = message };
}
