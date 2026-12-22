# FinTrackr

## Database migration
Create a new migration with following command :

`dotnet ef migrations add InitialCreate --project src/FinTrackr.Infrastructure --startup-project src/FinTrackr.Api --output-dir Persistence/Migrations`