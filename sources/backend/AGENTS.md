# FinTrackr Backend

ASP.NET Core (.NET 10) minimal API with EF Core and SQLite. See the [root AGENTS.md](../../AGENTS.md) for the project overview.

## Structure

| Path | Role |
| --- | --- |
| `Sources/FinTrackr.Domain` | Entities and business rules, no dependencies |
| `Sources/FinTrackr.Application` | Use cases, one folder per feature. Depends on Domain |
| `Sources/FinTrackr.Infrastructure` | EF Core, migrations. Implements Application interfaces |
| `Sources/FinTrackr.Api` | Endpoints and startup |
| `Tests/FinTrackr.Testing` | Test host and helpers |
| `Tests/FinTrackr.Tests` | Tests, one folder per feature |

## Commands

Run from this directory:

```shell
dotnet run --project Sources/FinTrackr.Api    # http://localhost:5212, Scalar UI on /scalar, OpenAPI document on /openapi/v1.json
dotnet build FinTrackr.slnx                  # CI adds -warnaserror: do not introduce warnings
dotnet test FinTrackr.slnx
dotnet format FinTrackr.slnx
dotnet ef migrations add <Name> --project Sources/FinTrackr.Infrastructure --startup-project Sources/FinTrackr.Api --output-dir Persistence/Migrations
```

Migrations are applied when the API starts. Never edit generated migration files by hand.

## Conventions

- **Use case**: `FinTrackr.Application/<Feature>/<UseCase>/` holds the query or command (record), its handler (`HandleAsync`) and its result or DTO. `Transactions/Get` is the reference example.
- **Handlers**: plain classes, no MediatR. Register them in the feature's `DependencyInjection.cs`. Access data through `IFinTrackrDbContext`, without a repository layer.
- **Endpoints**: `FinTrackr.Api/<Feature>/<Feature>Endpoints.cs`. They only call the handler and return `TypedResults`; never expose entities.
- **Entities**: private setters and constructor, created through a static `Create` that validates with `DomainArgumentException`. Map them in `FinTrackr.Infrastructure/Persistence/Configurations`.
- **Money and quantities**: always `decimal`.
- **Dates**: always UTC. Get the current time from the injected `TimeProvider`, not `DateTime.UtcNow`.
- **Logging**: inject `ILogger<T>` and log through private `[LoggerMessage]` methods in a `partial` class, never `logger.LogInformation(...)` (CA1848). Use `CreateTransactionHandler` as the reference example.
  - **What**: log the outcome of a handler, not its start: each request is already logged with its status and duration. Do not log in Domain or in endpoints.
  - **Levels**: `Information` for a completed write, `Debug` for a read, `Warning` for a request the frontend should not have sent (domain rule violated, entity not found), `Error` for a server failure.
  - **Data**: identifiers and counts only. Never log amounts, quantities, prices, fees, comments, request bodies or query strings.
  - **Exceptions**: do not log and rethrow. Unhandled exceptions are already logged by ASP.NET Core.
- **Packages**: versions go in `Directory.Packages.props`, never in a `.csproj`.
- **Tests**: go through the HTTP API with `FinTrackrTestHostBuilder` (in-memory SQLite). MSTest and AwesomeAssertions. Use "Arrange, Act, Assert" convention.
