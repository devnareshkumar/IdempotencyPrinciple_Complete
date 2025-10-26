# Idempotency Framework

Production-ready idempotency framework for ASP.NET Core applications.

## Features

✅ Multiple storage backends (In-Memory, Redis, SQL Server)
✅ ASP.NET Core middleware and filters
✅ Configurable expiration policies
✅ Concurrent request handling
✅ Comprehensive logging
✅ Easy integration with existing apps

## Installation

```bash
dotnet add package IdempotencyFramework
```

## Quick Setup

```csharp
// Program.cs or Startup.cs
builder.Services.AddIdempotency(options =>
{
    options.ExpirationHours = 24;
    options.KeyHeaderName = "X-Idempotency-Key";
    options.Storage = StorageType.Redis;
    options.RedisConnection = "localhost:6379";
});

// Apply globally or per endpoint
[Idempotent]
public IActionResult MyAction() { }
```

## Documentation

See individual component READMEs for detailed usage.
