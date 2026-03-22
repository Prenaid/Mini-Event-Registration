# Mini Event Registration Backend

This is the C# ASP.NET Core Web API backend for the Mini Event Registration App.

## Features
- List all events
- Register for an event (with business rules)
- Prevent duplicate registrations
- Prevent registration for full or past events

## Getting Started

1. Ensure you have .NET 6.0+ SDK installed.
2. Navigate to the backend folder:
   ```sh
   cd minieventreg-backend
   ```
3. Run the API:
   ```sh
   dotnet run
   ```
4. The API will be available at http://localhost:5000

## API Endpoints
- `GET /api/events` — List all events
- `POST /api/registrations` — Register for an event

## Notes
- Uses in-memory database for demo purposes.
- Add seed data to the database as needed.
