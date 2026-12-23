# FinTrackr Backend

ASP.NET Core (.NET 10) minimal API with EF Core and SQLite. See the [root AGENTS.md](../../AGENTS.md) for the project overview.

## Structure

| Path | Role |
| --- | --- |
| `Sources/FinTrackr.Domain` | Entities and business rules, no dependencies |
| `Sources/FinTrackr.Application` | Use cases, one folder per feature. Depends on Domain |
| `Sources/FinTrackr.Infrastructure` | EF Core, migrations. Implements Application interfaces |
| `Sources/FinTrackr.Api` | Endpoints and startup |
| `openapi/openapi.json` | OpenAPI document, written by each build. The webapp generates its API client from it: commit it, never edit it |
| `Tests/FinTrackr.Testing` | Test host and helpers |
| `Tests/FinTrackr.Tests` | Functional tests through the HTTP API, one folder per feature |
| `Tests/FinTrackr.UnitTests` | Unit tests of specific methods, such as calculations. Create it with the first one |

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

One migration per pull request: while it is not merged, remove it (`dotnet ef migrations remove`, same project options) and generate it again rather than adding a second one. A migration that is on `main` never changes.

To try a change without touching the local database, set the environment variable `Infrastructure__DatabaseFileName` to another name, such as `fintrackr-check.db`, before starting the API. A migration already applied to the local database cannot be removed until that database is reverted: ask the user first, their data may be lost.

## Conventions

- **Use case**: `FinTrackr.Application/<Feature>/<UseCase>/` holds the query or command (record), its handler (`HandleAsync`) and its result or DTO. `Transactions/Get` is the reference example.
- **Handlers**: plain classes, no MediatR. Register them in the feature's `DependencyInjection.cs`. Access data through `IFinTrackrDbContext`, without a repository layer.
- **Endpoints**: `FinTrackr.Api/<Feature>/<Feature>Endpoints.cs`. They only call the handler and return `TypedResults`; never expose entities. Give each endpoint a name (`WithName`) and each group a single tag (`WithTags`): the webapp client takes its function and file names from them.
- **Entities**: private setters and constructor, created through a static `Create` that validates with `DomainArgumentException`. Map them in `FinTrackr.Infrastructure/Persistence/Configurations`.
- **Updating an entity**: one `Update` method per entity, with the same validation as `Create`. Share the checks between both instead of copying them.
- **Relations**: the identifier plus a navigation property (`AccountId` and `Account`), with the foreign key and its delete behavior set explicitly in the EF configuration. A navigation is `null` unless it is loaded: use `Include`, or read it inside a `Select` that EF translates to SQL. `Select(x => Dto.FromModel(x))` runs in memory and does not load navigations.
- **Deletion**: physical, no soft delete.
- **Validation**: the entity checks its own rules; the handler checks what needs the database (existence, duplicates). No validation in endpoints and no validation package.
- **Errors**: a handler that cannot do its work throws a typed exception from `FinTrackr.Application/Common/Exceptions` (`EntityNotFoundException` for 404, `ConflictException` for 409). They are converted to problem details in one place in `FinTrackr.Api/Filters`, like `DomainArgumentException` (400), never in each endpoint.
- **Enums**: exposed as text in the API, never as numbers.
- **Money and quantities**: always `decimal`.
- **Dates**: always UTC. Get the current time from the injected `TimeProvider`, not `DateTime.UtcNow`.
- **Logging**: inject `ILogger<T>` and log through private `[LoggerMessage]` methods in a `partial` class, never `logger.LogInformation(...)` (CA1848). Use `CreateTransactionHandler` as the reference example.
  - **What**: log the outcome of a handler, not its start: each request is already logged with its status and duration. Do not log in Domain or in endpoints.
  - **Levels**: `Information` for a completed write, `Debug` for a read, `Warning` for a request the frontend should not have sent (domain rule violated, entity not found), `Error` for a server failure.
  - **Data**: identifiers and counts only. Never log amounts, quantities, prices, fees, comments, request bodies or query strings.
  - **Exceptions**: do not log and rethrow. Unhandled exceptions are already logged by ASP.NET Core.
- **Packages**: versions go in `Directory.Packages.props`, never in a `.csproj`.

## Tests

MSTest and AwesomeAssertions, with the "Arrange, Act, Assert" convention.

- **Functional tests** (`FinTrackr.Tests`), the default: go through the HTTP API with `FinTrackrTestHostBuilder` (in-memory SQLite). Cover the nominal and error cases of each endpoint.
- **Unit tests** (`FinTrackr.UnitTests`), only when a specific method deserves it, such as a financial calculation: call it directly and cover its edge cases.
