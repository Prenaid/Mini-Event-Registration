using Microsoft.EntityFrameworkCore;
using MiniEventRegApi.Models;

namespace MiniEventRegApi
{
    public static class DbInitializer
    {
        public static void Initialize(EventRegContext context)
        {
            context.Database.EnsureCreated();
            if (context.Events.Any()) return;
            context.Events.AddRange(
                new Event
                {
                    Name = "Spring Meetup",
                    StartDate = new DateTime(2026, 4, 1),
                    EndDate = new DateTime(2026, 4, 1),
                    MaxAttendees = 10
                },
                new Event
                {
                    Name = "Summer Workshop",
                    StartDate = new DateTime(2026, 3, 1),
                    EndDate = new DateTime(2026, 3, 2),
                    MaxAttendees = 5
                },
                new Event
                {
                    Name = "Fall Conference",
                    StartDate = new DateTime(2026, 5, 10),
                    EndDate = new DateTime(2026, 5, 12),
                    MaxAttendees = 20
                },
                new Event
                {
                    Name = "Weekend Hackathon",
                    StartDate = new DateTime(2026, 6, 6),
                    EndDate = new DateTime(2026, 6, 7),
                    MaxAttendees = 5
                }
            );
            context.SaveChanges();
        }
    }
}
