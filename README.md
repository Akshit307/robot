# Robot Controller REST API

A REST API for controlling a simulated moon rover: it manages the commands a robot can run and the maps it can move on. Built in ASP.NET Core (.NET 8) with PostgreSQL, for SIT331 Full Stack Development at Deakin University.

## What it shows

- **Layered design.** Controllers talk to the database through repository interfaces wired up with dependency injection, so the storage layer can be swapped without touching the controllers.
- **Two storage layers.** Raw ADO.NET (Npgsql) and Entity Framework Core sit behind the same interfaces.
- **Authentication and authorisation.** HTTP Basic auth via a custom handler, passwords hashed with PBKDF2 (a BCrypt version is also included), and two policies: `UserOnly` for reading and `AdminOnly` for anything that changes data.
- **Documented and tested.** Swagger/OpenAPI docs, plus request collections tested with Postman and Newman.

## Endpoints

| Resource | Endpoints | Who can use them |
|---|---|---|
| `/api/robot-commands` | `GET` all, `GET /move` (movement commands only), `GET /{id}` | Users and admins |
| | `POST`, `PUT /{id}`, `DELETE /{id}` | Admins |
| `/api/maps` | `GET` all, `GET /square` (square maps only), `GET /{id}`, `GET /{id}/{x}-{y}` (is a coordinate on the map?) | Users and admins |
| | `POST`, `PUT /{id}`, `DELETE /{id}` | Admins |
| `/api/users` | `GET /{id}` | Users and admins |
| | `GET` all, `GET /admin`, `POST`, `PUT /{id}`, `PATCH /{id}`, `DELETE /{id}` | Admins |

## Running it

You'll need the .NET 8 SDK and PostgreSQL.

1. Create a database called `sit331` and load the schema:
   ```bash
   psql -U postgres -d sit331 -f db-schema.sql
   ```
2. Check the connection string in `Persistence/RobotContext.cs` matches your local PostgreSQL user and password.
3. Run the API:
   ```bash
   dotnet run
   ```
4. Open `/swagger` on the URL it prints (for example `http://localhost:5189/swagger`) to browse and try the endpoints.

`requests.http` has ready-made requests you can run from VS Code or Rider.

## Built with

C# · ASP.NET Core 8 · PostgreSQL · Npgsql · Entity Framework Core · Swagger · Postman/Newman
