using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEventRegBackend.Data;
using MiniEventRegBackend.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MiniEventRegBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistrationsController : ControllerBase
    {
        private readonly EventRegContext _context;
        public RegistrationsController(EventRegContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] Registration registration)
        {
            var ev = await _context.Events.Include(e => e.Registrations).FirstOrDefaultAsync(e => e.Id == registration.EventId);
            if (ev == null)
                return NotFound(new { message = "Event not found." });

            var now = DateTime.UtcNow;
            if (ev.EndDate < now)
                return BadRequest(new { message = "Cannot register for past events." });

            if (ev.Registrations.Count >= ev.MaxAttendees)
                return BadRequest(new { message = "Event is full." });

            var duplicate = await _context.Registrations.AnyAsync(r => r.EventId == registration.EventId && r.Email == registration.Email);
            if (duplicate)
                return BadRequest(new { message = "You have already registered for this event." });

            registration.RegisteredAt = now;
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Registration successful." });
        }
    }
}