# FinTrackr

Wealth tracker / dashboard: import transactions and follow the performance of your assets.

## Structure

- `sources/backend`: ASP.NET Core API (.NET 10), with its own solution
- `sources/webapp`: Angular frontend ([README](sources/webapp/README.md))

## Getting started

Backend, from `sources/backend`:

```shell
dotnet run --project Sources/FinTrackr.Api
```

Frontend, from `sources/webapp`:

```shell
npm ci
npm start
```

## Database migration

Create a new migration with the following command, from `sources/backend`:

```shell
dotnet ef migrations add <Name> --project Sources/FinTrackr.Infrastructure --startup-project Sources/FinTrackr.Api --output-dir Persistence/Migrations
```
