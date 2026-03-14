# dotnet-rate-limiting-api

> **Rate Limiting in ASP.NET Core Web API** — A complete, runnable .NET 10 code sample demonstrating all four built-in rate limiting algorithms: Fixed Window, Sliding Window, Token Bucket, and Concurrency Limiter.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10.0-512BD4)](https://docs.microsoft.com/aspnet/core)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

---

## 🚀 What You'll Learn

- How to configure **all four built-in rate limiting algorithms** in ASP.NET Core
- How to apply policies per-controller or per-action with `[EnableRateLimiting]`
- How to **exempt** specific endpoints using `[DisableRateLimiting]`
- How to return structured **HTTP 429 Too Many Requests** responses with `Retry-After` headers
- How to use the modern **Scalar UI** (OpenAPI) for interactive API exploration
- How to write **integration tests** that exercise rate-limited endpoints

---

## 📋 Rate Limiting Algorithms Covered

| Algorithm | Policy Name | Config | Best For |
|---|---|---|---|
| **Fixed Window** | `fixed` | 5 req / 10 s | Simple API throttling |
| **Sliding Window** | `sliding` | 10 req / 20 s (4 segments) | Smooth burst control |
| **Token Bucket** | `token` | 8 tokens, refill 2 / 5 s | Burst + steady average |
| **Concurrency** | `concurrency` | Max 3 concurrent | Protecting slow resources |

---

## 🛠 Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Any IDE: Visual Studio 2022+, VS Code, or JetBrains Rider

---

## ⚡ Quick Start

```bash
# Clone the repo
git clone https://github.com/codingdroplets/dotnet-rate-limiting-api.git
cd dotnet-rate-limiting-api

# Build
dotnet build -c Release

# Run the API
cd RateLimitingApi
dotnet run

# Open Scalar UI in browser → http://localhost:5289/scalar/v1
```

---

## 📁 Project Structure

```
dotnet-rate-limiting-api/
├── dotnet-rate-limiting-api.sln
├── RateLimitingApi/
│   ├── Controllers/
│   │   ├── FixedWindowController.cs      ← Fixed Window demo
│   │   ├── SlidingWindowController.cs    ← Sliding Window demo
│   │   ├── TokenBucketController.cs      ← Token Bucket demo
│   │   ├── ConcurrencyController.cs      ← Concurrency Limiter demo
│   │   └── NoLimitController.cs          ← [DisableRateLimiting] demo
│   ├── Models/
│   │   ├── ApiResponse.cs                ← Generic response envelope
│   │   └── Product.cs                    ← Sample domain model
│   ├── Properties/
│   │   └── launchSettings.json
│   └── Program.cs                        ← All rate limiters registered here
└── RateLimitingApi.Tests/
    └── RateLimitingIntegrationTests.cs   ← 16 integration tests
```

---

## 🔧 How Rate Limiting is Configured

All four policies are registered in `Program.cs` using `AddRateLimiter`:

```csharp
builder.Services.AddRateLimiter(options =>
{
    // 1. Fixed Window
    options.AddFixedWindowLimiter(policyName: "fixed", opt =>
    {
        opt.PermitLimit = 5;
        opt.Window      = TimeSpan.FromSeconds(10);
        opt.QueueLimit  = 2;
    });

    // 2. Sliding Window
    options.AddSlidingWindowLimiter(policyName: "sliding", opt =>
    {
        opt.PermitLimit       = 10;
        opt.Window            = TimeSpan.FromSeconds(20);
        opt.SegmentsPerWindow = 4;
        opt.QueueLimit        = 2;
    });

    // 3. Token Bucket
    options.AddTokenBucketLimiter(policyName: "token", opt =>
    {
        opt.TokenLimit          = 8;
        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(5);
        opt.TokensPerPeriod     = 2;
        opt.AutoReplenishment   = true;
        opt.QueueLimit          = 2;
    });

    // 4. Concurrency Limiter
    options.AddConcurrencyLimiter(policyName: "concurrency", opt =>
    {
        opt.PermitLimit = 3;
        opt.QueueLimit  = 2;
    });

    // Custom 429 response
    options.OnRejected = async (context, ct) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        context.HttpContext.Response.Headers["Retry-After"] = "10";
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            status = 429,
            error  = "Too Many Requests",
            message = "Rate limit exceeded. Please wait before retrying.",
            retryAfterSeconds = 10
        }, cancellationToken: ct);
    };
});

// IMPORTANT: UseRateLimiter() before MapControllers()
app.UseRateLimiter();
```

---

## 🏷️ Applying Policies to Controllers

```csharp
// Apply a specific policy to all actions in this controller
[EnableRateLimiting("fixed")]
public class FixedWindowController : ControllerBase { ... }

// Exempt an endpoint from all rate limiting
[DisableRateLimiting]
public class NoLimitController : ControllerBase { ... }
```

---

## 📡 API Endpoints

### No Rate Limit
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/nolimit/status` | API status & policy overview |

### Fixed Window (5 req / 10 s)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/fixedwindow/products` | List all products |
| GET | `/api/fixedwindow/products/{id}` | Get product by ID |

### Sliding Window (10 req / 20 s)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/slidingwindow/orders` | List all orders |
| GET | `/api/slidingwindow/orders/{id}` | Get order by ID |

### Token Bucket (8 tokens, +2 per 5 s)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/tokenbucket/reports` | List all reports |
| GET | `/api/tokenbucket/reports/{id}` | Get report by ID |

### Concurrency Limiter (max 3 concurrent)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/concurrency/inventory` | List inventory (simulated slow query) |
| GET | `/api/concurrency/inventory/{id}` | Get inventory item by ID |

---

## 🧪 Running Tests

```bash
dotnet test -c Release
```

16 integration tests cover:
- All five controllers (4 rate-limited + 1 unrestricted)
- Happy path (200 OK)
- Not found (404)
- JSON content-type validation
- Response envelope structure (`success: true`)

---

## 🌐 Interactive API Explorer

Once running, open the **Scalar UI** in your browser:

```
http://localhost:5289/scalar/v1
```

The OpenAPI spec is available at:

```
http://localhost:5289/openapi/v1.json
```

---

## 🤔 When to Use Each Algorithm

| Use Case | Algorithm |
|---|---|
| Simple API key / per-IP throttle | Fixed Window |
| Smooth traffic shaping, no boundary spikes | Sliding Window |
| Allow short bursts, enforce average rate | Token Bucket |
| Protect expensive DB queries / third-party APIs | Concurrency |

---

## 📚 References

- [Rate limiting middleware in ASP.NET Core — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit)
- [System.Threading.RateLimiting — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.threading.ratelimiting)

---

## 🔗 Links

Visit Now: https://codingdroplets.com

Join our Patreon to Learn & Level Up: https://www.patreon.com/CodingDroplets

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
