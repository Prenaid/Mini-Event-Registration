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
    public class EventsController : ControllerBase
    {
        private readonly EventRegContext _context;
        public EventsController(EventRegContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEvents()
        {
            var now = DateTime.UtcNow;
            var events = await _context.Events
                .Include(e => e.Registrations)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.StartDate,
                    e.EndDate,
                    e.MaxAttendees,
                    SpotsLeft = e.MaxAttendees - e.Registrations.Count,
                    IsPast = e.EndDate < now
                })
                .ToListAsync();
            return Ok(events);
        }
    }
}