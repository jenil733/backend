# Krish Industries API

ASP.NET Core 8/PostgreSQL backend for the public website and admin panel.

## Run

1. Update `ConnectionStrings:DefaultConnection` and replace `Jwt:Secret` (prefer environment variables in production).
2. Ensure PostgreSQL is running.
3. Run `dotnet restore` and `dotnet run`.
4. Open `/swagger` and sign in through `POST /api/auth/login` with `admin@krishindustries.com` / `Admin@123`, then authorize with the returned JWT.

The application applies pending EF Core migrations and seeds its singleton content/settings records and initial administrator at startup. Uploaded files are limited to 10 MB and stored under `wwwroot/uploads`.
