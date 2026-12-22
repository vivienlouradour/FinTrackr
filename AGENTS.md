# FinTrackr

Wealth tracker / dashboard: import transactions and follow the performance of your assets.

## Structure

| Path | Content | Instructions |
| --- | --- | --- |
| `sources/backend` | ASP.NET Core API (.NET 10): solution, projects and tests | [sources/backend/AGENTS.md](sources/backend/AGENTS.md) |
| `sources/webapp` | Angular frontend | [sources/webapp/AGENTS.md](sources/webapp/AGENTS.md) |

Read the matching instructions before working in a folder. Each side is self-contained: run its commands from its own folder.

## Common rules

- Before finishing, build, format and test the side you changed.
- Keep the `major.minor` version identical in `sources/backend/Directory.Build.props` and `sources/webapp/package.json`.
