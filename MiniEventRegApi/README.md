# Mini Event Registration API

This is the backend for the Mini Event Registration App.

## Features
- List all upcoming events
- Register for an event (with business rules)
- Prevent duplicate, full, or past event registrations

## Tech Stack
- ASP.NET Core Web API
- Entity Framework Core (SQLite)

## Getting Started
1. Restore dependencies:
   ```
   dotnet restore
   ```
2. Run migrations to create the database:
   ```
   dotnet ef database update
   ```
3. Run the API:
   ```
   dotnet run
   ```
4. Visit Swagger UI at http://localhost:5000/swagger (or the port shown in the console)

## API Endpoints
- `GET /api/events` — List all upcoming events
- `POST /api/events/{id}/register` — Register for an event

## Database
- SQLite file: `events.db` (created automatically)

---

You can now proceed to build the frontend or test the API using Swagger UI or Postman.
