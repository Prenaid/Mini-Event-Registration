using Microsoft.EntityFrameworkCore;
using MiniEventRegBackend.Models;

namespace MiniEventRegBackend.Data
{
    public class EventRegContext : DbContext
    {
        public EventRegContext(DbContextOptions<EventRegContext> options) : base(options) { }

        public DbSet<Event> Events { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>()
                .HasMany(e => e.Registrations)
                .WithOne(r => r.Event)
                .HasForeignKey(r => r.EventId);

            modelBuilder.Entity<Registration>()
                .HasIndex(r => new { r.EventId, r.Email })
                .IsUnique(); // Prevent duplicate registrations
        }
    }
}