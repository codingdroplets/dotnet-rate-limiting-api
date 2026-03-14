using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────────────────────
// Services
// ─────────────────────────────────────────────────────────────────────────────

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Prevent JSON serializer circular reference issues
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// OpenAPI (built-in .NET 9+ / .NET 10 approach)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title       = "Rate Limiting API Demo";
        document.Info.Version     = "v1";
        document.Info.Description =
            "Demonstrates all four ASP.NET Core built-in rate limiting algorithms: " +
            "Fixed Window, Sliding Window, Token Bucket, and Concurrency Limiter.";
        return Task.CompletedTask;
    });
});

// ─────────────────────────────────────────────────────────────────────────────
// Rate Limiting — register all four built-in policies
// ─────────────────────────────────────────────────────────────────────────────
builder.Services.AddRateLimiter(options =>
{
    // 1. Fixed Window: 5 requests per 10-second window, per client IP
    options.AddFixedWindowLimiter(policyName: "fixed", limiterOptions =>
    {
        limiterOptions.PermitLimit          = 5;
        limiterOptions.Window               = TimeSpan.FromSeconds(10);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit           = 2;
    });

    // 2. Sliding Window: 10 requests per 20 seconds (4 segments of 5 s each)
    options.AddSlidingWindowLimiter(policyName: "sliding", limiterOptions =>
    {
        limiterOptions.PermitLimit          = 10;
        limiterOptions.Window               = TimeSpan.FromSeconds(20);
        limiterOptions.SegmentsPerWindow    = 4;
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit           = 2;
    });

    // 3. Token Bucket: burst of 8 tokens, refills 2 tokens every 5 seconds
    options.AddTokenBucketLimiter(policyName: "token", limiterOptions =>
    {
        limiterOptions.TokenLimit            = 8;
        limiterOptions.ReplenishmentPeriod   = TimeSpan.FromSeconds(5);
        limiterOptions.TokensPerPeriod       = 2;
        limiterOptions.AutoReplenishment     = true;
        limiterOptions.QueueProcessingOrder  = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit            = 2;
    });

    // 4. Concurrency Limiter: at most 3 concurrent requests
    options.AddConcurrencyLimiter(policyName: "concurrency", limiterOptions =>
    {
        limiterOptions.PermitLimit          = 3;
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit           = 2;
    });

    // Global 429 response when any limiter rejects a request
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.Headers["Retry-After"] = "10";

        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            status            = 429,
            error             = "Too Many Requests",
            message           = "You have exceeded the allowed request limit. Please wait before retrying.",
            retryAfterSeconds = 10
        }, cancellationToken: cancellationToken);
    };
});

// ─────────────────────────────────────────────────────────────────────────────
// Build pipeline
// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Serve OpenAPI spec at /openapi/v1.json
    app.MapOpenApi();

    // Serve Scalar interactive UI at /scalar/v1 (modern replacement for Swagger UI)
    app.MapScalarApiReference(options =>
    {
        options.Title = "Rate Limiting API Demo";
    });
}

app.UseHttpsRedirection();

// IMPORTANT: UseRateLimiter must be placed BEFORE MapControllers
app.UseRateLimiter();

app.MapControllers();

app.Run();

// Expose Program for integration testing
public partial class Program { }
