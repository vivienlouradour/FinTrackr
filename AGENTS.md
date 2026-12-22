# FinTrackr

Wealth tracker / dashboard: import transactions and follow the performance of your assets.

## Structure

| Path | Content | Instructions |
| --- | --- | --- |
| `src/backend` | ASP.NET Core API (.NET 10) | [src/backend/AGENTS.md](src/backend/AGENTS.md) |
| `tests` | Backend tests | [src/backend/AGENTS.md](src/backend/AGENTS.md) |
| `src/webapp` | Angular frontend | [src/webapp/AGENTS.md](src/webapp/AGENTS.md) |

Read the matching instructions before working in a folder. The .NET solution and its shared configuration (`FinTrackr.slnx`, `Directory.*.props`) are at the repository root.

## Common rules

- Before finishing, build, format and test the side you changed.
- Keep the `major.minor` version identical in `Directory.Build.props` and `src/webapp/package.json`.
