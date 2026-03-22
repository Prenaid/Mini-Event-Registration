using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEventRegApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddDbContext<EventRegContext>(options =>
    options.UseSqlite("Data Source=events.db"));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Seed database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventRegContext>();
    MiniEventRegApi.DbInitializer.Initialize(db);
}

app.MapGet("/api/events", async (EventRegContext db) =>
{
    var now = DateTime.UtcNow;
    var events = await db.Events
        .Include(e => e.Registrations)
        .Where(e => e.EndDate >= now)
        .Select(e => new
        {
            e.Id,
            e.Name,
            e.StartDate,
            e.EndDate,
            e.MaxAttendees,
            SpotsLeft = e.MaxAttendees - e.Registrations.Count
        })
        .ToListAsync();
    return Results.Ok(events);
});

app.MapPost("/api/events/{id}/register", async (
    int id,
    [FromBody] RegistrationDto regDto,
    EventRegContext db) =>
{
    var ev = await db.Events.Include(e => e.Registrations).FirstOrDefaultAsync(e => e.Id == id);
    if (ev == null)
        return Results.NotFound(new { message = "Event not found." });

    var now = DateTime.UtcNow;
    if (ev.EndDate < now)
        return Results.BadRequest(new { message = "Cannot register for past events." });
    if (ev.Registrations.Count >= ev.MaxAttendees)
        return Results.BadRequest(new { message = "Event is full." });
    if (ev.Registrations.Any(r => r.Email.ToLower() == regDto.Email.ToLower()))
        return Results.BadRequest(new { message = "You have already registered for this event." });

    var reg = new Registration
    {
        EventId = id,
        Name = regDto.Name,
        Email = regDto.Email,
        RegisteredAt = now
    };
    db.Registrations.Add(reg);
    await db.SaveChangesAsync();
    return Results.Ok(new { message = "Registration successful." });
});

app.Run();

public record RegistrationDto(string Name, string Email);
