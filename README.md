# IT3045C Final Project

ASP.NET Core Web API (.NET 10) using Entity Framework Core (Code First, SQLite) and NSwag.

## Run
    dotnet run
Then open http://localhost:5080/swagger. The database is created and seeded from `Migrations/` on startup.

## Structure
- `Controllers/` - TeamMembers, Hobbies, BreakfastFoods, Movies (full CRUD)
- `Models/` - one class per table
- `Data/` - EF Core context and seed data
- `Migrations/` - EF Core migrations

`GET /api/{controller}?id=` returns one row, or the first five when id is empty or 0.
