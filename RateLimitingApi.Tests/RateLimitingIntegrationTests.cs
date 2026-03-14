using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RateLimitingApi.Tests;

/// <summary>
/// Integration tests for the Rate Limiting API.
///
/// Uses WebApplicationFactory to spin up the actual ASP.NET Core pipeline
/// so the rate limiting middleware is exercised end-to-end.
/// </summary>
public class RateLimitingIntegrationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    // ── Status endpoint (no rate limiting) ──────────────────────────────────

    [Fact]
    public async Task Status_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/nolimit/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Status_ResponseContainsExpectedFields()
    {
        var response = await _client.GetAsync("/api/nolimit/status");
        var json     = await response.Content.ReadAsStringAsync();

        Assert.Contains("\"success\":true", json.Replace(" ", ""));
        Assert.Contains("policies",         json);
    }

    // ── Fixed Window ─────────────────────────────────────────────────────────

    [Fact]
    public async Task FixedWindow_GetProducts_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/fixedwindow/products");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task FixedWindow_GetProductById_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/fixedwindow/products/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task FixedWindow_GetProductById_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/fixedwindow/products/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── Sliding Window ───────────────────────────────────────────────────────

    [Fact]
    public async Task SlidingWindow_GetOrders_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/slidingwindow/orders");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SlidingWindow_GetOrderById_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/slidingwindow/orders/101");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task SlidingWindow_GetOrderById_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/slidingwindow/orders/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── Token Bucket ─────────────────────────────────────────────────────────

    [Fact]
    public async Task TokenBucket_GetReports_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tokenbucket/reports");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task TokenBucket_GetReportById_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/tokenbucket/reports/1001");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task TokenBucket_GetReportById_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/tokenbucket/reports/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── Concurrency Limiter ──────────────────────────────────────────────────

    [Fact]
    public async Task Concurrency_GetInventory_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/concurrency/inventory");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Concurrency_GetInventoryItem_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/concurrency/inventory/2001");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Concurrency_GetInventoryItem_NotFound_Returns404()
    {
        var response = await _client.GetAsync("/api/concurrency/inventory/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── Response structure ───────────────────────────────────────────────────

    [Fact]
    public async Task AllEndpoints_ReturnJsonContentType()
    {
        var endpoints = new[]
        {
            "/api/nolimit/status",
            "/api/fixedwindow/products",
            "/api/slidingwindow/orders",
            "/api/tokenbucket/reports",
            "/api/concurrency/inventory"
        };

        foreach (var endpoint in endpoints)
        {
            var response = await _client.GetAsync(endpoint);
            Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        }
    }

    [Fact]
    public async Task AllEndpoints_SuccessResponseContainsTrueSuccessFlag()
    {
        var endpoints = new[]
        {
            "/api/nolimit/status",
            "/api/fixedwindow/products",
            "/api/slidingwindow/orders",
            "/api/tokenbucket/reports",
            "/api/concurrency/inventory"
        };

        foreach (var endpoint in endpoints)
        {
            var response = await _client.GetAsync(endpoint);
            var body     = await response.Content.ReadAsStringAsync();
            Assert.Contains("\"success\":true", body.Replace(" ", ""));
        }
    }
}
